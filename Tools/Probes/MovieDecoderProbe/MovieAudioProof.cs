using System.Text.Json;
using Kamidori.Scripting;

static class MovieAudioProof
{
    public static object Run(string nativeTraces)
    {
        var checks=0;
        void Check(bool value,string message){if(!value)throw new Exception(message);checks++;}
        var selectors=0;
        foreach(var dependency in new[]{int.MinValue,-1,0,1,2,3,4,5,int.MaxValue})
            for(var mask=0;mask<16;mask++)
            {
                var flags=mask<<16;var calls=0;
                var selected=Sys4MovieAudioPolicy.SelectCategory(flags,()=>{calls++;return dependency;});
                var expected=dependency;
                for(var bit=3;bit>=0;bit--)if((mask&(1<<bit))!=0)expected=bit;
                Check(selected==expected&&calls==(mask==0?1:0),"Category priority/lazy dependency differs");selectors++;
            }
        foreach(var category in new[]{int.MinValue,-1,0,1,2,3,4,5,int.MaxValue})
            foreach(var configured in new[]{int.MinValue,-1,0,1,int.MaxValue})
            {
                string? key=null;var calls=0;
                var enabled=Sys4MovieAudioPolicy.IsEnabled(category,k=>{key=k;calls++;return configured;});
                var expected=category==1?configured>=0:category is >=2 and <=4&&configured!=0;
                Check(enabled==expected&&calls==(category is >=1 and <=4?1:0),"Category enabled semantics differ");
                Check(key==(category switch{1=>"sound.Music",2=>"sound.SE",3=>"sound.Voice",4=>"sound.Movie",_=>null}),"Wrong configuration key");
                var volumeCalls=0;var volume=Sys4MovieAudioPolicy.CategoryVolume(category,c=>{volumeCalls++;return c*117;});
                Check(volume==(category is >=1 and <=4?category*117:0)&&volumeCalls==(category is >=1 and <=4?1:0),"Category volume selector differs");
            }
        Check(!Sys4MovieAudioPolicy.TryAttenuation(-1,out _)&&!Sys4MovieAudioPolicy.TryAttenuation(int.MinValue,out _),"Negative CRT guessed");
        // Real owner state, source guards and observable backend application order.
        var renderer=new Sys4RenderState();renderer.CreateTexture(43,1,1,0);
        var movies=renderer.MovieState;var owner=movies.BindPreparedMovie(43,13419,true);var submitted=new List<int>();
        var audio=new Sys4PreparedMovieAudio(movies,owner,submitted.Add);
        Check(owner.RequestedSoundVolume==10000&&owner.SoundEnabled,"Constructor defaults differ");
        Check(audio.SetEnabled(false)&&submitted.SequenceEqual(new[]{-10000}),"Disable did not apply silence");
        Check(audio.SetVolume(5000)&&owner.RequestedSoundVolume==5000&&submitted.Count==1,"Disabled volume applied/lost");
        Sys4MovieAudioPolicy.TryAttenuation(5000,out var half);
        Check(audio.SetEnabled(true)&&submitted.SequenceEqual(new[]{-10000,half}),"Reenable lost retained volume");
        Check(audio.SetVolume(1)&&submitted[^1]==-13288,"Attenuation clamped");
        var oldEpoch=owner.SourceEpoch;movies.BindPreparedMovie(43,13419,true);
        Check(owner.SourceEpoch!=oldEpoch&&owner.RequestedSoundVolume==1&&owner.SoundEnabled,"Reuse reset audio state");
        Check(!audio.SetEnabled(false)&&!audio.SetVolume(9999)&&submitted.Count==3&&owner.RequestedSoundVolume==1,"Stale source audio applied");
        var fresh=new Sys4PreparedMovieAudio(movies,owner,submitted.Add);
        Check(fresh.SetEnabled(false)&&fresh.SetVolume(-1)&&owner.RequestedSoundVolume==-1,"Disabled signed target lost");
        var gated=false;try{fresh.SetEnabled(true);}catch(NotSupportedException){gated=true;}
        Check(gated&&owner.SoundEnabled&&owner.RequestedSoundVolume==-1&&submitted.Count==4,"Negative recovery/store order guessed");
        fresh.SetEnabled(false);fresh.SetVolume(10000);fresh.SetEnabled(true);
        movies.Retire(43);var count=submitted.Count;
        Check(!fresh.SetVolume(2000)&&!fresh.SetEnabled(false)&&submitted.Count==count,"Retired backend called");
        var foreignRenderer=new Sys4RenderState();foreignRenderer.CreateTexture(43,1,1,0);
        var foreign=foreignRenderer.MovieState.BindPreparedMovie(43,13419,true);gated=false;
        try{_ = new Sys4PreparedMovieAudio(movies,foreign,submitted.Add);}catch(InvalidOperationException){gated=true;}
        Check(gated,"Foreign owner accepted");
        renderer.CreateTexture(44,1,1,0);var noBackend=movies.BindPreparedMovie(44,13419,false);
        var absent=new Sys4PreparedMovieAudio(movies,noBackend,null);
        Check(absent.SetEnabled(false)&&absent.SetVolume(3000)&&absent.SetEnabled(true)&&submitted.Count==count,"Absent interface called");
        renderer.CreateTexture(45,1,1,0);var configuredOwner=movies.BindPreparedMovie(45,13419,true);
        var order=new List<string>();var dependencyReads=0;
        var configuredAudio=new Sys4PreparedMovieAudio(movies,configuredOwner,a=>order.Add("apply:"+a));
        Sys4MovieAudioPolicy.TryAttenuation(3500,out var scaledAttenuation);
        Check(configuredAudio.Configure(0,()=>{order.Add("dependency");return ++dependencyReads;},
            k=>{order.Add(k);return 0;},()=>{order.Add("master");return 5000;},
            c=>{order.Add("volume:"+c);return 7000;}),"Prepared configuration failed");
        Check(configuredOwner.SoundEnabled&&configuredOwner.RequestedSoundVolume==3500&&
            order.SequenceEqual(new[]{"dependency","sound.Music","apply:0","master","dependency","volume:2","apply:"+scaledAttenuation}),"Native repeated selector/application order differs");
        var availableWithoutAudio=new Sys4PreparedMovieAudio(movies,configuredOwner,null);
        Check(availableWithoutAudio.SetVolume(2000)&&configuredOwner.RequestedSoundVolume==2000,"Audio availability conflated with position interface");
        movies.Retire(45);order.Clear();
        Check(!configuredAudio.Configure(0,()=>throw new Exception("Stale dependency read"),
            _=>throw new Exception("Stale config read"),()=>throw new Exception("Stale master read"),
            _=>throw new Exception("Stale volume read"))&&order.Count==0,"Stale configuration evaluated operands");

        var nativeCases=0;var productCases=0;var backends=new List<object>();
        foreach(var tracePath in Directory.EnumerateFiles(nativeTraces,"trace.json",SearchOption.AllDirectories).Order())
        {
            using var document=JsonDocument.Parse(File.ReadAllText(tracePath));var t=document.RootElement;
            Check(t.GetProperty("scope").GetString()=="independent-expression:stopped-volume:muted-delivery:no-buffer-reads:not-original-process","Native scope differs");
            foreach(var row in t.GetProperty("attenuation").EnumerateArray())
            {
                Check(Sys4MovieAudioPolicy.TryAttenuation(row.GetProperty("raw").GetInt32(),out var result)&&result==row.GetProperty("attenuation").GetInt32(),"Independent native attenuation differs");nativeCases++;
            }
            foreach(var row in t.GetProperty("products").EnumerateArray())
            {
                Check(Sys4MovieAudioPolicy.ScaleVolume(row.GetProperty("category").GetInt32(),row.GetProperty("master").GetInt32())==row.GetProperty("scaled").GetInt32(),"Native wrapping product/truncation differs");productCases++;
            }
            var volumes=t.GetProperty("stoppedVolumes");Check(volumes.GetArrayLength()==10,"Stopped volume count differs");
            foreach(var row in volumes.EnumerateArray())
            {
                var request=row.GetProperty("requested").GetInt32();var valid=request is >=-10000 and <=0;
                Check(row.GetProperty("before").GetInt32()==-10000,"Stopped test did not restore mute");
                Check(row.GetProperty("hresult").GetInt32()==(valid?0:unchecked((int)0x80070057))&&row.GetProperty("after").GetInt32()==(valid?request:-10000),"Backend range/rejected state differs");
            }
            foreach(var epoch in t.GetProperty("epochs").EnumerateArray())
            {
                Check(epoch.GetProperty("muted").GetBoolean()&&epoch.GetProperty("current").GetDouble()>=epoch.GetProperty("stop").GetDouble()&&epoch.GetProperty("stop").GetDouble()==.9970056,"Muted native EOF differs");
                var samples=epoch.GetProperty("audioSamples").EnumerateArray().ToArray();
                Check(samples.Length==9&&samples.Sum(s=>s.GetProperty("bytes").GetInt32())==133632,"Numeric PCM block total differs");
                Check(samples.Max(s=>s.GetProperty("end100ns").GetInt64())==7575394,"Numeric PCM endpoint differs");
            }
            Check(t.GetProperty("epochs").GetArrayLength()==3,"Warm/cold epoch count differs");
            backends.Add(new{tracePath,engine=t.GetProperty("arithmeticEngine").GetString(),constructionMs=t.GetProperty("constructionMs").GetDouble(),epochs=t.GetProperty("epochs").Clone()});
        }
        Check(backends.Count==4&&nativeCases==40016&&productCases==256,"Native proof matrix incomplete");
        return new{status="PASS",checks,selectors,nativeAttenuationCases=nativeCases,nativeProductCases=productCases,negativeCrt="explicitly gated",audition=false,backends};
    }
}

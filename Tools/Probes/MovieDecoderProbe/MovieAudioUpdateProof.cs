using Kamidori.Scripting;

static class MovieAudioUpdateProof
{
    public static object Run()
    {
        var checks=0;void Check(bool value,string message){if(!value)throw new Exception(message);checks++;}
        var renderer=new Sys4RenderState();var order=new List<string>();
        var owners=new Dictionary<int,Sys4MovieRecord>();var entries=new List<Sys4MovieAudioPropagation.Entry>();
        var flags=new Dictionary<int,Sys4MovieAudioPropagation.Flags>();
        foreach(var slot in new[]{999,43,0,2})
        {
            renderer.CreateTexture(slot,1,1,0);var owner=renderer.MovieState.BindPreparedMovie(slot,13419,true);owners.Add(slot,owner);
            var audio=new Sys4PreparedMovieAudio(renderer.MovieState,owner,a=>order.Add($"apply:{slot}:{a}"));
            flags[slot]=new(false,0,slot==999?0:0x20000);
            entries.Add(new(audio,()=>{order.Add("flags:"+slot);return flags[slot];}));
        }
        var propagation=new Sys4MovieAudioPropagation(entries);
        var dependency=4;int ReadDependency(){order.Add("dependency");return dependency;}
        flags[43]=new(true,0x40000,0x20000); // Pending SE overrides retained Music.
        Check(propagation.UpdateEnabled(1,0,ReadDependency)==2,"Music category count differs");
        Check(!owners[0].SoundEnabled&&!owners[2].SoundEnabled&&owners[43].SoundEnabled&&owners[999].SoundEnabled,"Pending/retained enable selection differs");
        Check(order.SequenceEqual(new[]{"flags:0","apply:0:-10000","flags:2","apply:2:-10000","flags:43","flags:999","dependency"}),"Slot order/lazy selector differs");
        order.Clear();Check(propagation.UpdateEnabled(1,-1,ReadDependency)==2&&owners[0].SoundEnabled&&owners[2].SoundEnabled,"Runtime Music incorrectly used sign predicate");
        Check(!Sys4MovieAudioPolicy.IsEnabled(1,_=>-1),"Initial Music predicate lost");
        order.Clear();var masters=new Queue<int>(new[]{5000,7000});
        Check(propagation.UpdateCategoryVolume(1,8000,()=>{order.Add("master");return masters.Dequeue();},ReadDependency)==2,"Category volume matching differs");
        Check(owners[0].RequestedSoundVolume==4000&&owners[2].RequestedSoundVolume==5600&&owners[43].RequestedSoundVolume==10000,"Category volume reread old bank or cached master");
        Check(order[0]=="flags:0"&&order[1]=="master"&&order[3]=="flags:2"&&order[4]=="master","Master sampling order differs");
        order.Clear();Check(propagation.UpdateEnabled(2,0,ReadDependency)==1,"Pending SE update missed");
        order.Clear();Check(propagation.UpdateCategoryVolume(2,int.MaxValue,()=>10000,ReadDependency)==1&&owners[43].RequestedSoundVolume==-1&&order.All(s=>!s.StartsWith("apply:")),"Disabled signed wrap/apply differs");
        order.Clear();Check(propagation.UpdateMasterVolume(5000,ReadDependency,c=>{order.Add("owner:"+c);return c*2000;})==4,"Master did not visit all owners");
        Check(owners[0].RequestedSoundVolume==1000&&owners[2].RequestedSoundVolume==1000&&owners[43].RequestedSoundVolume==2000&&owners[999].RequestedSoundVolume==4000,"Master selected wrong current owner volumes");
        Check(order.Where(s=>s.StartsWith("flags:")).SequenceEqual(new[]{"flags:0","flags:2","flags:43","flags:999"}),"Master order differs");
        flags[43]=new(false,0x40000,0x20000);
        Check(propagation.UpdateEnabled(1,1,ReadDependency)==3&&owners[43].SoundEnabled,"Retained flags after pending clear lost");
        dependency=0;flags[999]=new(false,0,0);order.Clear();
        Check(propagation.UpdateMasterVolume(10000,ReadDependency,_=>10000)==4&&owners[999].RequestedSoundVolume==0,"Category zero incorrectly read owner volume");
        renderer.MovieState.BindPreparedMovie(43,13419,true);renderer.MovieState.Retire(2);order.Clear();
        Check(propagation.UpdateMasterVolume(10000,ReadDependency,_=>5000)==2&&order.All(s=>s!="flags:43"&&s!="flags:2"),"Stale/retired source evaluated flags");
        foreach(var invalid in new[]{-1,1000})
        {
            renderer.CreateTexture(invalid,1,1,0);var owner=renderer.MovieState.BindPreparedMovie(invalid,13419,true);var audio=new Sys4PreparedMovieAudio(renderer.MovieState,owner,null);
            var rejected=false;try{_ = new Sys4MovieAudioPropagation(new[]{new Sys4MovieAudioPropagation.Entry(audio,()=>default)});}catch(ArgumentException){rejected=true;}
            Check(rejected,"Bank accepted out-of-range slot");
        }
        var duplicate=false;try{_ = new Sys4MovieAudioPropagation(new[]{entries[0],entries[0]});}catch(ArgumentException){duplicate=true;}
        Check(duplicate,"Duplicate movie slot accepted");
        // Exhaustive selector routing across pending/retained flags and category IDs.
        var routed=0;
        for(var pending=0;pending<2;pending++)for(var mask=0;mask<16;mask++)foreach(var fallback in new[]{-1,0,1,2,3,4,5})foreach(var category in new[]{-1,0,1,2,3,4,5})
        {
            var r=new Sys4RenderState();r.CreateTexture(43,1,1,0);var owner=r.MovieState.BindPreparedMovie(43,13419,true);var applied=0;
            var audio=new Sys4PreparedMovieAudio(r.MovieState,owner,_=>applied++);
            var f=new Sys4MovieAudioPropagation.Flags(pending!=0,mask<<16,((15-mask)&15)<<16);
            var bank=new Sys4MovieAudioPropagation(new[]{new Sys4MovieAudioPropagation.Entry(audio,()=>f)});
            var expected=fallback;var selected=pending!=0?mask:15-mask;
            for(var bit=3;bit>=0;bit--)if((selected&(1<<bit))!=0)expected=bit;
            Check(bank.UpdateEnabled(category,0,()=>fallback)==(expected==category?1:0)&&applied==(expected==category?1:0),"Routing matrix differs");routed++;
        }
        return new{status="PASS",checks,routed,slotOrder="0..999",musicRuntime="nonzero",initialMusic="nonnegative",vmWiring=false};
    }
}

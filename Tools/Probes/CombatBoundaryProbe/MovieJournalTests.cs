using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class MovieJournalTests
{
    private class Backend : ISys4MovieRuntime,ISys4MovieHostWork
    {
        private readonly Sys4Vm vm;private bool started;
        public bool HasPendingHostWork {get;set;}
        internal Backend(Sys4Vm vm)=>this.vm=vm;
        public virtual void Load(int resource,int surface)=>vm.RenderState.MovieState.BindPreparedMovie(surface,resource,true);
        public void Configure(int surface,int flags,Sys4AudioState audio)
        {vm.RenderState.MovieState.TryGet(surface,out var owner);owner.RequestedSoundVolume=2500;owner.SoundEnabled=false;}
        public void Schedule(int surface,int flags,int delay){}
        public double QueryCurrentSeconds(int surface)=>.1239;
        public double QueryStopSeconds(int surface)=>.9970056;
        public void Update(uint clock,bool eligible)
        {if(!started){vm.RenderState.MovieState.BeginBackendPlayback(43);started=true;}else vm.RenderState.MovieState.Retire(43);}
    }
    private sealed class PreparedIdentityBackend : Backend,ISys4PreparedMovieSourceIdentity,ISys4AuthoredMoviePass
    {
        private readonly string hash;
        private bool loaded;
        internal int Queries;
        public bool DeferInstructionContinuation=>true;
        internal PreparedIdentityBackend(Sys4Vm vm,string hash):base(vm)=>this.hash=hash;
        public override void Load(int resource,int surface){base.Load(resource,surface);loaded=true;}
        public string LoadedPayloadSha256(int resource,int surface)
        {
            if(!loaded||resource!=13419||surface!=43)throw new InvalidOperationException("Identity lookup preceded/differed from actual Load.");
            Queries++;return hash;
        }
    }
    internal static void Run(IReadOnlyVfs vfs,string output)
    {
        var cases=0;
        void Check(bool ok,string message){cases++;if(!ok)throw new InvalidOperationException(message);}
        var vm=new Sys4Vm();vm.RenderState.CreateTexture(43,304,304,0);
        var backend=new Backend(vm){HasPendingHostWork=true};
        var journal=new WorkspaceMovieJournal();var writerRuntime=journal.Record(vm,vfs,backend);
        writerRuntime.Load(13419,43);writerRuntime.Configure(43,0,vm.AudioState);writerRuntime.Schedule(43,0,100);
        Check(writerRuntime.QueryStopSeconds(43)==.9970056,"Recorded duration differs.");
        writerRuntime.Update(100,true);writerRuntime.QueryCurrentSeconds(43);backend.HasPendingHostWork=false;writerRuntime.Update(116,true);
        byte[] bytes;
        using(var stream=new MemoryStream())
        {using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))journal.Write(writer);bytes=stream.ToArray();}
        WorkspaceMovieJournal Read(byte[] payload)
        {using var stream=new MemoryStream(payload);using var reader=new BinaryReader(stream);return WorkspaceMovieJournal.Read(reader);}
        var copy=new Sys4Vm();copy.RenderState.CreateTexture(43,304,304,0);
        var replay=Read(bytes).Replay(copy,vfs);
        Check(!((ISys4AuthoredMoviePass)replay).DeferInstructionContinuation,"Older v4 movie histories changed continuation behavior.");
        replay.Load(13419,43);replay.Configure(43,0,copy.AudioState);replay.Schedule(43,0,100);
        copy.RenderState.MovieState.TryGet(43,out var owner);
        Check(owner.RequestedSoundVolume==2500&&!owner.SoundEnabled,"Audio owner observations lost.");
        Check(replay.QueryStopSeconds(43)==.9970056,"Replay substituted duration.");
        replay.Update(100,true);
        Check(((ISys4MovieHostWork)replay).HasPendingHostWork,"Outstanding host work not replayed.");
        Check(owner.IsPlaying&&copy.RenderState.QuerySurfaceMovieStatus(43)==1,"Run observation not published.");
        Check(replay.QueryCurrentSeconds(43)==.1239,"Replay substituted current.");
        replay.Update(116,true);WorkspaceMovieJournal.RequireConsumed(replay);
        Check(!((ISys4MovieHostWork)replay).HasPendingHostWork,"Completed host work remained blocked.");
        Check(copy.RenderState.MovieState.Movies.Count==0&&copy.RenderState.QuerySurfaceMovieStatus(43)==0,"EOF retained owner.");
        void Reject(Action action)
        {try{action();}catch(Exception e)when(e is IOException or InvalidDataException or ArgumentException){cases++;return;}throw new InvalidOperationException("Invalid movie journal accepted.");}
        for(var length=0;length<bytes.Length;length++)Reject(()=>Read(bytes[..length]));
        var malformed=(byte[])bytes.Clone();malformed[4]=255;Reject(()=>Read(malformed));
        malformed=(byte[])bytes.Clone();BitConverter.GetBytes(-1).CopyTo(malformed,0);Reject(()=>Read(malformed));
        malformed=(byte[])bytes.Clone();BitConverter.GetBytes(-1L).CopyTo(malformed,17);Reject(()=>Read(malformed));
        malformed=(byte[])bytes.Clone();BitConverter.GetBytes(double.NaN).CopyTo(malformed,29);Reject(()=>Read(malformed));
        var wrong=new Sys4Vm();wrong.RenderState.CreateTexture(43,304,304,0);var wrongReplay=Read(bytes).Replay(wrong,vfs);
        Reject(()=>wrongReplay.Configure(43,0,wrong.AudioState));
        var clockVm=new Sys4Vm();clockVm.RenderState.CreateTexture(43,304,304,0);var clockReplay=Read(bytes).Replay(clockVm,vfs);
        clockReplay.Load(13419,43);clockReplay.Configure(43,0,clockVm.AudioState);clockReplay.Schedule(43,0,100);clockReplay.QueryStopSeconds(43);
        Reject(()=>clockReplay.Update(101,true));
        Reject(()=>WorkspaceMovieJournal.RequireConsumed(Read(bytes).Replay(new Sys4Vm(),vfs)));
        var preparedVm=new Sys4Vm();preparedVm.RenderState.CreateTexture(43,304,304,0);
        var sourceHash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(vfs.ResolveNumeric(13419).ReadAllBytes()));
        var preparedBackend=new PreparedIdentityBackend(preparedVm,sourceHash);
        var preparedJournal=new WorkspaceMovieJournal();preparedJournal.Record(preparedVm,vfs,preparedBackend).Load(13419,43);
        Check(preparedBackend.Queries==1,"Prepared source identity was not recorded after successful Load.");
        using(var stream=new MemoryStream())
        {
            using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))preparedJournal.Write(writer);
            var freshVm=new Sys4Vm();freshVm.RenderState.CreateTexture(43,304,304,0);
            var preparedReplay=Read(stream.ToArray()).Replay(freshVm,vfs);
            Check(!((ISys4AuthoredMoviePass)preparedReplay).DeferInstructionContinuation,"New policy applied before recorded Load.");
            preparedReplay.Load(13419,43);WorkspaceMovieJournal.RequireConsumed(preparedReplay);
            Check(((ISys4AuthoredMoviePass)preparedReplay).DeferInstructionContinuation,"Authored manager policy lost in fresh replay.");
            var badPolicy=stream.ToArray();BitConverter.GetBytes(2).CopyTo(badPolicy,9);Reject(()=>Read(badPolicy));
            Check(freshVm.RenderState.MovieState.TryGet(43,out var preparedOwner)&&preparedOwner.ResourceId==13419,
                "Prepared hash observation did not verify/replay effective source owner.");
        }
        File.WriteAllText(Path.Combine(output,"movie-journal-contract.txt"),$"PASS\ncases={cases}\nbytes={bytes.Length}\n");
    }
}

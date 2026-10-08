using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Kamidori.Scripting;
using Kamidori.Runtime;

internal static class NativeModalMoviePassTests
{
    private sealed class Bank:ISys4NativeModalMovieBank
    {
        internal readonly HashSet<int> Slots=new();
        internal readonly List<int> Cancelled=new();
        internal int Validations,PendingSlot=-1;
        internal TaskCompletionSource<bool>? Completion;
        public void ValidateModalBank()=>Validations++;
        public bool HasModalOwner(int slot)=>Slots.Contains(slot);
        public Task CancelModalOwner(int slot){Cancelled.Add(slot);return slot==PendingSlot?Completion!.Task:Task.CompletedTask;}
    }
    private sealed class Input:ISys4NativeFlaggedInputHost
    {
        internal uint Edges;internal int Polls;
        public uint ReadConsumingActionMask(){Polls++;var value=Edges;Edges=0;return value;}
        public uint ReadHeldActionMask()=>throw new InvalidOperationException("Modal must not read held input.");
        public uint ReadFlaggedActionMask()=>throw new InvalidOperationException("Modal must not use skip-input family.");
        public void ConsumeEdges()=>throw new InvalidOperationException("Modal must retain consuming edge bits.");
    }
    internal static void Run(string output)
    {
        var checks=0;void Check(bool yes,string why){checks++;if(!yes)throw new InvalidOperationException("Native modal movie pass359: "+why);}
        foreach(var pending in new[]{false,true})foreach(var click in new[]{false,true})foreach(var present in new[]{false,true})
        {
            var bank=new Bank();if(present){bank.Slots.Add(0);bank.Slots.Add(42);bank.Slots.Add(999);}
            var input=new Input{Edges=click?0x12u:2u};var callbacks=new Sys4NativeInputCallbacks();callbacks.AccumulatePendingMask(0x80);
            var sleeps=0;var pass=new Sys4NativeModalMoviePass(bank,input,callbacks,()=>sleeps++);
            Check(pass.Advance(0x2040,0,true,pending,out var flags,out var serviced)&&serviced&&!pass.Active,"whole completed modal pass");
            Check(flags==(present?0x2040u:0x40u)&&sleeps==1&&bank.Validations==1,"clear/reassert2000 scans actual retained bank; exact Sleep0 once");
            Check(input.Polls==(pending?1:0)&&callbacks.PendingMask==(pending?0x82u:0x80u),"local768 controls consuming poll; only10 removed; unrelated bits retained");
            Check(bank.Cancelled.Count==(pending&&click&&present?3:0)&&(!present||bank.Cancelled.Count==0||bank.Cancelled[0]==0&&bank.Cancelled[1]==42&&bank.Cancelled[2]==999),"ascending0..999 cancellation only after captured pending plus click");
        }
        {
            var bank=new Bank{PendingSlot=42,Completion=new(TaskCreationOptions.RunContinuationsAsynchronously)};bank.Slots.UnionWith(new[]{3,42,999});
            var input=new Input{Edges=0x10};var callbacks=new Sys4NativeInputCallbacks();var sleeps=0;
            var pass=new Sys4NativeModalMoviePass(bank,input,callbacks,()=>sleeps++);
            Check(!pass.Advance(0x2000,0,true,true,out var flags,out var serviced)&&flags==0x2000&&!serviced&&pass.Active,"async cancellation blocks final flag and Sleep publication");
            Check(bank.Cancelled.Count==2&&bank.Cancelled[0]==3&&bank.Cancelled[1]==42&&input.Polls==1&&sleeps==0,"one input poll and ascending cursor held at pending owner");
            Check(!pass.Advance(0x2000,0,true,false,out _,out _)&&bank.Cancelled.Count==2&&input.Polls==1,"resume cannot replace captured pending or repoll input");
            var rejected=false;try{pass.Advance(0x2040,0,true,true,out _,out _);}catch(InvalidOperationException){rejected=true;}
            Check(rejected,"changed flags reject at owned transport barrier");
            bank.Completion!.SetResult(true);
            Check(pass.Advance(0x2000,0,true,false,out flags,out serviced)&&serviced&&flags==0x2000&&bank.Cancelled.Count==3&&bank.Cancelled[2]==999&&sleeps==1,"acknowledgment resumes once before retained-bank reassertion");
            bank.Slots.Clear();
            Check(pass.Advance(flags,0,true,true,out flags,out serviced)&&serviced&&flags==0&&input.Polls==2&&sleeps==2,"pre-EOF local768 may poll empty bank; no fabricated presence/extra cancellation");
        }
        {
            var bank=new Bank();var input=new Input();var callbacks=new Sys4NativeInputCallbacks();var sleeps=0;var pass=new Sys4NativeModalMoviePass(bank,input,callbacks,()=>sleeps++);
            Check(pass.Advance(0x2000,1,false,true,out var flags,out var serviced)&&flags==0x2000&&!serviced&&bank.Validations==0,"field635D8 suppresses modal branch before legacy validation");
            Check(pass.Advance(0x40,0,false,true,out flags,out serviced)&&flags==0x40&&!serviced&&input.Polls==0&&sleeps==0,"nonmodal route untouched");
            var rejected=false;try{pass.Advance(0x2000,0,false,true,out _,out _);}catch(NotSupportedException){rejected=true;}
            Check(rejected&&bank.Validations==0&&sleeps==0,"unknown/populated legacy fullscreen owner fails closed before mutation");
        }
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"native-modal-movie-pass359-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Native411A40 constructor-empty56E5C modal branch, retained bank scan/captured local768/consuming input bit10/ascending cancellation/barrier/Sleep0. Owned numeric fixtures; no VM20F installation, original media/audio, native clock/save/video/gameplay acceptance.\"}");
        RunClock360(output);
    }
    internal static void RunClock360(string output)
    {
        var checks=0;void Check(bool yes,string why){checks++;if(!yes)throw new InvalidOperationException("Native modal clock360: "+why);}
        var tick=500u;var samples=0;var sleeps=0;var input=0;
        var record=WorkspaceHostClockJournal.Record(0,0,()=>{samples++;return tick;},duration=>{Check(duration==0,"only native Sleep0 request");sleeps++;});
        var bound=record.Clock.Bind(()=>input);var timer=new Sys4TimerState();timer.AttachNativeClock(bound);
        timer.SleepNativeModalZero();Check(samples==1&&sleeps==1&&timer.VirtualTimeMilliseconds==0,"yield never invents elapsed time or samples clock");
        tick=575;Check(timer.ObserveNativeManager()==75&&samples==2,"actual subsequent observation supplies elapsed time");
        timer.SleepNativeModalZero();Check(timer.VirtualTimeMilliseconds==75&&samples==2&&sleeps==2,"second zero yield preserves recorded native origin");
        var count=record.Journal.Count;var rejected=false;
        try{bound.Sleep(Sys4ClockOperation.ModalSleep,1);}catch(ArgumentOutOfRangeException){rejected=true;}
        Check(rejected&&record.Journal.Count==count&&sleeps==2,"nonzero modal sleep rejects before journal or physical side effect");
        rejected=false;try{bound.Observe(Sys4ClockOperation.ModalSleep);}catch(ArgumentException){rejected=true;}
        Check(rejected&&samples==2&&record.Journal.Count==count,"sleep purpose cannot become fabricated clock observation");
        input=1;tick=600;Check(timer.ObserveNativeManager()==100,"next captured clock independently advances native time");
        using(var stream=new MemoryStream())
        {
            using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))record.Journal.Write(writer,1);
            stream.Position=0;WorkspaceHostClockJournal recovered;
            using(var reader=new BinaryReader(stream,System.Text.Encoding.UTF8,true))recovered=WorkspaceHostClockJournal.Read(reader,1);
            var replay=recovered.Replay();input=0;var restored=new Sys4TimerState();restored.AttachNativeClock(replay.Bind(()=>input));
            restored.SleepNativeModalZero();Check(restored.VirtualTimeMilliseconds==0,"serialized replay retains zero-duration yield without host clock");
            Check(restored.ObserveNativeManager()==75,"replay uses captured observation");restored.SleepNativeModalZero();
            input=1;Check(restored.ObserveNativeManager()==100&&samples==3&&sleeps==2,"replay reproduces clock without any physical sample or sleep");
            replay.RequireConsumed(1);Check(recovered.Count==record.Journal.Count&&stream.Position==stream.Length,"typed journal fully consumed with codec boundaries");
        }
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"native-modal-clock360-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Typed native modal Sleep0/journal codec/replay, no synthesized elapsed time or compatibility save migration. Explicit synthetic clock fixture only, no native timing acceptance.\"}");
    }
}

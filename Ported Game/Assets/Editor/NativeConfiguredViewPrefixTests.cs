using System;
using System.IO;
using System.Collections.Generic;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class NativeConfiguredViewPrefixTests
{
    internal static void Run(IReadOnlyVfs vfs,string fixture,string output)
    {
        var checks=0;void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native view prefix: "+message);}
        var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};WorkspaceSaveService.LoadQuick(session,vfs);
        var vm=session.Prologue!.Vm;var rng=vm.RandomState;var legacy=vm.FieldRenderState;
        var setups=legacy.ViewSetupCount;var vectors=legacy.NormalizedVectorWriteCount+legacy.DirectVectorWriteCount;
        var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var view=vm.RecoverStaticNativeViewPrefix(manager);
        var native=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(native.Length!=752||BitConverter.ToInt32(native,0)!=187)throw new InvalidOperationException("Incomplete static native prefix oracle");
        Check(view.First428==BitConverter.ToInt32(native,4)&&view.Count42C==BitConverter.ToInt32(native,8),"actual saved prefix signed range matches owned native transcription");
        for(var n=0;n<185;n++)Check(view.RecordWord(4*n)==BitConverter.ToUInt32(native,12+4*n),"actual saved prefix raw word"+n);
        Check(view.RecordWord(0)==0&&view.RecordWord(0x34)==0&&view.RecordWord(0x58)==0,"last reached229 supersedes earlier timed channels without invented clock aging");
        Check(vm.RandomState==rng&&legacy.ViewSetupCount==setups&&legacy.NormalizedVectorWriteCount+legacy.DirectVectorWriteCount==vectors,
            "raw recovery preserves RNG and legacy view counters");
        Check(view.IsOwnedBy(manager)&&manager.DirtyB574==1&&!manager.ManagerPassActive,"recovered raw record belongs to required fresh manager; no synthetic draw");
        PreparedFirstViewPassTests.Run(view,manager,output);
        var foreign=new Sys4NativeGraphicsWaitState();var rejected=false;
        try{vm.RecoverStaticNativeViewPrefix(foreign);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&foreign.DirtyB574==0,"foreign graph rejects before record/dirty publication");
        var header=Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN"));
        Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
        Sys4Script Script(params (int opcode,Sys4Argument[] args)[] commands)
        {
            var instructions=new List<Sys4Instruction>();var at=60;
            foreach(var command in commands){instructions.Add(new Sys4Instruction(at,(uint)command.opcode,"numeric-prefix",command.args));at+=4+8*command.args.Length;}
            instructions.Add(new Sys4Instruction(at,2,"end",Array.Empty<Sys4Argument>()));return new Sys4Script(header,instructions.ToArray(),at+4);
        }
        var empty=new Sys4Vm();var emptyManager=new Sys4NativeGraphicsWaitState(empty.TransitionState);rejected=false;
        try{empty.RecoverStaticNativeViewPrefix(emptyManager);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&emptyManager.DirtyB574==0,"missing reached reset witness rejects without defaults");
        var synthetic=new Sys4Vm();var owned=new Sys4NativeGraphicsWaitState(synthetic.TransitionState);
        synthetic.StartRootScript(Script((0x229,new[]{L(-5),L(10),L(0),L(0),L(0)})),"PREFIX_DEFAULT_MATRIX.BIN");synthetic.StepFrame(10);
        var initial=synthetic.RecoverStaticNativeViewPrefix(owned);
        Check(initial.RecordWord(0x6c)==0x3f800000&&synthetic.FieldRenderState.NormalizedXRaw==0,"native constructor identity distinct from legacy absent-scale zero representation");
        synthetic.FieldRenderState.SetDirectVector(7,0,0);rejected=false;
        try{synthetic.RecoverStaticNativeViewPrefix(owned);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"unobserved external legacy mutation rejects");
        synthetic.StartRootScript(Script((0x229,new[]{L(1),L(5),L(10),L(20),L(0)}),
            (0x22f,new[]{L(0),L(300),L(60),L(40),L(0)})),"PREFIX_TIMED_GATE.BIN");synthetic.StepFrame(10);
        synthetic.FieldRenderState.UpdateAnimations(1000);synthetic.FieldRenderState.UpdateAnimations(1400);rejected=false;
        try{synthetic.RecoverStaticNativeViewPrefix(owned);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"legacy settled animation is not native timed prefix completion evidence");
        synthetic.StartRootScript(Script((0x229,new[]{L(1),L(5),L(10),L(20),L(0)}),
            (0x22c,new[]{L(5),L(-7),L(0)}),(0x22a,new[]{L(150),L(125),L(100)})),"PREFIX_STATIC_AFTER_RESET.BIN");synthetic.StepFrame(10);
        var settled=synthetic.RecoverStaticNativeViewPrefix(owned);
        Check(settled.RecordWord(0)==0&&settled.RecordWord(0x58)==0&&settled.RecordWord(0x6c)==0x3fc00000&&settled.RecordWord(0x19c)==0x40a00000,"later native reset/immediate setters prove static prefix");
        Check(initial.First428==-5&&initial.RecordWord(0x19c)==0,"earlier recovered snapshot retains independent raw record");
        synthetic.StartRootScript(Script((0x229,new[]{L(0),L(1),L(16777217),L(0),L(0)})),"PREFIX_UNRECOVERED_NUMERIC.BIN");synthetic.StepFrame(10);rejected=false;
        try{synthetic.RecoverStaticNativeViewPrefix(owned);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"unproved integer-to-native-float prefix domain rejects");
        synthetic.StartRootScript(Script((0x229,new[]{L(0),L(1),new Sys4Argument(99,0),L(0),L(0)})),"PREFIX_FAILED_PIVOT.BIN");synthetic.StepFrame(10);rejected=false;
        try{synthetic.RecoverStaticNativeViewPrefix(owned);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"partial failed reset/pivot does not retain older authoritative prefix");
        File.WriteAllText(Path.Combine(output,"native-configured-view-prefix-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"wordChecks\":187,\"scope\":\"Actual saved static raw view-prefix/native constructor and guards; no retained B5D0/window/manager/presentation/FPS acceptance\"}");
    }
}

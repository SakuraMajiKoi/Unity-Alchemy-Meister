using System;
using System.IO;
using Kamidori.Scripting;

internal static class NativeRecordMatrixTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Native record matrices: "+message);}
        uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
        var manager=new Sys4NativeGraphicsWaitState();
        var source=new uint[185];
        foreach(var at in new[]{0x6c,0xac,0xec,0x12c,0x16c,0x1ac,0x250,0x290})
            for(var n=0;n<16;n++)source[at/4+n]=n%5==0?Raw(1):0;
        source[0x240/4]=0xffffffff;source[0x2dc/4]=0xdeadbeef;
        var copied=new Sys4NativeRecordMatrices(manager,source);
        source[0x2dc/4]=0;
        Check(copied.Word(0x2dc)==0xdeadbeef,"copied record survives source mutation/retirement");
        Check(!copied.SetTimedScale(1,100,2,3,4)&&copied.Word(0x50)==0&&manager.DirtyB574==0&&manager.PendingB57C==0,"inactive timed setter writes nothing");
        copied.SetAnchor(-0f,20.5f,-2);
        copied.SetDraw(7,-3,4,17,24,6,7,8);
        Check(copied.Word(0)==1&&copied.Word(4)==7&&copied.Word(8)==unchecked((uint)-3)&&copied.Word(0x14)==24,"draw active/kind/rectangle native fields");
        Check(copied.Word(0x18)==0x80000000&&copied.Word(0x1c)==Raw(20.5f)&&copied.Word(0x24)==Raw(6)&&copied.Word(0x2c)==Raw(8),"anchor distinct from draw position");
        copied.SetScale(1,2,1);copied.SetTranslation(10,20,30);
        var destination=new uint[185];copied.CopyWordsTo(destination);
        var retained=(uint[])destination.Clone();
        var foreign=new Sys4NativeGraphicsWaitState();Check(!copied.IsOwnedBy(foreign)&&copied.IsOwnedBy(manager),"required owner identity");
        var rejected=false;try{copied.PrepareFiniteMatrices(100,false);}catch(InvalidOperationException){rejected=true;}Check(rejected,"inactive manager reject");
        void Pass(uint clock){manager.ObserveClock(clock);manager.BeginManager(true);}
        Pass(100);rejected=false;try{copied.PrepareFiniteMatrices(101,false);}catch(InvalidOperationException){rejected=true;}Check(rejected,"foreign captured clock reject");
        Check(copied.PrepareFiniteMatrices(100,false),"active static copy evaluates");
        copied.CopyWordsTo(destination);for(var n=0;n<185;n++)Check(destination[n]==retained[n],"static evaluation preserves all retained words");
        manager.EndManager();
        Check(copied.SetTimedScale(0,256,9,10,1)&&copied.SetTimedTranslation(64,256,42,52,62)&&copied.Word(0x34)==0,"both targets share new zero start");
        Pass(100);copied.PrepareFiniteMatrices(100,false);
        Check(copied.Word(0x34)==100&&manager.PendingB57C==1&&copied.PreparedWord(0,0)==Raw(1),"first reached pass owns start");manager.EndManager();
        Pass(164);copied.PrepareFiniteMatrices(164,false);
        Check(copied.PreparedWord(0,0)==Raw(3)&&copied.PreparedWord(0,5)==Raw(4)&&copied.PreparedWord(2,12)==Raw(10),"quarter scale and strict translation delay");
        Check(copied.Word(0x6c)==Raw(1)&&copied.Word(0xac)==Raw(9)&&copied.Word(0x19c)==Raw(10),"intermediate matrices do not overwrite retained bases/targets");manager.EndManager();
        Pass(228);copied.PrepareFiniteMatrices(228,false);
        Check(copied.PreparedWord(0,0)==Raw(5)&&copied.PreparedWord(2,12)==Raw(18),"independent channels same captured clock");manager.EndManager();
        Pass(356);copied.PrepareFiniteMatrices(356,false);
        Check(copied.Word(0x50)==0&&copied.Word(0x6c)==Raw(9)&&copied.Word(0xac)==Raw(1)&&copied.Word(0)==3&&manager.PendingB57C==1,"scale endpoint retains other finite channel");manager.EndManager();
        Pass(420);copied.PrepareFiniteMatrices(420,false);
        Check(copied.Word(0x58)==0&&copied.Word(0x19c)==Raw(42)&&copied.Word(0x1dc)==0&&copied.Word(0)==1&&copied.Word(0x34)==0&&manager.PendingB57C==0&&manager.DirtyB574==1,"last endpoint clears finite/shared start and dirties");manager.EndManager();
        copied.CopyWordsTo(destination);
        Check(destination[0x2dc/4]==0xdeadbeef&&destination[0x240/4]==uint.MaxValue&&destination[6]==retained[6]&&destination[9]==retained[9],"unrelated copied words preserved through endpoints");
        copied.SetTimedTranslation(-10,100,3,4,5);Pass(uint.MaxValue-5);copied.PrepareFiniteMatrices(uint.MaxValue-5,false);
        Check(copied.Word(0x58)==0&&copied.Word(0x19c)==Raw(3),"unsigned wrapped deadline");manager.EndManager();
        copied.SetTimedScale(0,-1,3,4,5);Pass(10);copied.PrepareFiniteMatrices(10,false);
        Check(copied.Word(0x50)==uint.MaxValue&&copied.Word(0x6c)==Raw(9)&&copied.Word(0)==1,"nonpositive duration retained without target copy");manager.EndManager();
        copied.CopyWordsTo(destination);destination[0]=5;destination[0x2d0/4]=1;
        copied=new Sys4NativeRecordMatrices(manager,destination);copied.SetTimedTranslation(60000,100,1,2,3);
        manager.RequestForceCompletion();Pass(20);copied.PrepareFiniteMatrices(20,false);
        Check(copied.Word(0)==7&&copied.Word(0x58)==100&&manager.PendingB57C==0&&manager.DirtyB574==1,"detached finite ambient excludes force/pending but dirties");manager.EndManager();
        copied.CopyWordsTo(destination);destination[0x2d0/4]=0;
        copied=new Sys4NativeRecordMatrices(manager,destination);Pass(21);copied.PrepareFiniteMatrices(21,false);
        Check(manager.PendingB57C==1,"ambient flag does not suppress finite pending");manager.EndManager();
        manager.RequestForceCompletion();Pass(22);copied.PrepareFiniteMatrices(22,false);
        Check(copied.Word(0)==5&&copied.Word(0x58)==0&&copied.Word(0x19c)==Raw(1),"ordinary force completes attached finite channel");manager.EndManager();
        copied.SetTimedScale(0,256,5,6,1);Pass(0);copied.PrepareFiniteMatrices(0,false);Check(copied.Word(0x34)==0,"zero start sentinel");manager.EndManager();
        Pass(1);copied.PrepareFiniteMatrices(1,false);Check(copied.Word(0x34)==1,"zero sentinel recaptured next pass");manager.EndManager();
        foreach(var at in new[]{0x5c})
        {
            copied.CopyWordsTo(destination);destination[at/4]=100;
            var unsupported=new Sys4NativeRecordMatrices(manager,destination);Pass(2);rejected=false;
            try{unsupported.PrepareFiniteMatrices(2,false);}catch(NotSupportedException){rejected=true;}
            Check(rejected&&unsupported.Word(0x34)==destination[0x34/4],"unsupported finite channel rejects before mutation");manager.EndManager();
        }
        Pass(2);rejected=false;try{copied.PrepareFiniteMatrices(2,true);}catch(NotSupportedException){rejected=true;}
        Check(rejected&&copied.Word(0x34)==1,"explicit perspective branch rejects before mutation");
        for(var n=0;n<1000;n++)copied.PrepareFiniteMatrices(2,false);
        var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)copied.PrepareFiniteMatrices(2,false);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"active copied matrix updates allocate zero");manager.EndManager();
        // Independently specified row-vector quarter-turn matrix, not managed trigonometry.
        copied.CopyWordsTo(destination);destination[0]=1;
        destination[0xec/4]=0;destination[0xec/4+1]=Raw(1);
        destination[0xec/4+4]=Raw(-1);destination[0xec/4+5]=0;
        var rotated=new Sys4NativeRecordMatrices(manager,destination);
        rotated.SetAnchor(10,20,0);rotated.SetScale(2,3,1);rotated.SetTranslation(5,7,0);
        var anchorReads=0;var projectionReads=0;
        var host=new Sys4PreparedRecordMatrixHost(rotated,manager,()=>{anchorReads++;return new Sys4NativeAdjustedPivot(10,20,0);},()=>{projectionReads++;return false;});
        Check(!host.MatrixReady&&anchorReads==0&&projectionReads==0,"attach does not prepare/sample/seed record matrix");
        rejected=false;try{host.MatrixWord(0);}catch(InvalidOperationException){rejected=true;}Check(rejected,"unready matrix cannot be consumed");
        Pass(500);Check(host.Update(500)&&host.MatrixReady&&anchorReads==1&&projectionReads==1,"one completed captured composition");
        var expected=new uint[16];expected[1]=Raw(2);expected[4]=Raw(-3);expected[10]=Raw(1);expected[12]=Raw(75);expected[13]=Raw(7);expected[15]=Raw(1);
        for(var n=0;n<16;n++)Check(host.MatrixWord(n)==expected[n],"native anchor/scale/retained rotation/translation order");
        Check(rotated.Word(0x24)==Raw(6)&&rotated.Word(0x28)==Raw(7),"draw position excluded from transformation matrix");
        for(var n=0;n<1000;n++)host.Update(500);
        var matrixAllocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)host.Update(500);
        matrixAllocated=GC.GetAllocatedBytesForCurrentThread()-matrixAllocated;
        Check(matrixAllocated==0,"active composition allocation");manager.EndManager();
        rejected=false;try{new Sys4PreparedRecordMatrixHost(rotated,foreign,()=>throw new Exception("must not query"),()=>false);}catch(ArgumentException){rejected=true;}
        Check(rejected,"foreign owner rejects before producer query");
        var failed=new Sys4PreparedRecordMatrixHost(rotated,manager,()=>throw new InvalidOperationException("fixture unavailable"),()=>false);
        Pass(501);rejected=false;try{failed.Update(501);}catch(InvalidOperationException){rejected=true;}Check(rejected&&!failed.MatrixReady,"failed producer cannot publish temporary identity");manager.EndManager();
        Sys4NativeRotationMath.Prepare();
        rotated.SetRotation(0,0,1,90);
        var nativeQuarter=new uint[16];var primitiveScratch=new float[5];
        Sys4NativeRotationMath.Matrix24(nativeQuarter,0,0,0,1,Sys4NativeRotationMath.Radians24(90),primitiveScratch);
        for(var n=0;n<16;n++)Check(rotated.Word(0xec+4*n)==nativeQuarter[n],"generated immediate rotation stored in retained matrix");
        Check(rotated.Word(0x204)==Raw(90)&&rotated.Word(0x1f4)==Raw(1)&&rotated.Word(0x208)==0,"immediate axis/degrees independent from timed target");
        rotated.SetTimedRotation(40,256,0,1,0,-45);
        Check(rotated.Word(0x34)==0&&rotated.Word(0x40)==40&&rotated.Word(0x54)==256&&rotated.Word(0x208)==Raw(-45)&&rotated.Word(0x1fc)==Raw(1)&&rotated.Word(0x204)==Raw(90),"timed rotation target does not replace current axis/degrees");
        rotated.CopyWordsTo(destination);rejected=false;
        try{rotated.SetRotation(0,0,1,float.NaN);}catch(NotSupportedException){rejected=true;}
        Check(rejected&&rotated.Word(0x204)==destination[0x204/4]&&rotated.Word(0xec)==destination[0xec/4],"unsupported rotation generation cannot mutate raw record");
        File.WriteAllText(Path.Combine(output,"native-record-matrix-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"allocationBytes\":"+(allocated+matrixAllocated)+",\"scope\":\"Copied raw185-word ordinary record, native finite branch fixtures and SSE composition with required synthetic window inputs; no ambient/projection/rotation generation/physical draw/VM/production/native-video/FPS acceptance\"}");
    }
}

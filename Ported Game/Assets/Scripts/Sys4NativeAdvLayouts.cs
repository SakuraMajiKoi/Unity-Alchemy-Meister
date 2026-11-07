#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
//464960/464830 layout construction;58C10/44EE10 startup;453CD0 and44F650.
//Numeric layout/history plus bounded pristine native reset ownership.
//Glyph/history records are produced by Sys4NativeAdvText; read-text queue and non-D3D/error policies remain open.
internal sealed partial class Sys4NativeAdvLayouts
{
    internal sealed class Layout
    {
        private readonly uint[] words=new uint[0xe0/4];
        private readonly bool[] known=new bool[0xe0/4];
        private readonly uint[] resetRecord=new uint[5];
        internal bool ResetRecordWritten {get;private set;}
        internal uint ResetRecordWord(int word)=>ResetRecordWritten&&(uint)word<5?resetRecord[word]:throw new InvalidOperationException("ADV reset record not written");
        internal Layout()
        {
            foreach(var offset in new[]{4,0x24,0x28,0x58,0x64,0x68,0x6c,0x70,0x84,0x88,0xa8,0xac,0xb0,0xb4,0xb8,0xbc,0xc0,0xc4,0xc8,0xcc})Set(offset,0);
            Set(8,2);Set(0x1c,10);Set(0x20,15);Set(0x74,0x3f800000);Set(0x78,0x3f800000);
        }
        internal uint Word(int offset)
        {if(offset<0||offset>=0xe0||(offset&3)!=0||!known[offset/4])throw new NotSupportedException("Unwritten native ADV layout field remains unknown");return words[offset/4];}
        internal void Set(int offset,int value){words[offset/4]=unchecked((uint)value);known[offset/4]=true;}
        //Layout+2C vector of five-word glyph records {flag,x,y,right,bottom};
        //the last record is the pen. Layout+D0 retained 0x30-byte line records.
        private readonly List<int[]> glyphs=new List<int[]>();
        private readonly List<RetainedLine> retained=new List<RetainedLine>();
        private string? face; //Layout+8C;464960 constructor value unrecovered.
        internal int GlyphCount=>glyphs.Count;
        internal int GlyphWord(int index,int word)=>glyphs[index][word];
        internal int[] Glyph(int index)=>glyphs[index];
        internal int RetainedCount=>retained.Count;
        internal RetainedLine Retained(int index)=>retained[index];
        internal string Face=>face??throw new NotSupportedException("Native ADV layout face has no reached write");
        internal void BeginEmptyResetRecord()
        {
            //454A80 clears the glyph vector, then pushes deferred cursor/overflow bounds.
            resetRecord[0]=0;resetRecord[1]=Word(0x1c);resetRecord[2]=Word(0x20);resetRecord[3]=Word(0x24);resetRecord[4]=Word(0x28);ResetRecordWritten=true;
            glyphs.Clear();glyphs.Add(new[]{0,unchecked((int)resetRecord[1]),unchecked((int)resetRecord[2]),unchecked((int)resetRecord[3]),unchecked((int)resetRecord[4])});
        }
        internal void PushGlyph(int flag,int x,int y,int right,int bottom)=>glyphs.Add(new[]{flag,x,y,right,bottom}); //453800.
        internal void ResetEmptyGlyphState()
        {
            //4544E0 clears retained D0 records, empties face8C and zeroes the style snapshot.
            retained.Clear();face="";
            foreach(var offset in new[]{0xac,0xb0,0xa8,0xb8,0xbc,0xb4,0xc0,0xc4,0xc8,0xcc,0x88})Set(offset,0);
        }
        internal void Snapshot(string selectedFace,int size,int effect,uint c550,uint c558,uint c554,int weight,int x568,int y56C)
        {
            //452EF0 copies the face unconditionally and stores the style words.
            face=selectedFace;
            Set(0xac,unchecked((int)c554));Set(0xb0,unchecked((int)c558));Set(0xa8,unchecked((int)c550));Set(0xb8,size);
            Set(0xbc,weight);Set(0xb4,effect);Set(0xc0,x568);Set(0xc4,y56C);
        }
        internal void AddRetained(uint flags,int left,int top,int right,int bottom,int size,int effect,string text,uint c550,uint c558,uint c554,string selectedFace,int weight,int x568,int y56C)
        {
            //454E90 pushes through 454C50, then updates the snapshot unless flag4.
            retained.Add(new RetainedLine(flags,left,top,right,bottom,text));
            if((flags&4)==0)
            {
                if(selectedFace.Length!=0)face=selectedFace;
                Set(0xac,unchecked((int)c554));Set(0xb0,unchecked((int)c558));Set(0xa8,unchecked((int)c550));Set(0xb8,size);
                Set(0xbc,weight);Set(0xb4,effect);Set(0xc0,x568);Set(0xc4,y56C);
            }
            else{Set(0xc8,size);Set(0xcc,weight);}
        }
    }
    internal sealed class RetainedLine
    {
        internal readonly uint Flags;internal readonly int Left,Top,Right,Bottom;internal readonly string Text;
        internal RetainedLine(uint flags,int left,int top,int right,int bottom,string text){Flags=flags;Left=left;Top=top;Right=right;Bottom=bottom;Text=text;}
    }
    //Engine D24 0x48-byte text-history records (457A10 through 454E00).
    internal sealed class TextHistoryRecord
    {
        internal readonly int Slot,Left,Top,Right,Bottom,Effect55C,Size313D4;internal readonly uint Flags,Color550,Color554,Color558;internal readonly string Text;
        internal TextHistoryRecord(int slot,uint flags,int left,int top,int right,int bottom,uint c550,uint c554,uint c558,int effect,int size,string text)
        {Slot=slot;Flags=flags;Left=left;Top=top;Right=right;Bottom=bottom;Color550=c550;Color554=c554;Color558=c558;Effect55C=effect;Size313D4=size;Text=text;}
    }
    private readonly List<TextHistoryRecord> textHistory=new List<TextHistoryRecord>();
    internal int TextHistoryCount=>textHistory.Count;
    internal TextHistoryRecord TextHistoryAt(int index)=>textHistory[index];
    internal void AddTextHistory(int slot,uint flags,int left,int top,int right,int bottom,int size,int effect,uint c550,uint c554,uint c558,string text)
    {
        //457A10 indexes D44 by the caller's already-resolved slot without bounds policy.
        if((uint)slot>=10)throw new NotSupportedException("Native text history slot outside reached domain");
        if(groupStart[slot]){flags|=1;groupStart[slot]=false;}
        textHistory.Add(new TextHistoryRecord(slot,flags,left,top,right,bottom,c550,c554,c558,effect,size,text));
    }
    internal readonly Sys4NativeSurfaceGeometryRegistry Sources;
    private readonly Layout[] layouts=new Layout[10]; //44EE10 ten0xE0 allocations.
    private readonly List<(int Slot,int RecordIndex)> history=new List<(int,int)>();
    private readonly bool[] groupStart=new bool[10];
    //Text+4CC (VM+14E04): 1 after native layout reinitialization (458E6D); 0x80 (41CE30) writes it.
    internal int CurrentSlot {get;set;}=1;
    internal int HistoryCount=>history.Count;
    internal int NativeHistoryClearCount811{get;private set;}
    internal void ClearEmptyTextHistory811()
    {
        //455130 emptyD24 branch: resize D24/D34 to0, retaining capacities.
        //454D50(0)/453890(0) do not reset cursor/group/layout/glyph fields.
        //Nonempty D24 calls453240/4532D0; that cleanup remains unadmitted.
        if(!freshBlockOwnership||textHistory.Count!=0)throw new NotSupportedException("Native history clear requires the proved empty-text branch.");
        history.Clear();NativeHistoryClearCount811++;
    }
    private int historyCursor,historySelection;
    private bool cursorKnown;
    private bool freshBlockOwnership;
    private readonly uint[] legacyDescriptors=new uint[300],legacyBackup=new uint[300];
    internal bool FreshBlockOwnership=>freshBlockOwnership;
    internal int BlockResetCount {get;private set;}
    internal int LastBlockWordOffset {get;private set;}=-1; //405300 initial5800C.
    //VM+63928 wait-indicator timer: 40C2B0->44C930(500) and 0x2BC write +18;0x72 0041C780
    //restarts it (44C8F0) and 00411A40 @00412237 polls 44C950 on the recorded clock.
    internal Sys4NativeDeadlineTimer WaitIndicatorTimer {get;}=new Sys4NativeDeadlineTimer();
    internal int WaitIndicatorPeriod=>WaitIndicatorTimer.Duration;
    internal Sys4NativeReadTextDb ReadText {get;} //Same VM+49F24 owner, independent of layouts.
    private int? waitIndicatorFollowLastGlyph;
    internal int WaitIndicatorFollowLastGlyph=>waitIndicatorFollowLastGlyph??throw new NotSupportedException("Native wait-indicator anchoring has no reached write");
    internal void SetWaitIndicatorFollowLastGlyph(int value)=>waitIndicatorFollowLastGlyph=value; //41D5F0 engine14EA8, no boolean coercion.
    internal void SetWaitIndicatorPeriod(int period)=>WaitIndicatorTimer.SetDuration(period); //44C930:0 becomes1.
    internal void ConfigureWaitIndicator(ReadOnlySpan<int> args)
    {
        if(args.Length!=10)throw new ArgumentException("Native wait-indicator descriptor requires ten words");
        var layout=Require(args[0]);
        //44F750 copies ten words to layout3C..60. Native integer overflow wraps.
        layout.Set(0x3c,args[3]);layout.Set(0x40,args[4]);layout.Set(0x44,args[5]);
        layout.Set(0x48,unchecked(args[4]+args[6]));layout.Set(0x4c,unchecked(args[5]+args[7]));
        layout.Set(0x50,args[1]);layout.Set(0x54,args[2]);layout.Set(0x58,1);layout.Set(0x5c,args[8]);layout.Set(0x60,args[9]);
    }
    internal void InitializeFreshBlockOwnership()
    {
        if(freshBlockOwnership||history.Count!=0||!Sources.FreshDescriptorsInitialized)
            throw new InvalidOperationException("Fresh ADV block ownership requires reached engine descriptor initialization before script writes");
        //40C2B0->48CFE0 fills100 legacy inline descriptors and their backup.
        for(var n=0;n<100;n++){legacyDescriptors[n*3]=uint.MaxValue;legacyDescriptors[n*3+1]=legacyDescriptors[n*3+2]=0;}
        Array.Copy(legacyDescriptors,legacyBackup,300);freshBlockOwnership=true;
    }
    internal uint LegacyBackupWord(int offset)=>freshBlockOwnership&&(uint)offset<300?legacyBackup[offset]:throw new InvalidOperationException("Legacy ADV descriptor owner absent");
    internal void ResetPristineBlock(int slot,uint wordOffset,uint historyFlags5939C,Sys4NativeRecordRegistry records)
    {
        if(!freshBlockOwnership||!ReferenceEquals(records.Surfaces,Sources))
            throw new NotSupportedException("Native ADV reset requires same reached pristine engine/read-text owners");
        slot=Resolve(slot);var layout=layouts[slot];
        layout.BeginEmptyResetRecord();
        if(Sources.BeginTextureWriteForCommand(slot+20,out _)){
            try{if(!Sources.ZeroTextureRowsForCommand(slot+20,checked((int)layout.Word(0x80))))throw new NotSupportedException("Native ADV locked clear owner absent");}
            finally{if(!Sources.EndTextureWriteForCommand(slot+20))throw new InvalidOperationException("Native ADV clear failed to release texture lock");}
        }
        records.EraseRangeForOwner(unchecked((int)layout.Word(0x68)),unchecked((int)layout.Word(0x6c)));
        if((historyFlags5939C&0x80000000u)==0){history.Add((slot,textHistory.Count));groupStart[slot]=true;historyCursor=historySelection=history.Count-1;cursorKnown=true;}
        layout.ResetEmptyGlyphState(); //4544E0 runs after clear/erase/history.
        LastBlockWordOffset=unchecked((int)wordOffset);
        Array.Copy(legacyDescriptors,legacyBackup,300);Sources.CaptureDescriptorBackupForCommand();
        //The caller drains the read-text queue (46FB90) after the 5800C write.
        BlockResetCount++;
    }
    internal Sys4NativeAdvLayouts(Sys4NativeSurfaceGeometryRegistry sources,int drawMode,float factorX,float factorY,Sys4NativeReadTextDb readText)
    {
        Sources=sources??throw new ArgumentNullException(nameof(sources));
        ReadText=readText??throw new ArgumentNullException(nameof(readText));
        if(!sources.SourceSetupAllowed||drawMode!=1||factorX!=1f||factorY!=1f)
            throw new NotSupportedException("Native ADV startup currently requires captured D3D draw-mode1 and unit physical scale");
        for(var n=0;n<layouts.Length;n++)layouts[n]=new Layout();
        WaitIndicatorTimer.SetDuration(500); //40C2B0->44C930.
    }
    private int Resolve(int slot)
    {if(slot==0)slot=CurrentSlot;if((uint)slot>=10)throw new NotSupportedException("Native ADV invalid layout/error policy requires recovery");return slot;}
    internal Layout Require(int slot)=>layouts[Resolve(slot)];
    internal Layout RequireDirectSlot(int slot)=>((uint)slot<10)?layouts[slot]:throw new NotSupportedException("Native direct ADV layout index/error policy requires recovery");
    internal void SetIndicatorHandle(int slot,int handle)=>RequireDirectSlot(slot).Set(0x64,handle); //4210E0 direct table indexing;0 does not mean current.
    internal void SetGlyphRange(int slot,int first,int count){var layout=RequireDirectSlot(slot);layout.Set(0x68,first);layout.Set(0x6c,count);} //421130.
    internal bool GroupStart(int slot)=>groupStart[Resolve(slot)];
    internal (int Slot,int RecordIndex) HistoryAt(int index)=>history[index];
    internal int ReadHistoryCursor()=>cursorKnown?historyCursor:throw new NotSupportedException("Native history cursor has no reached write");
    internal void Define(int slot,int width,int height,int x,int y)
    {
        slot=Resolve(slot);var layout=layouts[slot];
        if(width<=0||height<=0||width>=8388608||height>=8388608)
            throw new NotSupportedException("Native ADV dimension/error policy outside reached domain");
        layout.Set(0xc,x);layout.Set(0x10,y);layout.Set(0x14,width);layout.Set(0x18,height);
        layout.Set(0x7c,width);layout.Set(0x80,height);layout.Set(0x24,width);layout.Set(0x28,height);
        //81FB0 forwards native ordinary kind0; no1F8 movie retirement and no clear.
        if(!Sources.CreateForCommand(slot+20,width,height,0))
            throw new NotSupportedException("Native ADV creation requires prepared canonical physical owner");
        //41C5C0 passes flags0, unlike the other revision's conditional history.
        //D34 entries index the engine D24 text-history count at push time.
        history.Add((slot,textHistory.Count));groupStart[slot]=true;
        historyCursor=historySelection=history.Count-1;cursorKnown=true;
    }
    internal void SetDeferredCursor(int slot,int x,int y)
    {var layout=Require(slot);layout.Set(0x1c,x);layout.Set(0x20,y);} //44F650 only these two words.
    internal void SetCurrentPen(int slot,int x,int y)
    {var layout=Require(slot);if(layout.GlyphCount==0)throw new NotSupportedException("Native452700 requires reached glyph pen");var pen=layout.Glyph(layout.GlyphCount-1);pen[1]=x;pen[2]=y;}
    internal void SetPosition(int slot,int x,int y)
    {var layout=Require(slot);layout.Set(0xc,x);layout.Set(0x10,y);} //44F6B0 (0x198): window origin words only.
    internal void SetOverflowBounds(int slot,int right,int bottom)
    {var layout=Require(slot);layout.Set(0x24,right);layout.Set(0x28,bottom);} //44F680; no clear/history/glyph mutation.
}
public sealed partial class Sys4Vm
{
    private Sys4NativeAdvLayouts? nativeAdvLayouts;
    //405300 (construction) and 40E380 (context clear) write record word5800C=-1;
    //41C620 writes the active record's word offset. Records are stride0x78
    //indexed by 57FA0 (the native input/context slot).
    private readonly int[] nativeContextBlockWord5800C=ClearedContextBlockWords();
    private static int[] ClearedContextBlockWords(){var words=new int[Sys4NativeInputCallbacks.ContextCount];Array.Fill(words,-1);return words;}
    internal int NativeContextBlockWord5800C(int slot)=>nativeContextBlockWord5800C[slot];
    private void DisposeNativeContextRecord(int slot)
    {_nativeInputCallbacks!.DisposeContext(slot);nativeContextBlockWord5800C[slot]=-1;}
    internal void AttachNativeAdvLayouts(Sys4NativeAdvLayouts owner)
    {
        if(nativeAdvLayouts!=null||owner==null||!OwnsNativeSourceTable(owner.Sources)||!ReferenceEquals(owner.ReadText,NativeReadText764))
            throw new InvalidOperationException("Native ADV requires one same-VM canonical source owner");
        if(nativeSaveCandidateIncomplete712&&NativeInterfaceModeWriteCount>0)owner.CurrentSlot=nativeInterfaceModeDetached;
        nativeAdvLayouts=owner;
    }
    private bool TryNativeAdvLayout(Sys4Instruction instruction,out string? error)
    {
        error=null;var count=instruction.Opcode==0x70?5:3;
        if(instruction.ArgumentCount!=count){error="Native ADV layout operand count differs";return false;}
        EntryControlState.SetProgress(1+2*count);
        var args=new int[count];for(var n=count-1;n>=0;n--){args[n]=Read(instruction.Argument(n),out error);if(error!=null)return false;}
        if(instruction.Opcode==0x70)nativeAdvLayouts!.Define(args[0],args[1],args[2],args[3],args[4]);
        else if(instruction.Opcode==0x79)nativeAdvLayouts!.SetDeferredCursor(args[0],args[1],args[2]);
        else nativeAdvLayouts!.SetOverflowBounds(args[0],args[1],args[2]);return true;
    }
    private bool TryNativeAdvReset(Sys4Instruction instruction,out string? error)
    {
        error=null;
        if(instruction.ArgumentCount!=1){error="Native ADV reset operand count differs";return false;}
        //No native timing/read-state inference from legacy BeginBlock snapshots.
        //Host callbacks (57FA0 retained/37 sentinel paths) keep their own owner.
        if(!nativeAdvLayouts!.FreshBlockOwnership||TextState.ReadTextSkipEnabled&&!_activeScriptId.HasValue||NativeHostCallbackActive||
            _nativeInputCallbacks==null||_nativeInputShadowInvalid||(uint)_nativeInputSlot>=Sys4NativeInputCallbacks.ContextCount)return false;
        EntryControlState.SetProgress(3);var slot=Read(instruction.Argument(0),out error);if(error!=null)return false;
        nativeAdvLayouts.ResetPristineBlock(slot,instruction.WordOffset,TbState,_nativeRangeRenderPass!.NativeRecordRegistry!);
        //41C620:(57FB8-57FB4)>>2 of the active record;57FB8 addresses the opcode word.
        nativeContextBlockWord5800C[_nativeInputSlot]=unchecked((int)instruction.WordOffset);
        nativeAdvLayouts.ReadText.Drain(); //41C620 @0041C6B4 46FB90.
        RefreshNativeReadTextSkip(_activeScript!); //41C620 after queue drain and context block publication.
        return true;
    }
    private bool TryNativeAdvHistoryFlag(Sys4Instruction instruction,out string? error)
    {
        error=null;if(instruction.ArgumentCount!=1){error="Native ADV history flag operand count differs";return false;}
        EntryControlState.SetProgress(3);
        //41D750 reads operand1 again when the first result is nonzero.
        var value=Read(instruction.Argument(0),out error);if(error!=null)return false;
        if(value==0){TbState=0x80000000u;return true;}
        value=Read(instruction.Argument(0),out error);if(error!=null)return false;
        if(value==1){TbState=0;return true;}
        error="Native ADV history flag outside recovered boolean error policy";return false;
    }
    private bool TryNativeAdvWaitIndicator(Sys4Instruction instruction,out string? error)
    {
        error=null;if(instruction.ArgumentCount!=11){error="Native grid wait-indicator expects eleven arguments";return false;}
        EntryControlState.SetProgress(23);
        var period=Read(instruction.Argument(10),out error);if(error!=null)return false;
        nativeAdvLayouts!.SetWaitIndicatorPeriod(period); //44C930 before other operand reads.
        Span<int> values=stackalloc int[10];
        for(var n=9;n>=0;n--){values[n]=Read(instruction.Argument(n),out error);if(error!=null)return false;}
        nativeAdvLayouts.ConfigureWaitIndicator(values);
        //4231E0 legacy surface33 creation runs only for DrawMode0; captured
        //owner construction requires native DrawMode1, so it is not reached.
        return true;
    }
    private bool TryNativeAdvIndicatorAnchor(Sys4Instruction instruction,out string? error)
    {
        error=null;if(instruction.ArgumentCount!=1){error="Native wait-indicator anchor expects one argument";return false;}
        EntryControlState.SetProgress(3);
        var value=Read(instruction.Argument(0),out error);if(error!=null)return false;
        nativeAdvLayouts!.SetWaitIndicatorFollowLastGlyph(value);return true;
    }
    private bool TryNativeAdvRecordRange(Sys4Instruction instruction,out string? error)
    {
        error=null;var count=instruction.Opcode==0x212?2:3;
        if(instruction.ArgumentCount!=count){error="Native ADV retained handle/range operand count differs";return false;}
        EntryControlState.SetProgress(1+2*count);Span<int> values=stackalloc int[3];
        for(var n=count-1;n>=0;n--){values[n]=Read(instruction.Argument(n),out error);if(error!=null)return false;}
        if(count==2)nativeAdvLayouts!.SetIndicatorHandle(values[0],values[1]);else nativeAdvLayouts!.SetGlyphRange(values[0],values[1],values[2]);return true;
    }
}
}

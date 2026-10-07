using System;
using System.IO;
using System.Collections.Generic;
using Kamidori.Scripting;
using Kamidori.Runtime;

internal static partial class NativeConfiguredViewVmTests
{
    private sealed class CapturedFontCatalogProducer:ISys4PreparedNativeFontCatalogCommands
    {
        internal readonly Sys4Vm Vm;internal readonly Sys4NativeSurfaceGeometryRegistry Sources;
        internal Func<int> Counter=null!;internal Func<int,string> Namer=null!;
        internal delegate bool Lookup(string query,out int index);
        internal Lookup Finder=null!;
        internal CapturedFontCatalogProducer(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources){Vm=vm;Sources=sources;}
        public bool IsOwnedBy(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources)=>ReferenceEquals(vm,Vm)&&ReferenceEquals(sources,Sources);
        public int Count()=>Counter();public string Name(int index)=>Namer(index);
        public bool Find(string query,out int index)=>Finder(query,out index);
    }
    private sealed class CapturedFontProducer:ISys4PreparedNativeFontCommands
    {
        internal readonly Sys4Vm Vm;internal readonly Sys4NativeSurfaceGeometryRegistry Sources;
        internal Func<int,bool> Size=null!;
        internal Func<bool> Build=null!;
        internal CapturedFontProducer(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources){Vm=vm;Sources=sources;}
        public bool IsOwnedBy(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources)=>ReferenceEquals(vm,Vm)&&ReferenceEquals(sources,Sources);
        public bool SetSizeAndRebuild(int size)=>Size(size);
        public bool Rebuild()=>Build();
    }
    private sealed class CapturedFontSelectionProducer:ISys4PreparedNativeFontSelectionCommands
    {
        internal readonly CapturedFontProducer Fonts;
        internal Func<string,bool> Select=null!;
        internal CapturedFontSelectionProducer(CapturedFontProducer fonts)=>Fonts=fonts;
        public bool IsOwnedBy(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources)=>Fonts.IsOwnedBy(vm,sources);
        public bool SetSizeAndRebuild(int size)=>Fonts.SetSizeAndRebuild(size);
        public bool Rebuild()=>Fonts.Rebuild();
        public bool SelectFaceAndRebuild(string face)=>Select(face);
    }
    private sealed class CapturedTextProducer:ISys4PreparedNativeTextCommands
    {
        internal delegate bool Format(int value,int width,uint flags,ref int x,byte[] bytes,out int length);
        internal readonly Sys4Vm Vm;internal readonly Sys4NativeSurfaceGeometryRegistry Sources;
        internal Format Formatter=null!;
        internal Func<int,int,int,string,bool> Direct=null!;
        internal Func<int,int,int,byte[],int,bool> Numeric=null!;
        internal CapturedTextProducer(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources){Vm=vm;Sources=sources;}
        public bool IsOwnedBy(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources)=>ReferenceEquals(vm,Vm)&&ReferenceEquals(sources,Sources);
        public bool FormatNumeric(int value,int width,uint flags,ref int x,byte[] bytes,out int length)=>Formatter(value,width,flags,ref x,bytes,out length);
        public bool DrawText(int slot,int x,int y,string text)=>Direct(slot,x,y,text);
        public bool DrawAnsi(int slot,int x,int y,byte[] bytes,int length)=>Numeric(slot,x,y,bytes,length);
    }
    private sealed class CapturedWriter:ISys4PreparedNativeSurfaceWriter,ISys4PreparedNativeSurfaceLock
    {
        internal readonly Sys4NativeSurfaceGeometryRegistry Sources;
        internal Func<int,Sys4NativeSurfaceGeometry,Sys4NativeSourceRectangle,uint,int,int> FillCallback=null!;
        internal Func<int,Sys4NativeSurfaceGeometry,(int Result,int Pitch)> LockCallback=null!;
        internal Func<int,Sys4NativeSurfaceGeometry,int> UnlockCallback=null!;
        internal CapturedWriter(Sys4NativeSurfaceGeometryRegistry sources)=>Sources=sources;
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry owner)=>ReferenceEquals(owner,Sources);
        public int Fill(int slot,Sys4NativeSurfaceGeometry geometry,Sys4NativeSourceRectangle rectangle,uint rgb,int alpha)=>FillCallback(slot,geometry,rectangle,rgb,alpha);
        public int Lock(int slot,Sys4NativeSurfaceGeometry geometry,out int pitch){var result=LockCallback(slot,geometry);pitch=result.Pitch;return result.Result;}
        public int Unlock(int slot,Sys4NativeSurfaceGeometry geometry)=>UnlockCallback(slot,geometry);
    }
    private sealed class CapturedCreator:ISys4PreparedNativeSurfaceCreator
    {
        internal readonly Sys4NativeSurfaceGeometryRegistry Sources;
        internal Func<int,bool,Sys4NativeCreatedSurface> ConstructCallback;
        internal Func<Sys4NativeCreatedSurface,int,int,int,int> InitializeCallback;
        internal Action<int,Sys4NativeCreatedSurface> BindCallback;
        internal CapturedCreator(Sys4NativeSurfaceGeometryRegistry sources,Func<int,bool,Sys4NativeCreatedSurface> construct,Func<Sys4NativeCreatedSurface,int,int,int,int> initialize,Action<int,Sys4NativeCreatedSurface> bind)
        {Sources=sources;ConstructCallback=construct;InitializeCallback=initialize;BindCallback=bind;}
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry sources)=>ReferenceEquals(sources,Sources);
        public Sys4NativeCreatedSurface Construct(int slot,bool divided)=>ConstructCallback(slot,divided);
        public int Initialize(Sys4NativeCreatedSurface source,int width,int height,int kind)=>InitializeCallback(source,width,height,kind);
        public void Bind(int slot,Sys4NativeCreatedSurface source)=>BindCallback(slot,source);
    }
    private sealed class CapturedImage:Sys4NativeResolvedImage{internal CapturedImage(int source):base(source){}}
    private sealed class CapturedLoader:ISys4PreparedNativeSurfaceLoader
    {
        internal readonly Sys4NativeSurfaceGeometryRegistry Sources;
        internal Func<int,Sys4NativeResolvedImage> ResolveCallback=null!;
        internal Func<int,bool,Sys4NativeCreatedSurface> ConstructCallback=null!;
        internal Func<Sys4NativeCreatedSurface,Sys4NativeResolvedImage,uint,bool,bool> InitializeCallback=null!;
        internal Action<int,Sys4NativeCreatedSurface> BindCallback=null!;
        internal Action<Sys4NativeResolvedImage> ReleaseCallback=null!;
        internal CapturedLoader(Sys4NativeSurfaceGeometryRegistry sources)=>Sources=sources;
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry sources)=>ReferenceEquals(Sources,sources);
        public Sys4NativeResolvedImage Resolve(int source)=>ResolveCallback(source);
        public Sys4NativeCreatedSurface Construct(int slot,bool divided)=>ConstructCallback(slot,divided);
        public bool Initialize(Sys4NativeCreatedSurface source,Sys4NativeResolvedImage image,uint key,bool divided)=>InitializeCallback(source,image,key,divided);
        public void Bind(int slot,Sys4NativeCreatedSurface source)=>BindCallback(slot,source);
        public void Release(Sys4NativeResolvedImage image)=>ReleaseCallback(image);
    }
    private static void RunRawRecordCommands(Sys4Header header,string output)
    {
        var checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Raw record VM: "+label);}
        uint Raw(float x)=>unchecked((uint)BitConverter.SingleToInt32Bits(x));
        Sys4Argument L(int x)=>new Sys4Argument(0,unchecked((uint)x));
        Sys4Argument F(float x)=>new Sys4Argument(1,Raw(x));
        Sys4Script Script(int op,params Sys4Argument[] args)=>new Sys4Script(header,new[]{new Sys4Instruction(60,(uint)op,"numeric-raw",args)},64+8*args.Length);
        var vm=new Sys4Vm();vm.EnableNativeInputBankShadow();vm.StartRootScript(Script(0x1f6),"RAW_RECORD_VM.BIN");
        var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var records=new Sys4NativeRecordRegistry(manager);
        var state=new Sys4NativeConfiguredViewState(manager);var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?Raw(1):0;
        var pivot=new Sys4PreparedWindowPivotHost(state,manager,()=>1,()=>throw new InvalidOperationException("Unexpected target query"),()=>throw new InvalidOperationException("Unexpected window query"));
        var prepared=Sys4PreparedConfiguredViewHost.CreateWindowAdjusted(state,manager,identity,pivot);
        var host=new RangeHost(prepared,manager,state,records);
        var range=new Sys4NativeRangeRenderPass(vm.RenderState,records,new Sys4NativeDeviceSceneState(0,0,0),manager,host);
        var queue=new Sys4NativeSurfaceTransitionQueue(manager);var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>0);
        var (_,journal)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new InvalidOperationException("Unexpected sleep"));
        vm.AttachRecordedNativePresentation(journal.Bind(()=>0),(ISys4NativeFlaggedInputHost)journal.BindInput(()=>0,new Input()),journal.BindBgm(()=>0,new Bgm()),()=>true,wait,queue,_=>{},range);
        var rng=vm.RandomState;
        Sys4VmTrace Execute(int op,params Sys4Argument[] args){vm.StartRootScript(Script(op,args),"RAW_RECORD_VM.BIN");return vm.StepFrame(1);}
        void Good(int op,params Sys4Argument[] args){var trace=Execute(op,args);Check(trace.StopReason!=Sys4VmStopReason.InvalidOperand&&trace.StopReason!=Sys4VmStopReason.UnsupportedOpcode,"proved command executes "+op.ToString("X"));}
        var fontStartChecks=checks;var fontRecordCount=records.Count;
        foreach(var op in new[]{0x75,0x76,0x77,0x78,0x2bd,0x2db})
        {
            Check(Execute(op,L(19)).StopReason==Sys4VmStopReason.UnsupportedOpcode,"absent canonical font worker cannot execute legacy style "+op.ToString("X"));
        }
        Check(vm.TextState.StyleChangeCount==0&&vm.TextState.FontWeightSetCount==0&&vm.TextState.NativeField55CSetCount==0&&vm.TextState.NativeField313D0SetCount==0,"absent worker preserves preceding selected state");
        var fontProducer=new CapturedFontProducer(vm,records.Surfaces);var fontCalls=0;var sizeCalls=0;
        var foreignFontRejected=false;try{vm.PrepareNativeFontCommands(new CapturedFontProducer(new Sys4Vm(),records.Surfaces));}catch(InvalidOperationException){foreignFontRejected=true;}Check(foreignFontRejected,"font worker requires same VM owner");
        var foreignFontTableRejected=false;try{vm.PrepareNativeFontCommands(new CapturedFontProducer(vm,new Sys4NativeRecordRegistry(manager).Surfaces));}catch(InvalidOperationException){foreignFontTableRejected=true;}Check(foreignFontTableRejected,"font worker requires same source-table owner");
        vm.PrepareNativeFontCommands(fontProducer);
        foreach(var op in new[]{0x75,0x76,0x77,0x78,0x2bd,0x2db})
        {
            var beforeStyles=vm.TextState.StyleChangeCount;var beforeWeight=vm.TextState.FontWeightSetCount;var beforeEffect=vm.TextState.NativeField55CSetCount;var beforeAspect=vm.TextState.NativeField313D0SetCount;
            var beforeCalls=fontCalls+sizeCalls;
            Check(Execute(op).StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==0,"malformed font arity precedes progress/write "+op.ToString("X"));
            Check(Execute(op,new Sys4Argument(98,0)).StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==3,"font read failure follows progress3 "+op.ToString("X"));
            Check(vm.TextState.StyleChangeCount==beforeStyles&&vm.TextState.FontWeightSetCount==beforeWeight&&vm.TextState.NativeField55CSetCount==beforeEffect&&vm.TextState.NativeField313D0SetCount==beforeAspect&&fontCalls+sizeCalls==beforeCalls,"font early failure preserves every state/callback "+op.ToString("X"));
            var value=op switch{0x75=>-15,0x76=>unchecked((int)0xfeca722f),0x77=>unchecked((int)0x8117c593),0x78=>3,0x2bd=>int.MinValue,_=>int.MaxValue};
            bool Observe()
            {
                Check(vm.EntryControlState.Progress==3,"font callback observes native progress3");
                Check(op switch{0x75=>vm.TextState.FontSize==value,0x76=>vm.TextState.PrimaryColorBgr==0x2f72ca,0x77=>vm.TextState.SecondaryColorBgr==0x93c517,0x78=>vm.TextState.NativeField55C==3,0x2bd=>vm.TextState.FontWeight==700,_=>vm.TextState.NativeField313D0==int.MaxValue},"native logical assignment precedes owned font worker");
                var rebindRejected=false;try{vm.PrepareNativeFontCommands(fontProducer);}catch(InvalidOperationException){rebindRejected=true;}Check(rebindRejected,"font callback cannot rebind owner");
                var textRebindRejected=false;try{vm.PrepareNativeTextCommands(new CapturedTextProducer(vm,records.Surfaces));}catch(InvalidOperationException){textRebindRejected=true;}Check(textRebindRejected,"font callback cannot rebind text owner");
                return true;
            }
            fontProducer.Size=size=>{sizeCalls++;Check(op==0x75&&size==value,"075 invokes size worker with signed exact value");return Observe();};
            fontProducer.Build=()=>{fontCalls++;Check(op!=0x75,"other font setters invoke52320 worker");return Observe();};
            vm.SetGlobalInteger(603,value);Good(op,new Sys4Argument(3,603));Good(op,L(value));
            Check(fontCalls+sizeCalls==beforeCalls+2,"same-value font setters still rebuild twice");
        }
        fontProducer.Build=()=>{fontCalls++;return false;};
        var fontDeclined=Execute(0x2db,L(-2));Check(fontDeclined.StopReason==Sys4VmStopReason.InvalidOperand&&fontDeclined.StopLabel.Contains("rebuild")&&vm.TextState.NativeField313D0==-2,"unprepared rebuild retains preceding signed313D0 write");
        fontProducer.Build=()=>{fontCalls++;throw new InvalidOperationException("owned-font-test-failure");};
        var failedFont=false;try{Execute(0x76,L(0x112233));}catch(InvalidOperationException ex){failedFont=ex.Message=="owned-font-test-failure";}
        Check(failedFont&&vm.TextState.PrimaryColorBgr==0x332211,"font exception retains preceding native color assignment");
        vm.PrepareNativeFontCommands(fontProducer); // finally released operation ownership.
        fontProducer.Build=()=>true;Good(0x2db,L(0));Good(0x2bd,L(0));
        Check(vm.TextState.NativeField313D0==0&&vm.TextState.FontWeight==0,"zero aspect/bold writes remain literal");
        Check(records.Count==fontRecordCount&&vm.RandomState==rng&&vm.TextState.DirectDrawCount==0&&vm.TextState.NumericDrawCount==0,"font dispatch preserves record/legacy draw/RNG owners");
        File.WriteAllText(Path.Combine(output,"native-font-command-vm-tests.json"),"{\"status\":\"PASS\",\"checks\":"+(checks-fontStartChecks)+",\"opcodes\":6,\"scope\":\"Actual VM163D0/52320 command sequencing with captured worker; actual raw font rebuild/bootstrap/catalog/aspect/save/factory/video remains required\"}");
        var catalogStartChecks=checks;var legacyCatalogReads=vm.FontCatalogReadCount;var legacyCatalogQueries=vm.FontIndexQueryCount;
        vm.FontCatalog=new[]{"WrongLegacyFace"};vm.FontIndexResolver=_=>throw new InvalidOperationException("Unexpected legacy font resolver");
        foreach(var op in new[]{0x2dc,0x2dd,0x2de})Check(Execute(op).StopReason==Sys4VmStopReason.UnsupportedOpcode,"absent canonical catalog cannot fall through to legacy font lists");
        var catalogProducer=new CapturedFontCatalogProducer(vm,records.Surfaces);
        var foreignCatalog=false;try{vm.PrepareNativeFontCatalogCommands(new CapturedFontCatalogProducer(new Sys4Vm(),records.Surfaces));}catch(InvalidOperationException){foreignCatalog=true;}Check(foreignCatalog,"catalog producer requires same VM");
        var foreignCatalogTable=false;try{vm.PrepareNativeFontCatalogCommands(new CapturedFontCatalogProducer(vm,new Sys4NativeRecordRegistry(manager).Surfaces));}catch(InvalidOperationException){foreignCatalogTable=true;}Check(foreignCatalogTable,"catalog producer requires same source table");
        vm.PrepareNativeFontCatalogCommands(catalogProducer);var catalogCountCalls=0;var catalogNameCalls=0;var catalogFindCalls=0;var catalogCount=3;
        catalogProducer.Counter=()=>
        {
            catalogCountCalls++;Check(vm.EntryControlState.Progress==3,"2DC native progress3 before catalog count");
            var rebind=false;try{vm.PrepareNativeFontCatalogCommands(catalogProducer);}catch(InvalidOperationException){rebind=true;}Check(rebind,"catalog count callback cannot rebind owner");
            return catalogCount;
        };
        catalogProducer.Namer=index=>{catalogNameCalls++;Check(vm.EntryControlState.Progress==5,"2DD native progress5 before name copy");return index switch{0=>"FaceA",1=>"facea",2=>"FaceA",_=>""};};
        catalogProducer.Finder=(string query,out int index)=>{catalogFindCalls++;Check(vm.EntryControlState.Progress==5,"2DE native progress5 before query lookup");index=query switch{"FaceA" or "@FaceA"=>0,"facea" or "@facea"=>1,_=>-1};return query!="unprepared";};
        Good(0x2dc,new Sys4Argument(3,701));Check(vm.TryGetGlobalInteger(701,out var liveCount)&&liveCount==3,"2DC native span count written to destination1");
        catalogCount=-1;Good(0x2dc,new Sys4Argument(3,701));Check(vm.TryGetGlobalInteger(701,out liveCount)&&liveCount==-1,"2DC prepared empty span returns signed minus1");catalogCount=3;
        var countBeforeBadWrite=catalogCountCalls;Check(Execute(0x2dc,new Sys4Argument(99,0)).StopReason==Sys4VmStopReason.InvalidOperand&&catalogCountCalls==countBeforeBadWrite+1&&vm.EntryControlState.Progress==3,"2DC queries before destination error");
        foreach(var index in new[]{-1,int.MinValue,0,1,2,3,int.MaxValue})
        {
            Good(0x2dd,new Sys4Argument(5,703),L(index));
            Check(vm.TryGetGlobalString(703,out var name)&&name==(index switch{0=>"FaceA",1=>"facea",2=>"FaceA",_=>""}),"2DD signed boundaries/copy/empty output");
        }
        var namesBeforeError=catalogNameCalls;
        Check(Execute(0x2dd,new Sys4Argument(99,0),new Sys4Argument(98,0)).StopReason==Sys4VmStopReason.InvalidOperand&&catalogNameCalls==namesBeforeError&&vm.EntryControlState.Progress==5,"2DD invalid index read precedes destination resolution/name copy");
        Check(Execute(0x2dd,new Sys4Argument(99,0),L(1)).StopReason==Sys4VmStopReason.InvalidOperand&&catalogNameCalls==namesBeforeError+1,"2DD selected name copy precedes destination error");
        foreach(var query in new[]{"FaceA","@FaceA","facea","@facea","@@FaceA","FACEA","MissingFace",""})
        {
            vm.SetGlobalString(702,query);Good(0x2de,new Sys4Argument(3,704),new Sys4Argument(5,702));
            Check(vm.TryGetGlobalInteger(704,out var index)&&index==(query switch{"FaceA" or "@FaceA"=>0,"facea" or "@facea"=>1,_=>-1}),"2DE prepared exact case/first-index/one-leading-at semantics");
        }
        var findsBeforeError=catalogFindCalls;
        Check(Execute(0x2de,new Sys4Argument(99,0),new Sys4Argument(98,0)).StopReason==Sys4VmStopReason.InvalidOperand&&catalogFindCalls==findsBeforeError&&vm.EntryControlState.Progress==5,"2DE string read error precedes lookup and destination resolution");
        vm.SetGlobalString(702,"FaceA");Check(Execute(0x2de,new Sys4Argument(99,0),new Sys4Argument(5,702)).StopReason==Sys4VmStopReason.InvalidOperand&&catalogFindCalls==findsBeforeError+1,"2DE lookup precedes destination error");
        vm.SetGlobalString(702,"unprepared");var unknownCatalogQuery=Execute(0x2de,new Sys4Argument(99,0),new Sys4Argument(5,702));Check(unknownCatalogQuery.StopReason==Sys4VmStopReason.InvalidOperand&&unknownCatalogQuery.StopLabel.Contains("query remains unprepared"),"uncached ANSI query gates before destination/legacy resolver");
        foreach(var op in new[]{0x2dc,0x2dd,0x2de})
        {var callsBefore=catalogCountCalls+catalogNameCalls+catalogFindCalls;Check(Execute(op).StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==0&&catalogCountCalls+catalogNameCalls+catalogFindCalls==callsBefore,"catalog malformed arity precedes progress/callback");}
        catalogProducer.Counter=()=>throw new InvalidOperationException("owned-catalog-test-failure");var catalogFailed=false;try{Execute(0x2dc,new Sys4Argument(3,701));}catch(InvalidOperationException ex){catalogFailed=ex.Message=="owned-catalog-test-failure";}Check(catalogFailed,"catalog callback failure retained");vm.PrepareNativeFontCatalogCommands(catalogProducer);catalogProducer.Counter=()=>3;
        Check(vm.FontCatalogReadCount==legacyCatalogReads&&vm.FontIndexQueryCount==legacyCatalogQueries&&vm.RandomState==rng&&records.Count==fontRecordCount,"canonical catalog preserves legacy counters/raw records/RNG");
        File.WriteAllText(Path.Combine(output,"native-font-catalog-command-vm-tests.json"),"{\"status\":\"PASS\",\"checks\":"+(checks-catalogStartChecks)+",\"opcodes\":3,\"scope\":\"Actual VM2DC/2DD/2DE argument/progress/copy/query/write ordering with captured catalog worker; concrete native catalog adapter tested separately; actual startup/font state/aspect/save/factory/video remains required\"}");
        var selectionStart=checks;var faceBefore=vm.TextState.FontFace;var faceCountBefore=vm.TextState.FontFaceSetCount;
        vm.SetGlobalString(709,"FaceFixture");
        Check(Execute(0x1a5,new Sys4Argument(5,709)).StopReason==Sys4VmStopReason.UnsupportedOpcode&&vm.TextState.FontFace==faceBefore&&vm.TextState.FontFaceSetCount==faceCountBefore,"font worker without selection capability blocks legacy face assignment");
        var selector=new CapturedFontSelectionProducer(fontProducer);var selectionCalls=0;
        var foreignSelection=false;try{vm.PrepareNativeFontCommands(new CapturedFontSelectionProducer(new CapturedFontProducer(new Sys4Vm(),records.Surfaces)));}catch(InvalidOperationException){foreignSelection=true;}Check(foreignSelection,"selection capability shares exact VM/font owner");
        vm.PrepareNativeFontCommands(selector);
        selector.Select=face=>
        {
            selectionCalls++;Check(vm.EntryControlState.Progress==3,"1A5 progress3 precedes native selection worker");
            Check(vm.TextState.FontFace==faceBefore&&vm.TextState.FontFaceSetCount==faceCountBefore,"1A5 worker validation precedes logical family assignment");
            var rebind=false;try{vm.PrepareNativeFontCommands(selector);}catch(InvalidOperationException){rebind=true;}Check(rebind,"active selection cannot replace font owner");
            var textRebind=false;try{vm.PrepareNativeTextCommands(new CapturedTextProducer(vm,records.Surfaces));}catch(InvalidOperationException){textRebind=true;}Check(textRebind,"active selection cannot replace text owner");
            var catalogRebind=false;try{vm.PrepareNativeFontCatalogCommands(catalogProducer);}catch(InvalidOperationException){catalogRebind=true;}Check(catalogRebind,"active selection cannot replace catalog owner");
            if(face=="UnpreparedFixture")return false;
            vm.TextState.SetFontFace(face);faceBefore=face;faceCountBefore=vm.TextState.FontFaceSetCount;return true;
        };
        Check(Execute(0x1a5).StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==0&&selectionCalls==0,"1A5 malformed arity precedes progress/callback");
        Check(Execute(0x1a5,new Sys4Argument(98,0)).StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==3&&selectionCalls==0,"1A5 string read failure follows progress and precedes native selection");
        foreach(var face in new[]{"FaceFixture","FaceFixture","facefixture","@FaceFixture","@@FaceFixture",""})
        {
            vm.SetGlobalString(709,face);var beforeCalls=selectionCalls;var beforeSet=vm.TextState.FontFaceSetCount;Good(0x1a5,new Sys4Argument(5,709));
            Check(vm.TextState.FontFace==face&&selectionCalls==beforeCalls+1&&vm.TextState.FontFaceSetCount==beforeSet+1,"1A5 preserves exact input and repeated worker call; worker owns acceptance policy");
        }
        vm.SetGlobalString(709,"UnpreparedFixture");var unknownSelection=Execute(0x1a5,new Sys4Argument(5,709));
        Check(unknownSelection.StopReason==Sys4VmStopReason.InvalidOperand&&unknownSelection.StopLabel.Contains("selection remains unprepared")&&vm.TextState.FontFace==faceBefore&&vm.TextState.FontFaceSetCount==faceCountBefore,"unprepared family gates without early logical assignment");
        selector.Select=face=>{vm.TextState.SetFontFace(face);throw new InvalidOperationException("owned-selection-test-failure");};
        vm.SetGlobalString(709,"PartialFixture");var selectionFault=false;try{Execute(0x1a5,new Sys4Argument(5,709));}catch(InvalidOperationException ex){selectionFault=ex.Message=="owned-selection-test-failure";}
        Check(selectionFault&&vm.TextState.FontFace=="PartialFixture","selection callback fault retains preceding worker-owned assignment");
        vm.PrepareNativeFontCommands(selector);selector.Select=face=>{selectionCalls++;vm.TextState.SetFontFace(face);return true;};Good(0x1a5,new Sys4Argument(5,709));
        Check(records.Count==fontRecordCount&&vm.RandomState==rng&&vm.TextState.DirectDrawCount==0&&vm.TextState.NumericDrawCount==0,"selection dispatch preserves raw records/RNG/legacy draw owners");
        File.WriteAllText(Path.Combine(output,"native-font-selection-vm-tests.json"),"{\"status\":\"PASS\",\"checks\":"+(checks-selectionStart)+",\"opcodes\":1,\"scope\":\"ActualVM1A5 progress/string/callback ordering with captured selection worker; actual2C080 raw/GDI/vector/error policy/font producer/save/factory/video remains required\"}");
        var layoutRecordCount=records.Count;var layoutCount=vm.TextState.LayoutSetCount;
        Good(0x1a4,L(-2),L(3));
        Check(vm.TextState.LayoutFirst==-2&&vm.TextState.LayoutSecond==3&&vm.TextState.LayoutSetCount==layoutCount+1&&vm.EntryControlState.Progress==5,"1A4 publishes5 and writes native signed568/56C pair");
        layoutCount=vm.TextState.LayoutSetCount;
        var badLayoutY=Execute(0x1a4,new Sys4Argument(99,0),new Sys4Argument(98,0));
        Check(badLayoutY.StopReason==Sys4VmStopReason.InvalidOperand&&badLayoutY.StopLabel.Contains("0x62")&&vm.EntryControlState.Progress==5,"1A4 reads Y2 before X1 after native progress5");
        var badLayoutX=Execute(0x1a4,new Sys4Argument(98,0),L(17));
        Check(badLayoutX.StopReason==Sys4VmStopReason.InvalidOperand&&badLayoutX.StopLabel.Contains("0x62")&&vm.TextState.LayoutFirst==-2&&vm.TextState.LayoutSecond==3&&vm.TextState.LayoutSetCount==layoutCount,"1A4 late X error preserves both preceding native offsets");
        var badLayoutArity=Execute(0x1a4,L(11));
        Check(badLayoutArity.StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==0&&vm.TextState.LayoutSetCount==layoutCount,"1A4 malformed arity preserves fresh root progress before native writes");
        vm.SetGlobalInteger(601,int.MaxValue);vm.SetGlobalInteger(602,int.MinValue);
        Good(0x1a4,new Sys4Argument(3,601),new Sys4Argument(3,602));
        Check(vm.TextState.LayoutFirst==int.MaxValue&&vm.TextState.LayoutSecond==int.MinValue&&vm.EntryControlState.Progress==5&&records.Count==layoutRecordCount&&vm.RandomState==rng,"1A4 globals preserve signed offset bits without record allocation or RNG change");
        Good(0x1fb,L(-3),L(43),L(int.MaxValue),L(-7),L(4),L(9),L(16777217),L(-16777217));
        var record=records.RequireExisting(-3);
        Check(record.Word(0)==1&&record.Word(4)==43&&record.Word(8)==int.MaxValue&&record.Word(0x10)==unchecked((uint)(int.MinValue+3))&&record.Word(0x14)==2,"native draw binding/RECT signed wrap");
        Check(record.Word(0x24)==0x4b800000&&record.Word(0x28)==0xcb800000&&record.Word(0x2c)==0&&vm.EntryControlState.Progress==17,"integer FILD position and progress");
        Good(0x217,L(-3),F(3.25f),L(-5),L(0));Check(record.Word(0x18)==Raw(3.25f)&&record.Word(0x1c)==Raw(-5),"anchor same raw slot");
        Good(0x219,L(-3),F(9.5f),L(11),L(0));Check(record.Word(0x24)==Raw(9.5f)&&record.Word(0x28)==Raw(11),"position same raw slot");
        Good(0x1fd,L(-3),L(16777217),F(125),L(100));
        Check(record.Word(0x6c)==Raw(Sys4NativeWindowPivot.DivideInteger24(16777217,100f))&&record.Word(0x80)==Raw(1.25f)&&record.Word(0x68)==1,"exact integer percentage scale");
        Check(record.Word(0x6c)!=Raw(16777216f/100f),"fixture distinguishes premature FILD rounding");
        Good(0x1ff,L(-3),F(-2.25f),L(4),L(0));Check(record.Word(0x19c)==Raw(-2.25f)&&record.Word(0x1a0)==Raw(4),"current translation");
        Good(0x21e,L(-3),L(40),L(300),L(75),L(50),L(100));
        Check(record.Word(0xac)==Raw(.75f)&&record.Word(0xc0)==Raw(.5f)&&record.Word(0x3c)==40&&record.Word(0x50)==300&&record.Word(0x34)==0&&manager.PendingB57C==1,"timed scale native shared start/pending");
        Good(0x220,L(-3),L(25),L(400),F(8.5f),L(9),L(0));
        Check(record.Word(0x1dc)==Raw(8.5f)&&record.Word(0x44)==25&&record.Word(0x58)==400&&record.Word(0x50)==300,"timed translation retains scale channel");
        var retained=new uint[185];record.CopyWordsTo(retained);
        Good(0x21d,L(-3),L(9));Check(records.RequireExisting(9).RetainedWordsEqual(retained),"copy all185 raw words");
        Good(0x217,L(9),L(22),L(23),L(24));
        var other=new uint[185];records.RequireExisting(9).CopyWordsTo(other);
        Good(0x214,L(-3),L(9));Check(record.RetainedWordsEqual(other)&&records.RequireExisting(9).RetainedWordsEqual(retained),"swap payloads preserves original object");
        Good(0x215,new Sys4Argument(3,123),L(9));Check(vm.TryGetGlobalInteger(123,out var activeSource)&&activeSource==43,"query canonical active source");
        Good(0x242,L(9),L(7));Check(records.RequireExisting(9).Word(0x2d0)==7,"control word canonical");
        //242 getters read inactive slots too and never ensure missing IDs.
        Good(0x217,L(300),F(3.75f),F(-4.75f),L(0));
        Good(0x218,L(300),new Sys4Argument(4,201),new Sys4Argument(3,202),new Sys4Argument(4,203));
        Check(vm.TryGetGlobalFloat(201,out var anchorX)&&Raw(anchorX)==Raw(3.75f)&&vm.TryGetGlobalInteger(202,out var anchorY)&&anchorY==-4,"inactive anchor read/native truncating integer destination");
        Good(0x219,L(300),F(8.5f),L(9),L(10));
        Good(0x21a,L(300),new Sys4Argument(4,201),new Sys4Argument(4,202),new Sys4Argument(4,203));
        Check(vm.TryGetGlobalFloat(203,out var positionZ)&&positionZ==10,"position getter retained vector");
        var countBefore=records.Count;
        Good(0x218,L(999),new Sys4Argument(4,201),new Sys4Argument(4,202),new Sys4Argument(4,203));
        Check(records.Count==countBefore&&vm.TryGetGlobalFloat(201,out var missingX)&&missingX==0,"missing getter zero/no ensure");
        var partial=Execute(0x218,L(300),new Sys4Argument(4,201),new Sys4Argument(99,0),new Sys4Argument(4,203));
        Check(partial.StopReason==Sys4VmStopReason.InvalidOperand&&vm.TryGetGlobalFloat(201,out var partialX)&&partialX==3.75f&&vm.TryGetGlobalFloat(203,out var untouchedZ)&&untouchedZ==0,"ordered getter partial writes before invalid destination");
        Good(0x203,L(300),L(1),L(300),L(0x123456));Check(records.RequireExisting(300).Word(0x60)==0xff123456&&records.RequireExisting(300).Word(0x30)==1,"explicit color/clamped alpha inactive allowed");
        Good(0x203,L(300),L(0),L(-1),L(-1));Check(records.RequireExisting(300).Word(0x60)==0xff123456,"negative channels inherit current raw color");
        Good(0x203,L(301),L(0),L(-1),L(-1));Check(records.RequireExisting(301).Word(0x60)==0xffffffff,"missing inherited color white then ensure");
        Good(0x202,L(9),L(45),L(250),L(128),L(-1));Check(records.RequireExisting(9).Word(0x64)==0x80ffffff&&records.RequireExisting(9).Word(0x38)==45&&records.RequireExisting(9).Word(0x4c)==250,"timed color current RGB inheritance/target/start");
        Good(0x239,L(9),L(10),L(1000),L(28),L(7),L(0));Check(records.RequireExisting(9).Word(0x48)==10&&records.RequireExisting(9).Word(0x5c)==1000&&records.RequireExisting(9).Word(0x238)==28&&records.RequireExisting(9).Word(0x23c)==7,"finite atlas fields and active gating");
        Good(0x231,L(300),L(33),L(10),L(5));var ambientRecord=records.RequireExisting(300);
        Check(ambientRecord.Word(0)==4&&ambientRecord.Word(0x230)==33&&ambientRecord.Word(0x238)==10,"ambient atlas activates cyclic bit without draw activation");
        Good(0x232,L(300),L(300),L(100),L(0x654321));Check(ambientRecord.Word(0x240)==0x64654321&&ambientRecord.Word(0x220)==300,"ambient color belongs232");
        Good(0x233,L(300),L(400),L(150),L(125),L(100));Check(ambientRecord.Word(0x250)==Raw(1.5f)&&ambientRecord.Word(0x264)==Raw(1.25f)&&ambientRecord.Word(0x224)==400,"ambient percentage scale belongs233");
        Good(0x234,L(300),L(500),L(0),L(0),L(1));Check(ambientRecord.Word(0x24c)==Raw(1)&&ambientRecord.Word(0x228)==500,"ambient axis belongs234");
        Good(0x235,L(300),L(600),F(10.5f),L(20),L(0));Check(ambientRecord.Word(0x2c0)==Raw(10.5f)&&ambientRecord.Word(0x22c)==600,"ambient translation belongs235");
        Good(0x230,L(300));Check(ambientRecord.Word(0)==0&&ambientRecord.Word(0x230)==0&&ambientRecord.Word(0x220)==0&&ambientRecord.Word(0x2c0)==Raw(10.5f)&&ambientRecord.Word(0x240)==0x64654321,"clear cyclic fields retains target payload");
        countBefore=records.Count;Good(0x239,L(302),L(10),L(100),L(28),L(7),L(0));Check(records.Count==countBefore+1&&records.RequireExisting(302).Word(0x5c)==0,"inactive finite atlas ensures only");
        foreach(var opcode in new[]{0x202,0x203,0x232})
        {
            var timedColor=opcode==0x202;var args=timedColor?new[]{new Sys4Argument(99,0),L(0),L(0),new Sys4Argument(98,0),L(0)}:new[]{new Sys4Argument(99,0),L(0),new Sys4Argument(98,0),L(0)};
            var trace=Execute(opcode,args);Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&trace.StopLabel.Contains("0x62"),"color alpha before ID");
        }
        foreach(var opcode in new[]{0x231,0x239})
        {
            var args=opcode==0x231?new[]{new Sys4Argument(99,0),L(0),L(0),new Sys4Argument(98,0)}:new[]{new Sys4Argument(99,0),L(0),L(0),L(0),L(0),new Sys4Argument(98,0)};
            var trace=Execute(opcode,args);Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&trace.StopLabel.Contains("0x62"),"atlas last argument before ID");
        }
        //After reset, inactive timed command ensures default slot but does not set target/pending.
        Good(0x1f6);var pending=manager.PendingB57C;
        Good(0x21e,L(77),L(10),L(20),L(150),L(100),L(100));
        Check(records.Count==1&&records.RequireExisting(77).Word(0)==0&&records.RequireExisting(77).Word(0x50)==0&&manager.PendingB57C==pending,"inactive timed ensure/default/native pending retention");
        Good(0x215,new Sys4Argument(3,123),L(77));Check(vm.TryGetGlobalInteger(123,out var inactiveSource)&&inactiveSource==-1,"inactive query does not activate");
        Good(0x242,L(78),L(1));Good(0x1f7,L(77),L(2));Check(records.Count==0,"signed half-open raw retirement");
        Good(0x242,L(int.MaxValue),L(1));Good(0x242,L(int.MinValue),L(2));
        Good(0x1f7,L(int.MaxValue),L(2));Check(records.Count==2,"signed wrapped erase empty");
        Good(0x1f7,L(int.MaxValue),L(0));Check(records.Count==1&&records.IdAt(0)==int.MinValue,"zero count single erase");
        Good(0x222,L(0),L(1));Check(manager.DirtyB574==0,"successful inactive range clears retained dirty");
        Good(0x230,L(int.MinValue));Check(manager.DirtyB574==0,"existing ambient clear adds no dirty");
        Good(0x242,L(int.MinValue),L(7));Check(manager.DirtyB574==0,"existing control write adds no dirty");
        Good(0x215,new Sys4Argument(3,123),L(int.MinValue));Check(manager.DirtyB574==0,"query adds no dirty");
        foreach(var op in new[]{0x1f7,0x214,0x21d,0x242})
        {
            var trace=Execute(op,new Sys4Argument(99,0),new Sys4Argument(98,0));
            Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&trace.StopLabel.Contains("0x62")&&vm.EntryControlState.Progress==5&&records.Count==1,"reverse operand error/progress/no mutation");
        }
        foreach(var op in new[]{0x217,0x219,0x1fd,0x1ff,0x21e,0x220})
        {
            var args=op is 0x21e or 0x220?new[]{new Sys4Argument(99,0),L(0),L(20),new Sys4Argument(98,0),L(0),L(0)}:new[]{new Sys4Argument(99,0),new Sys4Argument(98,0),L(0),L(0)};
            var trace=Execute(op,args);Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&trace.StopLabel.Contains("0x62")&&records.Count==1,"numeric read precedes ID and mutation");
        }
        var drawArgs=new Sys4Argument[8];for(var n=0;n<8;n++)drawArgs[n]=L(0);drawArgs[0]=new Sys4Argument(99,0);drawArgs[5]=new Sys4Argument(98,0);
        var badDraw=Execute(0x1fb,drawArgs);Check(badDraw.StopReason==Sys4VmStopReason.InvalidOperand&&badDraw.StopLabel.Contains("0x62")&&vm.EntryControlState.Progress==17&&records.Count==1,"height read first before ID");
        var gate=Execute(0x1fe,L(4),L(0),L(0),L(1),L(90));Check(gate.StopReason==Sys4VmStopReason.UnsupportedOpcode&&records.Count==1,"unprepared raw rotation stops honestly");
        records.PrepareRotationCommands();Check(records.RotationCommandsPrepared,"explicit rotation preparation outside manager");
        vm.SetGlobalInteger(501,16777217);vm.SetGlobalIntegerPointer(901,501);
        Good(0x1fd,L(int.MinValue),new Sys4Argument(6,901),L(100),L(100));
        Check(records.RequireExisting(int.MinValue).Word(0x6c)==Raw(Sys4NativeWindowPivot.DivideInteger24(16777217,100f)),"global pointer numeric FILD before division");
        vm.StartRootScript(Script(0x1fd,L(int.MinValue),new Sys4Argument(12,901),L(100),L(100)),"RAW_LOCAL_POINTER_VM.BIN");
        vm.SetLocalIntegerPointer(901,501);var localPointer=vm.StepFrame(1);
        Check(localPointer.StopReason!=Sys4VmStopReason.InvalidOperand&&records.RequireExisting(int.MinValue).Word(0x6c)==Raw(Sys4NativeWindowPivot.DivideInteger24(16777217,100f)),"local pointer exact numeric value");
        var root=new DirectoryInfo(Path.GetFullPath(output));
        while(root!=null&&!File.Exists(Path.Combine(root.FullName,".github","workspace.instructions.md")))root=root.Parent;
        if(root==null)throw new InvalidOperationException("Raw rotation fixture requires workspace artifact root");
        var fixture=Path.Combine(root.FullName,"Tools/Artifacts/CombatC3Animated/NativeRotationMath223NativeVerified/x86");
        var rotationInput=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var rotationOracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-matrices.bin"));
        Good(0x1fb,L(400),L(43),L(0),L(0),L(1),L(1),L(0),L(0));
        var rotated=records.RequireExisting(400);
        for(var n=0;n<64;n++)
        {
            var a=4+16*n;var rx=BitConverter.ToSingle(rotationInput,a);var ry=BitConverter.ToSingle(rotationInput,a+4);
            var rz=BitConverter.ToSingle(rotationInput,a+8);var degrees=BitConverter.ToSingle(rotationInput,a+12);
            Good(0x1fe,L(400),F(rx),F(ry),F(rz),F(degrees));
            for(var p=0;p<16;p++)Check(rotated.Word(0xec+4*p)==BitConverter.ToUInt32(rotationOracle,4+64*n+4*p),"actual current matrix independent223 oracle");
            Check(rotated.Word(0x204)==Raw(degrees)&&rotated.Word(0x1ec)==Raw(rx),"current axis/angle retained");
            Good(0x21f,L(400),L(10),L(500),F(rx),F(ry),F(rz),F(degrees));
            for(var p=0;p<16;p++)Check(rotated.Word(0x12c+4*p)==BitConverter.ToUInt32(rotationOracle,4+64*n+4*p),"actual timed matrix independent223 oracle");
            Check(rotated.Word(0x40)==10&&rotated.Word(0x54)==500&&rotated.Word(0x34)==0&&manager.PendingB57C==1,"timed rotation shared clock/pending");
        }
        Good(0x21f,L(401),L(10),L(500),L(0),L(0),L(1),L(90));Check(records.RequireExisting(401).Word(0x54)==0&&records.RequireExisting(401).Word(0)==0,"inactive rotation ensures only");
        var badDegrees=Execute(0x1fe,new Sys4Argument(99,0),L(0),L(0),L(1),new Sys4Argument(98,0));
        Check(badDegrees.StopReason==Sys4VmStopReason.InvalidOperand&&badDegrees.StopLabel.Contains("0x62")&&vm.EntryControlState.Progress==11,"rotation fourth numeric before ID/progress");
        //Independent decimal-string packet model; signed glyph index retained.
        Good(0x2da,L(0),L(43),L(100),L(7),L(11),L(20),L(2),L(4));
        var digitsValues=new[]{0,1,9,10,12,99,100,12345,-1,-12,-12345,int.MinValue,int.MaxValue};
        foreach(var value in digitsValues)foreach(var digitCount in new[]{1,2,3,7,10})foreach(var flags in new[]{0,1,2,3,4,5,6,7})
        {
            Good(0x1f6);Good(0x23b,L(10000),L(0),L(value),L(40),L(500),L(digitCount),L(flags));
            var decimalText=((long)value<0?-(long)value:(long)value).ToString(System.Globalization.CultureInfo.InvariantCulture);
            var centered=(flags&2)!=0;var rightAligned=!centered&&(flags&4)!=0;
            var padded=!centered&&!rightAligned&&(flags&1)!=0;
            var displayed=padded?digitCount:Math.Min(digitCount,decimalText.Length);
            Check(records.Count==displayed,"native packed visible digit IDs");
            for(var digit=0;digit<displayed;digit++)
            {
                var glyph=digit<decimalText.Length?decimalText[decimalText.Length-1-digit]-'0':0;
                if(value<0)glyph=-glyph;
                var expectedLeft=100+glyph*13;
                var position=digitCount-1-digit;
                var expectedX=centered?40+position*15-(digitCount-decimalText.Length)*15/2:
                    rightAligned?40+(decimalText.Length-1-digit)*15:40+position*15;
                var drawn=records.RequireExisting(10000+digit);
                Check(drawn.Word(4)==43&&drawn.Word(8)==unchecked((uint)expectedLeft)&&drawn.Word(0x10)==unchecked((uint)(expectedLeft+11))&&drawn.Word(0x14)==27,"signed glyph and source RECT packet");
                Check(drawn.Word(0x24)==Raw(expectedX)&&drawn.Word(0x28)==Raw(500)&&drawn.Word(0x2c)==0,"independent pixel center/right/zero-fill packet");
            }
        }
        Good(0x1f6);Good(0x1fb,L(55),L(43),L(0),L(0),L(1),L(1),L(0),L(0));
        Good(0x23b,L(55),L(0),L(12),L(0),L(0),L(0),L(0));Check(records.Count==0,"zero digit count still single raw erase");
        Good(0x1fb,L(55),L(43),L(0),L(0),L(1),L(1),L(0),L(0));
        var failedPosition=Execute(0x23b,L(55),L(0),L(12),new Sys4Argument(98,0),L(0),L(2),L(0));
        Check(failedPosition.StopReason==Sys4VmStopReason.InvalidOperand&&records.Count==0&&vm.EntryControlState.Progress==15,"raw digit retirement before reached position failure");
        var invalidProfile=Execute(0x23b,new Sys4Argument(99,0),new Sys4Argument(98,0),L(0),L(0),L(0),L(1),L(0));
        Check(invalidProfile.StopReason==Sys4VmStopReason.InvalidOperand&&invalidProfile.StopLabel.Contains("0x62"),"profile read before ID");
        var partialProfile=Execute(0x2da,L(0),L(44),L(200),new Sys4Argument(98,0),L(0),L(0),L(0),L(0));
        Check(partialProfile.StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==17,"configuration partial writes before next read failure");
        Good(0x23b,L(56),L(0),L(1),L(0),L(0),L(1),L(0));
        Check(records.RequireExisting(56).Word(4)==44&&records.RequireExisting(56).Word(8)==213&&records.RequireExisting(56).Word(0xc)==7,"partial config retains old known later fields");
        Execute(0x2da,L(10),L(44),new Sys4Argument(98,0),L(0),L(0),L(0),L(0),L(0));
        var unknownProfile=Execute(0x23b,L(57),L(10),L(1),L(0),L(0),L(1),L(0));
        Check(unknownProfile.StopReason==Sys4VmStopReason.InvalidOperand,"unknown profile tail not fabricated after first partial setup");
        Good(0x2da,L(0),L(43),L(100),L(7),L(11),L(20),L(2),L(4));Good(0x1f6);
        Good(0x1fb,L(int.MaxValue),L(43),L(0),L(0),L(1),L(1),L(0),L(0));
        Good(0x217,L(int.MaxValue),F(8.5f),L(9),L(0));Good(0x1fd,L(int.MaxValue),L(175),L(125),L(100));
        var retainedDigit=new uint[185];records.RequireExisting(int.MaxValue).CopyWordsTo(retainedDigit);
        Good(0x23b,L(int.MaxValue),L(0),L(12),L(0),L(0),L(2),L(0));
        retainedDigit[2]=126;retainedDigit[3]=7;retainedDigit[4]=137;retainedDigit[5]=27;retainedDigit[9]=Raw(15);
        var updatedDigit=records.RequireExisting(int.MaxValue);
        for(var n=0;n<185;n++)Check(updatedDigit.Word(4*n)==retainedDigit[n],"wrapped erase retains full existing payload except native draw fields");
        Check(records.Count==2&&records.RequireExisting(int.MinValue).Word(8)==113,"packed output ID wraps signed boundary");
        Good(0x1f6);Good(0x23b,L(60),L(0),L(0),L(0),L(0),L(int.MinValue),L(0));
        Check(records.Count==1&&records.RequireExisting(60).Word(0x24)==Raw(unchecked(int.MaxValue*15)),"wrapped last-position and skipped invisible numeric tail");
        Good(0x2da,L(1),L(43),L(int.MaxValue),L(int.MaxValue),L(4),L(7),L(int.MaxValue),L(int.MaxValue));
        Good(0x1f6);Good(0x23b,L(61),L(1),L(-2),L(int.MaxValue),L(-16777217),L(3),L(0));
        int Wrap(long x)=>unchecked((int)x);
        var expectedOverflowLeft=Wrap((long)int.MaxValue-2L*Wrap((long)int.MaxValue+4));
        var expectedOverflowX=Wrap((long)int.MaxValue+Wrap(2L*Wrap((long)int.MaxValue+4)));
        var overflowDigit=records.RequireExisting(61);
        Check(overflowDigit.Word(8)==unchecked((uint)expectedOverflowLeft)&&overflowDigit.Word(0x14)==unchecked((uint)Wrap((long)int.MaxValue+7))&&overflowDigit.Word(0x24)==Raw(expectedOverflowX)&&overflowDigit.Word(0x28)==Raw(-16777217),"independent widened integer wrap and FILD storage packet");
        var geometry=records.Surfaces.CaptureForSetup(7,123,456,new Sys4NativeSourceRectangle(0,0,17,13));
        Good(0x208,L(7),new Sys4Argument(3,201),new Sys4Argument(3,202));
        Check(vm.TryGetGlobalInteger(201,out var nativeWidth)&&nativeWidth==123&&vm.TryGetGlobalInteger(202,out var nativeHeight)&&nativeHeight==456&&vm.EntryControlState.Progress==7,"captured native metrics independent of upload bounds");
        Good(0x209,L(7),L(int.MaxValue),L(-7),L(4),L(9));
        Check(geometry.Bounds.Left==int.MaxValue&&geometry.Bounds.Top==-7&&geometry.Bounds.Right==int.MinValue+3&&geometry.Bounds.Bottom==2&&geometry.Width==123&&geometry.Height==456&&vm.EntryControlState.Progress==11,"native repeated rectangle reads/wrapped bounds preserve metrics");
        Good(0x208,L(8),new Sys4Argument(3,201),new Sys4Argument(3,202));
        Check(vm.TryGetGlobalInteger(201,out nativeWidth)&&nativeWidth==0&&vm.TryGetGlobalInteger(202,out nativeHeight)&&nativeHeight==0,"missing native metrics zero without source creation");
        var partialMetrics=Execute(0x208,L(7),new Sys4Argument(3,201),new Sys4Argument(98,0));
        Check(partialMetrics.StopReason==Sys4VmStopReason.InvalidOperand&&vm.TryGetGlobalInteger(201,out nativeWidth)&&nativeWidth==123,"ordered metrics destination partial publication");
        var failedBounds=Execute(0x209,new Sys4Argument(99,0),new Sys4Argument(98,0),L(0),L(1),L(1));
        Check(failedBounds.StopReason==Sys4VmStopReason.InvalidOperand&&failedBounds.StopLabel.Contains("0x62")&&geometry.Bounds.Left==int.MaxValue,"bounds coordinate failure precedes source read and mutation");
        Check(Execute(0x209,L(8),L(0),L(0),L(1),L(1)).StopReason==Sys4VmStopReason.InvalidOperand,"missing bounds owner remains gated");
        Check(Execute(0x208,L(1000),new Sys4Argument(3,201),new Sys4Argument(3,202)).StopReason==Sys4VmStopReason.InvalidOperand&&Execute(0x208,L(-1),new Sys4Argument(3,201),new Sys4Argument(3,202)).StopReason==Sys4VmStopReason.InvalidOperand,"unsigned source error policy remains gated");
        Good(0x1f6);Check(records.Surfaces.IsCurrent(7,geometry),"record reset preserves independent source table");
        manager.BeginManager(true);var captureRejected=false;try{records.Surfaces.CaptureForSetup(7,1,1,geometry.Bounds);}catch(InvalidOperationException){captureRejected=true;}manager.EndManager();
        Check(captureRejected&&records.Surfaces.IsCurrent(7,geometry),"source setup rejected during active manager");
        var replacement=records.Surfaces.CaptureForSetup(7,321,654,geometry.Bounds);
        Check(!records.Surfaces.IsCurrent(7,geometry)&&records.Surfaces.IsCurrent(7,replacement),"replaced geometry identity retires old binding");
        var allocationStart=GC.GetAllocatedBytesForCurrentThread();var hotOk=true;
        for(var n=0;n<10000;n++){hotOk&=records.Surfaces.WriteBoundsExisting(7,new Sys4NativeSourceRectangle(0,0,n,n));records.Surfaces.ReadMetrics(7,out nativeWidth,out nativeHeight);hotOk&=nativeWidth==321&&nativeHeight==654&&records.Surfaces.IsCurrent(7,replacement);}
        var geometryAllocations=GC.GetAllocatedBytesForCurrentThread()-allocationStart;
        Check(hotOk&&geometryAllocations==0,"mutable source bounds/metrics/current identity zero hot allocations");
        records.Surfaces.RetireForSetup(7);Check(!records.Surfaces.IsCurrent(7,replacement)&&!records.Surfaces.WriteBoundsExisting(7,geometry.Bounds),"retired geometry cannot receive bounds writes");
        var releasedGeometry=records.Surfaces.CaptureForSetup(7,123,456,new Sys4NativeSourceRectangle(0,0,17,13));
        var lockedGeometry=records.Surfaces.CaptureForSetup(8,321,654,releasedGeometry.Bounds);var movieStops=0;var sourceStops=0;var destructorOrder=false;
        records.Surfaces.CaptureReleaseFactsForSetup(7,1234,0,()=>{movieStops++;vm.SetGlobalInteger(501,8);},()=>{sourceStops++;destructorOrder=records.Surfaces.IsCurrent(7,releasedGeometry)&&records.Surfaces.TryReadResourceIdentity(7,out var id)&&id==-1;});
        records.Surfaces.CaptureReleaseFactsForSetup(8,5678,1,null,()=>{sourceStops++;});
        Good(0x216,new Sys4Argument(3,201),L(7));Check(vm.TryGetGlobalInteger(201,out var resourceIdentity)&&resourceIdentity==1234&&vm.EntryControlState.Progress==5,"canonical resource identity from independent reload metadata");
        vm.SetGlobalInteger(501,7);vm.SetGlobalIntegerPointer(901,501);Good(0x1fa,new Sys4Argument(6,901));
        Check(movieStops==1&&sourceStops==0&&records.Surfaces.IsCurrent(7,releasedGeometry)&&records.Surfaces.IsCurrent(8,lockedGeometry)&&vm.EntryControlState.Progress==3,"movie retirement precedes second pointer read; locked second slot retained");
        Good(0x216,new Sys4Argument(3,201),L(8));Check(vm.TryGetGlobalInteger(201,out resourceIdentity)&&resourceIdentity==5678,"locked release preserves reload identity");
        Good(0x1fa,L(7));Check(sourceStops==1&&destructorOrder&&!records.Surfaces.IsCurrent(7,releasedGeometry)&&movieStops==1,"resource identity cleared before destructor, geometry null after, movie retired once");
        Good(0x216,new Sys4Argument(3,201),L(7));Check(vm.TryGetGlobalInteger(201,out resourceIdentity)&&resourceIdentity==-1,"unlocked source release reports native absent resource");
        Good(0x1fa,L(7));Check(sourceStops==1&&movieStops==1,"repeated absent source release no repeated destruction");
        records.Surfaces.CaptureReleaseFactsForSetup(9,999,0,null,null);Good(0x1fa,L(9));Good(0x216,new Sys4Argument(3,201),L(9));
        Check(vm.TryGetGlobalInteger(201,out resourceIdentity)&&resourceIdentity==-1,"missing unlocked source still clears metadata");
        Check(Execute(0x216,new Sys4Argument(98,0),L(8)).StopReason==Sys4VmStopReason.InvalidOperand&&records.Surfaces.IsCurrent(8,lockedGeometry),"resource destination failure preserves source ownership");
        Check(Execute(0x216,new Sys4Argument(98,0),new Sys4Argument(99,0)).StopLabel.Contains("0x63"),"resource source read precedes destination");
        Check(Execute(0x1fa,L(10)).StopReason==Sys4VmStopReason.InvalidOperand,"unknown movie/source ownership rejected");
        Check(Execute(0x1f8,L(10),L(1),L(1),L(0)).StopReason==Sys4VmStopReason.InvalidOperand&&Execute(0x1f9,L(43),L(10),L(-1)).StopReason==Sys4VmStopReason.InvalidOperand,"raw unjoined loaders cannot fall through to legacy resources");
        var createdRetirements=0;var creationBindings=0;var constructCalls=0;var dividedConstruction=false;var initializeResult=0;Sys4NativeCreatedSurface latestCreated=null!;
        records.Surfaces.CaptureReleaseFactsForSetup(7,-1,0,()=>{movieStops++;vm.SetGlobalInteger(501,8);},null);
        records.Surfaces.CaptureReleaseFactsForSetup(8,5678,1,null,()=>{sourceStops++;Check(records.Surfaces.TryReadResourceIdentity(8,out var oldIdentity)&&oldIdentity==-1&&records.Surfaces.TryReadCreatedFlag728(8,out var flag)&&flag==1&&records.Surfaces.IsCurrent(8,lockedGeometry),"creation metadata before unconditional locked destructor");});
        var creator=new CapturedCreator(records.Surfaces,(slot,divided)=>{constructCalls++;dividedConstruction=divided;Check(slot==8&&!records.Surfaces.IsCurrent(8,lockedGeometry),"old source removed before new construction");return latestCreated=new Sys4NativeCreatedSurface(()=>{createdRetirements++;});},
            (source,width,height,kind)=>{Check(records.Surfaces.IsCurrent(8,source.Geometry)&&!source.Geometry.MetricsKnown&&width==31&&height==29,"new native owner assigned before virtual initialize; unknown metrics retained");return initializeResult;},
            (slot,source)=>{creationBindings++;Check(slot==8&&source.Geometry.Width==31&&source.Geometry.Height==29&&source.Geometry.Bounds.Left==0&&source.Geometry.Bounds.Top==0&&source.Geometry.Bounds.Right==31&&source.Geometry.Bounds.Bottom==29&&source.Geometry.NativeKind418==(dividedConstruction?3:0),"native authored dimensions/kind/bounds before physical bind");});
        records.Surfaces.PrepareCreator(creator);vm.SetGlobalInteger(501,7);Good(0x1f8,new Sys4Argument(6,901),L(31),L(29),L(0));
        Check(movieStops==2&&sourceStops==2&&constructCalls==1&&creationBindings==1&&!dividedConstruction&&vm.EntryControlState.Progress==9,"creation retires first movie before reverse reads and repeated ID selects new slot");
        Good(0x208,L(8),new Sys4Argument(3,201),new Sys4Argument(3,202));Check(vm.TryGetGlobalInteger(201,out nativeWidth)&&nativeWidth==31&&vm.TryGetGlobalInteger(202,out nativeHeight)&&nativeHeight==29,"actual created source native metrics producer");
        var createOrder=Execute(0x1f8,L(8),new Sys4Argument(99,0),new Sys4Argument(99,0),new Sys4Argument(98,0));
        Check(createOrder.StopReason==Sys4VmStopReason.InvalidOperand&&createOrder.StopLabel.Contains("0x62")&&constructCalls==1&&creationBindings==1,"kind read precedes height/width and mutation");
        initializeResult=-1;var failedCreation=Execute(0x1f8,L(8),L(31),L(29),L(3));
        Check(failedCreation.StopReason==Sys4VmStopReason.InvalidOperand&&createdRetirements==1&&dividedConstruction&&records.Surfaces.IsCurrent(8,latestCreated.Geometry)&&!latestCreated.Geometry.MetricsKnown&&creationBindings==1,"failed initialize retains native new unknown owner; no bind");
        Check(Execute(0x208,L(8),new Sys4Argument(3,201),new Sys4Argument(3,202)).StopReason==Sys4VmStopReason.InvalidOperand,"unknown initialized fields never substituted with zeros");
        initializeResult=0;Good(0x1f8,L(8),L(31),L(29),L(3));Check(createdRetirements==2&&creationBindings==2&&latestCreated.Geometry.NativeKind418==3,"successful divided replacement publishes native bounds/kind");
        var foreignCreator=new CapturedCreator(new Sys4NativeRecordRegistry(manager).Surfaces,creator.ConstructCallback,creator.InitializeCallback,creator.BindCallback);var creatorRejected=false;try{records.Surfaces.PrepareCreator(foreignCreator);}catch(ArgumentException){creatorRejected=true;}Check(creatorRejected,"creation backend must share same source table");
        var imageResolves=0;var imageReleases=0;var imageBindings=0;var imageRetirements=0;var movieBeforeResolve=false;var expectedPriorIdentity=-1;var uploadSuccess=true;uint expectedKey=0;Sys4NativeCreatedSurface latestLoaded=null!;
        var loader=new CapturedLoader(records.Surfaces);
        loader.ResolveCallback=source=>{imageResolves++;Check(source==43,"image source read before archive resolution");vm.SetGlobalInteger(501,8);return new CapturedImage(source);};
        loader.ConstructCallback=(slot,divided)=>{Check(slot==8&&records.Surfaces.TryReadResourceIdentity(8,out var oldIdentity)&&oldIdentity==expectedPriorIdentity,"load destroys old source before construction without early metadata reset");return latestLoaded=new Sys4NativeCreatedSurface(()=>{imageRetirements++;});};
        loader.InitializeCallback=(source,image,key,divided)=>{var loadReentryRejected=false;try{records.Surfaces.LoadForCommand(image,8,key,divided);}catch(InvalidOperationException){loadReentryRejected=true;}Check(loadReentryRejected,"native source load callback cannot reenter");var earlyLeaseReleaseRejected=false;try{records.Surfaces.ReleaseResolvedImage(image);}catch(InvalidOperationException){earlyLeaseReleaseRejected=true;}Check(earlyLeaseReleaseRejected,"archive lease cannot close during source initialize");Check(records.Surfaces.IsCurrent(8,source.Geometry)&&!source.Geometry.MetricsKnown&&image.SourceId==43&&key==expectedKey,"new loaded owner assigned before virtual upload with packed native key");source.Geometry.InitializeCreated(12,34,divided?3:0);return uploadSuccess;};
        loader.BindCallback=(slot,source)=>{imageBindings++;Check(slot==8&&records.Surfaces.TryReadResourceIdentity(8,out var oldIdentity)&&oldIdentity==expectedPriorIdentity&&source.Geometry.Width==12&&source.Geometry.Height==34,"physical image initialized/bound before reload metadata publication");};
        loader.ReleaseCallback=image=>{imageReleases++;Check(image.SourceId==43,"resolved archive owner released");};
        records.Surfaces.PrepareLoader(loader);records.Surfaces.CaptureReleaseFactsForSetup(9,999,0,()=>{movieBeforeResolve=imageResolves==0;vm.SetGlobalInteger(501,7);},null);
        vm.SetGlobalInteger(501,9);Good(0x1f9,L(43),new Sys4Argument(6,901),L(-1));
        Check(movieBeforeResolve&&imageResolves==1&&imageReleases==1&&imageBindings==1&&records.Surfaces.TryReadResourceIdentity(8,out var loadedIdentity)&&loadedIdentity==43&&records.Surfaces.TryReadCreatedFlag728(8,out var loadedFlag)&&loadedFlag==0,"movie then resolve/repeated slot then upload/metadata/archive release");
        expectedPriorIdentity=43;
        foreach(var tiled in new[]{false,true})foreach(var rawKey in new[]{int.MinValue,-1,0,0x123456,int.MaxValue})
        {
            expectedKey=rawKey<0?0u:unchecked((uint)((long)(rawKey&0xffffff)+0xff000000L));
            Good(tiled?0x249:0x1f9,L(43),L(8),L(rawKey));
            Check(records.Surfaces.TryReadResourceIdentity(8,out loadedIdentity)&&loadedIdentity==(tiled?-1:43)&&records.Surfaces.TryReadColorKey71C(8,out var storedKey)&&storedKey==expectedKey&&latestLoaded.Geometry.NativeKind418==(tiled?3:0),"native ordinary/divided loader identity/key/geometry owner");
            expectedPriorIdentity=tiled?-1:43;
        }
        expectedKey=0xff123456u;uploadSuccess=false;var failedUpload=Execute(0x1f9,L(43),L(8),L(0x123456));
        Check(failedUpload.StopReason==Sys4VmStopReason.InvalidOperand&&records.Surfaces.IsCurrent(8,latestLoaded.Geometry)&&latestLoaded.Geometry.MetricsKnown&&records.Surfaces.TryReadResourceIdentity(8,out loadedIdentity)&&loadedIdentity==-1&&records.Surfaces.TryReadColorKey71C(8,out var failureKey)&&failureKey==0xffffffffu&&records.Surfaces.TryReadCreatedFlag728(8,out loadedFlag)&&loadedFlag==0&&imageBindings==11&&imageReleases==12,"failed upload preserves partial initialized source/prior key/flag, clears resource and releases archive");
        var resolvesBeforeError=imageResolves;var invalidSourceLoad=Execute(0x1f9,new Sys4Argument(98,0),L(8),new Sys4Argument(99,0));
        Check(invalidSourceLoad.StopReason==Sys4VmStopReason.InvalidOperand&&invalidSourceLoad.StopLabel.Contains("0x62")&&imageResolves==resolvesBeforeError,"source read error before resolution/key");
        var badKey=Execute(0x1f9,L(43),L(8),new Sys4Argument(98,0));
        Check(badKey.StopReason==Sys4VmStopReason.InvalidOperand&&imageResolves==resolvesBeforeError+1&&imageReleases==13&&imageBindings==11,"key read follows resolve; owned lease cleanup on gated operand failure");
        Check(imageRetirements==11,"each loaded replacement retires exactly prior native source");
        var foreignImageRejected=false;try{records.Surfaces.LoadForCommand(new CapturedImage(43),8,0,false);}catch(InvalidOperationException){foreignImageRejected=true;}Check(foreignImageRejected,"foreign image lease rejected before source mutation");
        var ownedLease=records.Surfaces.ResolveImageForCommand(43)!;var loaderRebindRejected=false;try{records.Surfaces.PrepareLoader(loader);}catch(ArgumentException){loaderRebindRejected=true;}
        Check(loaderRebindRejected,"archive lease protects loader ownership from rebind");records.Surfaces.ReleaseResolvedImage(ownedLease);
        var repeatedLeaseRejected=false;try{records.Surfaces.ReleaseResolvedImage(ownedLease);}catch(InvalidOperationException){repeatedLeaseRejected=true;}Check(repeatedLeaseRejected,"resolved archive lease releases exactly once");
        var freshVm=new Sys4Vm();freshVm.EnableNativeInputBankShadow();freshVm.StartRootScript(Script(0x1f6),"FRESH_SURFACE_VM.BIN");
        var freshManager=new Sys4NativeGraphicsWaitState(freshVm.TransitionState);var freshRecords=new Sys4NativeRecordRegistry(freshManager);var freshView=new Sys4NativeConfiguredViewState(freshManager);
        var freshPrepared=new Sys4PreparedConfiguredViewHost(freshView,freshManager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));var freshHost=new RangeHost(freshPrepared,freshManager,freshView,freshRecords);
        var freshRange=new Sys4NativeRangeRenderPass(freshVm.RenderState,freshRecords,new Sys4NativeDeviceSceneState(0,0,0),freshManager,freshHost);var freshQueue=new Sys4NativeSurfaceTransitionQueue(freshManager);
        var freshWait=new Sys4PreparedGraphicsWaitHost(freshVm,freshManager,freshRange,()=>0);var (_,freshJournal)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new InvalidOperationException("Unexpected fresh source sleep"));
        freshVm.AttachRecordedNativePresentation(freshJournal.Bind(()=>0),(ISys4NativeFlaggedInputHost)freshJournal.BindInput(()=>0,new Input()),freshJournal.BindBgm(()=>0,new Bgm()),()=>true,freshWait,freshQueue,_=>{},freshRange);
        var freshRng=freshVm.RandomState;freshRecords.Surfaces.InitializeFreshNativeOwnership();
        Sys4VmTrace FreshExecute(int op,params Sys4Argument[] args){freshVm.StartRootScript(Script(op,args),"FRESH_SURFACE_VM.BIN");return freshVm.StepFrame(1);}
        for(var slot=999;slot>=0;slot--)
        {
            Check(!freshRecords.Surfaces.TryReadResourceIdentity(slot,out _)&&!freshRecords.Surfaces.TryReadColorKey71C(slot,out _)&&!freshRecords.Surfaces.TryReadCreatedFlag728(slot,out _),"native startup does not fabricate reload/key/created metadata");
            freshRecords.Surfaces.ReadMetrics(slot,out var initialWidth,out var initialHeight);Check(initialWidth==0&&initialHeight==0,"native fresh missing source metrics zero");
            var release=FreshExecute(0x1fa,L(slot));Check(release.StopReason!=Sys4VmStopReason.InvalidOperand&&release.StopReason!=Sys4VmStopReason.UnsupportedOpcode&&freshVm.EntryControlState.Progress==3,"actual VM native fresh source/movie absence release");
            var queryIdentity=FreshExecute(0x216,new Sys4Argument(3,201),L(slot));Check(queryIdentity.StopReason!=Sys4VmStopReason.InvalidOperand&&queryIdentity.StopReason!=Sys4VmStopReason.UnsupportedOpcode&&freshVm.TryGetGlobalInteger(201,out var absentIdentity)&&absentIdentity==-1,"actual VM release writes native resource identity across all1000 slots");
            Check(!freshRecords.Surfaces.TryReadColorKey71C(slot,out _)&&!freshRecords.Surfaces.TryReadCreatedFlag728(slot,out _),"release preserves untouched unknown key/created flag");
        }
        var repeatedStartupRejected=false;try{freshRecords.Surfaces.InitializeFreshNativeOwnership();}catch(InvalidOperationException){repeatedStartupRejected=true;}Check(repeatedStartupRejected,"fresh native table initialization cannot run twice");
        var capturedStartup=new Sys4NativeRecordRegistry(freshManager);capturedStartup.Surfaces.CaptureForSetup(999,1,1,new Sys4NativeSourceRectangle(0,0,1,1));var capturedStartupRejected=false;try{capturedStartup.Surfaces.InitializeFreshNativeOwnership();}catch(InvalidOperationException){capturedStartupRejected=true;}Check(capturedStartupRejected,"fresh bootstrap cannot overwrite captured source");
        var activeStartup=new Sys4NativeRecordRegistry(freshManager);freshManager.BeginManager(true);var activeStartupRejected=false;try{activeStartup.Surfaces.InitializeFreshNativeOwnership();}catch(InvalidOperationException){activeStartupRejected=true;}freshManager.EndManager();Check(activeStartupRejected,"fresh bootstrap rejects active manager");
        Check(freshVm.RandomState==freshRng&&freshVm.RandomModuloCount==0&&freshVm.RenderState.Layers.Count==0&&freshRecords.Count==0&&freshHost.Begins==0,"fresh source initialization/releases retain RNG/record/legacy/no-draw invariants");
        Check(vm.RenderState.Layers.Count==0&&vm.RandomState==rng&&vm.RandomModuloCount==0&&host.Begins==1,"canonical setters do not mutate legacy layers/RNG or invent draw pass");
        var fillGeometry=records.Surfaces.CaptureForSetup(66,31,29,new Sys4NativeSourceRectangle(3,4,19,16));
        records.Surfaces.CaptureReleaseFactsForSetup(66,88,0,null,()=>{});var fillWriter=new CapturedWriter(records.Surfaces);var fillCalls=0;var fillResult=0;
        Sys4NativeSourceRectangle fillSeen=default;uint fillRgb=0;var fillAlpha=0;
        fillWriter.FillCallback=(slot,geometry,rectangle,rgb,alpha)=>{fillCalls++;fillSeen=rectangle;fillRgb=rgb;fillAlpha=alpha;Check(slot==66&&ReferenceEquals(geometry,fillGeometry)&&records.Surfaces.TryReadCreatedFlag728(66,out var flag)&&flag==1,"native728 published before virtual fill");return fillResult;};
        records.Surfaces.PrepareWriter(fillWriter);var fillDirty=manager.DirtyB574;var fillRectangles=vm.FieldRenderState.RectangleCount;
        foreach(var alpha in new[]{int.MinValue,-1,0,1,127,255,256,int.MaxValue})foreach(var rgb in new[]{int.MinValue,-1,0,0x112233,int.MaxValue})
        {
            Good(0x20b,L(66),L(-10),L(-7),L(30),L(30),L(alpha),L(rgb));
            Check(fillSeen.Left==3&&fillSeen.Top==4&&fillSeen.Right==19&&fillSeen.Bottom==16&&fillAlpha==Math.Min(alpha,255)&&fillRgb==(0xff000000u|(unchecked((uint)rgb)&0xffffffu)),"actual VM clipped native fill/upper-only alpha clamp/RGB packing");
        }
        var fillBeforeEmpty=fillCalls;Good(0x20b,L(66),L(20),L(20),L(-2),L(-2),L(255),L(1));
        Good(0x20b,L(66),L(int.MaxValue),L(0),L(1),L(9),L(255),L(1));
        Check(fillCalls==fillBeforeEmpty,"empty/signed-wrapped native fill bypasses virtual writer");
        fillResult=unchecked((int)0x8876086c);var failedFill=Execute(0x20b,L(66),L(3),L(4),L(1),L(1),L(-1),L(7));
        Check(failedFill.StopReason==Sys4VmStopReason.InvalidOperand&&records.Surfaces.TryReadCreatedFlag728(66,out var failedFillFlag)&&failedFillFlag==1,"failed native virtual fill keeps preceding728 write");fillResult=0;
        var fillMissing=Execute(0x20b,L(998),L(0),L(0),L(1),L(1),L(255),L(0));
        Check(fillMissing.StopReason==Sys4VmStopReason.InvalidOperand&&records.Surfaces.TryReadCreatedFlag728(998,out var missingFillFlag)&&missingFillFlag==1,"missing native source retains metadata-before-error ordering");
        var fillInvalidRead=Execute(0x20b,new Sys4Argument(99,0),new Sys4Argument(98,0),L(0),L(1),L(1),L(255),L(0));
        Check(fillInvalidRead.StopReason==Sys4VmStopReason.InvalidOperand&&fillInvalidRead.StopLabel.Contains("0x62")&&vm.EntryControlState.Progress==15,"native fill X read precedes invalid slot");
        var fillForeignRejected=false;try{records.Surfaces.PrepareWriter(new CapturedWriter(new Sys4NativeRecordRegistry(manager).Surfaces));}catch(ArgumentException){fillForeignRejected=true;}Check(fillForeignRejected,"native fill writer must share source table");
        Check(records.Surfaces.TryReadResourceIdentity(66,out var fillIdentity)&&fillIdentity==88&&records.Surfaces.IsCurrent(66,fillGeometry)&&manager.DirtyB574==fillDirty&&vm.FieldRenderState.RectangleCount==fillRectangles&&vm.RandomState==rng,"native source writer preserves identity/geometry/dirty/legacy/RNG");
        var copyDirtyBefore=manager.DirtyB574;
        NativeSurfaceCopyTests.Run(vm,records.Surfaces,output,(op,args)=>Execute(op,args));
        Check(manager.DirtyB574==copyDirtyBefore&&vm.RandomState==rng,"native source copy retains record manager dirty/RNG ownership");
        foreach(var unrecoveredWriter in new[]{0x204,0x205})
            Check(Execute(unrecoveredWriter).StopReason==Sys4VmStopReason.UnsupportedOpcode,"canonical source writer cannot fall through to legacy metadata approximation");
        Check(freshRecords.Surfaces.TryReadLockedSourceB610(out var initialB610)&&initialB610==-1,"native fresh484F43 initializes texture writerB610 minus1");
        var lockGeometry=freshRecords.Surfaces.CaptureForSetup(55,16,12,new Sys4NativeSourceRectangle(0,0,16,12));var lockWriter=new CapturedWriter(freshRecords.Surfaces);var lockResult=-1;var unlockResult=-1;
        lockWriter.LockCallback=(slot,geometry)=>{Check(slot==55&&ReferenceEquals(geometry,lockGeometry)&&freshRecords.Surfaces.IsTextureLockOperation(slot,geometry)&&freshRecords.Surfaces.TryReadLockedSourceB610(out var beforeLock)&&beforeLock==-1,"nativeB610 write follows successful backend lock");Check(!freshRecords.Surfaces.BeginTextureWriteForCommand(55,out _),"native lock callback cannot reenter");var lockReplacementRejected=false;try{freshRecords.Surfaces.CaptureForSetup(55,1,1,new Sys4NativeSourceRectangle(0,0,1,1));}catch(InvalidOperationException){lockReplacementRejected=true;}Check(lockReplacementRejected,"native lock callback cannot replace source epoch");return (lockResult,64);};
        lockWriter.UnlockCallback=(slot,geometry)=>{Check(freshRecords.Surfaces.IsTextureLockOperation(slot,geometry)&&freshRecords.Surfaces.IsTextureWriteActive(slot,geometry)&&freshRecords.Surfaces.TryReadLockedSourceB610(out var beforeUnlock)&&beforeUnlock==55,"native unlock observesB610 before success-tail clear");Check(!freshRecords.Surfaces.EndTextureWriteForCommand(slot),"native unlock callback cannot reenter");return unlockResult;};
        freshRecords.Surfaces.PrepareWriter(lockWriter);Check(!freshRecords.Surfaces.BeginTextureWriteForCommand(55,out _)&&freshRecords.Surfaces.TryReadLockedSourceB610(out var failedB610)&&failedB610==-1,"failed native lock preservesB610");
        lockResult=0;Check(freshRecords.Surfaces.BeginTextureWriteForCommand(55,out var nativePitch)&&nativePitch==64&&freshRecords.Surfaces.TryReadLockedSourceB610(out var lockedB610)&&lockedB610==55&&freshRecords.Surfaces.IsTextureWriteActive(55,lockGeometry),"successful native lock publishes current slot/geometry/pitch");
        Check(!freshRecords.Surfaces.BeginTextureWriteForCommand(55,out _)&&!freshRecords.Surfaces.EndTextureWriteForCommand(56),"single owned texture domain rejects nested/wrong-slot unlock");
        var heldSourceRejected=false;try{freshRecords.Surfaces.ReleaseForCommand(55);}catch(InvalidOperationException){heldSourceRejected=true;}Check(heldSourceRejected,"held native texture cannot lose source ownership");
        Check(!freshRecords.Surfaces.EndTextureWriteForCommand(55)&&freshRecords.Surfaces.TryReadLockedSourceB610(out var failedUnlockB610)&&failedUnlockB610==55&&freshRecords.Surfaces.IsTextureWriteActive(55,lockGeometry),"failed native unlock retainsB610/current source owner");
        unlockResult=0;Check(freshRecords.Surfaces.EndTextureWriteForCommand(55)&&freshRecords.Surfaces.TryReadLockedSourceB610(out var endedB610)&&endedB610==-1&&!freshRecords.Surfaces.IsTextureWriteActive(55,lockGeometry),"successful native unlock clearsB610 after backend return");
        var directBefore=vm.TextState.DirectDrawCount;var numericBefore=vm.TextState.NumericDrawCount;var textRecordWords=new uint[185];record.CopyWordsTo(textRecordWords);
        var textProducer=new CapturedTextProducer(vm,records.Surfaces);var formatCalls=0;var directCalls=0;var numericCalls=0;var textScratch=new byte[32];
        var foreignTextRejected=false;try{vm.PrepareNativeTextCommands(new CapturedTextProducer(new Sys4Vm(),records.Surfaces));}catch(InvalidOperationException){foreignTextRejected=true;}Check(foreignTextRejected,"native text producer owns both VM and source table");
        vm.PrepareNativeTextCommands(textProducer);vm.SetGlobalString(509,"12+3");
        textProducer.Direct=(slot,x,y,text)=>{directCalls++;Check(slot==77&&x==19&&y==23&&text=="12+3"&&vm.EntryControlState.Progress==9,"204 actualVM passes Y/X/string/slot after native progress9");var rebindRejected=false;try{vm.PrepareNativeTextCommands(textProducer);}catch(InvalidOperationException){rebindRejected=true;}Check(rebindRejected,"native text cannot rebind its producer during callback");return true;};
        Good(0x204,L(77),L(19),L(23),new Sys4Argument(5,509));Check(directCalls==1,"204 executes exactly one native draw and no formatter");
        void InvalidText(int op,params Sys4Argument[] args){var result=Execute(op,args);Check(result.StopReason==Sys4VmStopReason.InvalidOperand&&result.StopLabel.Contains("0x62"),"native text exact earliest invalid operand");}
        InvalidText(0x204,new Sys4Argument(99,0),new Sys4Argument(99,0),new Sys4Argument(98,0),new Sys4Argument(99,0));
        InvalidText(0x204,new Sys4Argument(99,0),new Sys4Argument(98,0),L(23),new Sys4Argument(99,0));
        InvalidText(0x204,new Sys4Argument(99,0),L(19),L(23),new Sys4Argument(98,0));
        InvalidText(0x204,new Sys4Argument(98,0),L(19),L(23),new Sys4Argument(5,509));Check(directCalls==1&&vm.EntryControlState.Progress==9,"204 invalid operands produce no draw");
        textProducer.Formatter=(int value,int width,uint flags,ref int x,byte[] bytes,out int length)=>{formatCalls++;Check(value==7&&width==3&&flags==0x10000&&x==20&&vm.EntryControlState.Progress==13,"205 reads X/flags/width/value before formatter");length=Sys4NativeNumericText.Format(value,width,flags,22,ref x,bytes,textScratch);vm.SetGlobalInteger(611,88);vm.SetGlobalInteger(612,29);return true;};
        textProducer.Numeric=(slot,x,y,bytes,length)=>{numericCalls++;Check(slot==88&&x==42&&y==29&&length==1&&bytes[0]=='7'&&bytes[1]==0,"205 late Y/slot observe formatter mutation, exact adjusted origin/numeric bytes");return true;};
        Good(0x205,new Sys4Argument(3,611),L(20),new Sys4Argument(3,612),L(7),L(3),L(0x10000));Check(formatCalls==1&&numericCalls==1,"205 exactly one formatter precedes exactly one draw");
        InvalidText(0x205,new Sys4Argument(99,0),new Sys4Argument(98,0),new Sys4Argument(99,0),new Sys4Argument(99,0),new Sys4Argument(99,0),new Sys4Argument(99,0));
        InvalidText(0x205,new Sys4Argument(99,0),L(20),new Sys4Argument(99,0),new Sys4Argument(99,0),new Sys4Argument(99,0),new Sys4Argument(98,0));
        InvalidText(0x205,new Sys4Argument(99,0),L(20),new Sys4Argument(99,0),new Sys4Argument(99,0),new Sys4Argument(98,0),L(0x10000));
        InvalidText(0x205,new Sys4Argument(99,0),L(20),new Sys4Argument(99,0),new Sys4Argument(98,0),L(3),L(0x10000));Check(formatCalls==1&&numericCalls==1,"205 early failures precede formatter");
        InvalidText(0x205,new Sys4Argument(99,0),L(20),new Sys4Argument(98,0),L(7),L(3),L(0x10000));
        InvalidText(0x205,new Sys4Argument(98,0),L(20),L(29),L(7),L(3),L(0x10000));Check(formatCalls==3&&numericCalls==1,"205 late operand errors retain preceding formatter side effects without draw");
        textProducer.Formatter=(int value,int width,uint flags,ref int x,byte[] bytes,out int length)=>{formatCalls++;length=0;return false;};
        var unknownExtent=Execute(0x205,new Sys4Argument(99,0),L(20),new Sys4Argument(99,0),L(7),L(3),L(0x10000));Check(unknownExtent.StopReason==Sys4VmStopReason.InvalidOperand&&unknownExtent.StopLabel.Contains("extent/formatter")&&numericCalls==1,"unprepared extent gates before late operands and legacy fallback");
        textProducer.Formatter=(int value,int width,uint flags,ref int x,byte[] bytes,out int length)=>{length=32;return true;};
        var malformedTextPacket=Execute(0x205,L(88),L(20),L(29),L(7),L(3),L(0x10000));Check(malformedTextPacket.StopReason==Sys4VmStopReason.InvalidOperand&&malformedTextPacket.StopLabel.Contains("incomplete")&&numericCalls==1,"incomplete prepared numeric output gates before draw");
        textProducer.Direct=(slot,x,y,text)=>false;var unpreparedFont=Execute(0x204,L(77),L(19),L(23),new Sys4Argument(5,509));Check(unpreparedFont.StopReason==Sys4VmStopReason.InvalidOperand&&unpreparedFont.StopLabel.Contains("font/source/text"),"unprepared font/source remains explicit correctness gate");
        Check(record.RetainedWordsEqual(textRecordWords)&&vm.TextState.DirectDrawCount==directBefore&&vm.TextState.NumericDrawCount==numericBefore&&vm.RandomState==rng,"native text dispatch preserves raw185/legacy text metadata/RNG");
        File.WriteAllText(Path.Combine(output,"native-raw-record-vm-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Actual VM canonical raw setters/lifecycle under recorded synthetic graph; no full raw prefix/live resources/save/gameplay/video proof\"}");
    }
}

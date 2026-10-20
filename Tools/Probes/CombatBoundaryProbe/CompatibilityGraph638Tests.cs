using Kamidori.Scripting;

// Metadata-only owner composition. Every physical operation is forbidden, so
// this cannot be mistaken for a reconstructed/renderable FIELD graph.
internal static class CompatibilityGraph638Tests
{
    private sealed class Input : ISys4NativeFlaggedInputHost
    {
        public uint ReadHeldActionMask()=>throw new Exception("Attachment polled input");
        public uint ReadFlaggedActionMask()=>throw new Exception("Attachment polled input");
        public uint ReadConsumingActionMask()=>throw new Exception("Attachment consumed input");
        public void ConsumeEdges()=>throw new Exception("Attachment consumed edges");
    }
    private sealed class Bgm : ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>throw new Exception("Attachment polled audio");
        public void SetBaseAndPhysicalVolume(int v)=>throw new Exception("Attachment changed audio");
        public void StoreBaseVolume(int v)=>throw new Exception("Attachment changed audio");
        public void ApplyPhysicalVolume(int v)=>throw new Exception("Attachment changed audio");
        public void Start(int id,int loop)=>throw new Exception("Attachment started audio");
        public bool IsPlaying()=>throw new Exception("Attachment polled audio");
        public void Stop()=>throw new Exception("Attachment stopped audio");
    }
    private sealed class RangeHost : ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner
    {
        public Sys4NativeConfiguredViewState ConfiguredViewState{get;}
        public Sys4NativeRecordRegistry NativeRecordRegistry{get;}
        internal RangeHost(Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry records){ConfiguredViewState=state;NativeRecordRegistry=records;}
        public int SelectedTargetB548=>throw new Exception("Metadata graph cannot render");
        public int OuterCompositeB61C=>throw new Exception("Metadata graph cannot render");
        public int DeviceMode48C=>throw new Exception("Metadata graph cannot render");
        public int OverlayB634=>throw new Exception("Metadata graph cannot render");
        public int PhysicalBeginScene()=>throw new Exception("Metadata graph cannot render");
        public int PhysicalEndScene()=>throw new Exception("Metadata graph cannot render");
        public void SelectTarget(int id)=>throw new Exception("Metadata graph cannot render");
        public void SaveAndResetOuterMatrix()=>throw new Exception("Metadata graph cannot render");
        public void RestoreOuterMatrix()=>throw new Exception("Metadata graph cannot render");
        public void UpdateConfiguredView()=>throw new Exception("Metadata graph cannot render");
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager)=>throw new Exception("Metadata graph cannot render");
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)=>throw new Exception("Metadata graph cannot render");
        public void DrawOverlay()=>throw new Exception("Metadata graph cannot render");
        public void PublishTarget38()=>throw new Exception("Metadata graph cannot render");
        public void PresentBackbuffer()=>throw new Exception("Metadata graph cannot render");
        public void ClearQueuedWork()=>throw new Exception("Metadata graph cannot render");
    }
    internal static void AttachMetadataOnly(Sys4Vm vm,ISys4RecordedHostClock clock)
    {
        var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);
        var records=new Sys4NativeRecordRegistry(manager);var state=new Sys4NativeConfiguredViewState(manager);
        var range=new Sys4NativeRangeRenderPass(vm.RenderState,records,new Sys4NativeDeviceSceneState(0,0,0),manager,new RangeHost(state,records));
        var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>throw new Exception("Metadata graph cannot wait"));
        var queue=new Sys4NativeSurfaceTransitionQueue(manager);
        vm.AttachCompatibilityNativePresentation(clock,new Input(),new Bgm(),()=>throw new Exception("Attachment polled voice"),wait,queue,_=>throw new Exception("Metadata graph cannot prepare targets"),range);
    }
}

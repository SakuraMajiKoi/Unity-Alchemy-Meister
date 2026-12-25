#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// Prepared type0-only physical host. No backbuffer/window/reset or live VM
// activation. Caller supplies recovered record update/draw and captured view.
internal sealed class Sys4PreparedType0QueueHost : ISys4NativeType0QueueHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner,ISys4NativeType3QueueHost,ISys4NativeType2QueueHost,Sys4NativeQueueType2.IStrips
{
    private readonly Sys4PreparedTargetRaster raster;
    private readonly Sys4NativeQueueInitialization initialization;
    private readonly Sys4NativeOuterMatrixState matrix;
    private readonly Action<int,bool> updateRecord;
    private readonly Dictionary<int,ulong> targets=new Dictionary<int,ulong>();
    private readonly Dictionary<int,Sys4PreparedTargetRaster.TargetToken> targetTokens=new Dictionary<int,Sys4PreparedTargetRaster.TargetToken>();
    private readonly Dictionary<int,ulong> resources=new Dictionary<int,ulong>();
    private readonly Dictionary<int,Sys4PreparedTargetRaster.EffectToken> resourceTokens=new Dictionary<int,Sys4PreparedTargetRaster.EffectToken>();
    private readonly Dictionary<int,Sys4PreparedQueueFallback> fallback=new Dictionary<int,Sys4PreparedQueueFallback>();
    private readonly Dictionary<int,Sys4PreparedQueueFade> fade=new Dictionary<int,Sys4PreparedQueueFade>();
    //Created (0047D980) destinations:one cold composite owner per prepared fresh occurrence key,resolved by the slot's current physical target.
    private readonly Dictionary<ulong,(int Slot,Sys4PreparedQueueFallback Fallback,Sys4PreparedQueueFade? Fade)> created=new Dictionary<ulong,(int,Sys4PreparedQueueFallback,Sys4PreparedQueueFade?)>();
    private readonly int alphaResource;
    private int selectedTarget;
    private readonly Sys4PreparedNativeRenderTargets? nativeTargets;
    public int SelectedTarget=>nativeTargets==null?selectedTarget:nativeTargets.SelectedSourceId??throw new InvalidOperationException("Canonical queue target was rebound outside its owner.");
    public Sys4NativeRecordRegistry? NativeRecordRegistry {get;}
    public int ShaderLevelB614 {get;}
    public bool HasAlphaShaderB55C=>initialization.AlphaResource!=0;
    public bool CanRenderType3=>ShaderLevelB614>=2&&initialization.BlurReady&&resources.ContainsKey(203)&&nativeTargets!=null;
    internal Action<Sys4NativeQueueType3.Command,Sys4NativeQueueType3.Sample>? DiagnosticType3;
    internal bool TryReadDestination250(int slot,out ulong key){key=0;return nativeTargets!=null&&nativeTargets.TryReadCurrentPhysicalKey(slot,out key);}
    public void CompositeType3(Sys4NativeQueueType3.Command command,Sys4NativeQueueType3.Sample sample)
    {
        if(!CanRenderType3)throw new NotSupportedException("Prepared type3 blur requires native shader2 and effect 203; the native fallback 481200 is not modelled.");
        if(!nativeTargets!.TryReadCurrentPhysicalKey(command.Target10,out var destination))
            throw new InvalidOperationException("Type3 destination lost its canonical physical epoch.");
        var token=raster.PreparedTarget(destination);
        raster.RequireTarget(targets[36],targetTokens[36]);raster.RequireEffect(resources[203],resourceTokens[203]);
        // 489314: mode 1 is ZoomBlur, every other mode SlideBlur (48939B: Angle, Width, Height of the destination, Length).
        if(command.Mode34!=1)raster.SlideBlur(destination,targets[36],resources[203],(float)sample.Angle,(float)token.Width,(float)token.Height,(float)sample.Length);
        else raster.ZoomBlur(destination,targets[36],resources[203],(float)((double)sample.CenterX/token.Width),(float)((double)sample.CenterY/token.Height),(float)sample.Length);
        DiagnosticType3?.Invoke(command,sample);
    }
    // Type2 (0x24F): 47DAC0 draws each part with blend 2 and the center at the record position, so a part lands
    // at its own place minus that position, unscaled. The scratch bounds clip it first.
    private readonly Sys4PreparedTargetRaster.Draw[] strip=new Sys4PreparedTargetRaster.Draw[1];
    private ulong stripTarget;private int stripLeft,stripTop,stripBlend;
    internal Action<int,int,int,int,int>? DiagnosticType2; // source, left, top, right, bottom after the clip
    internal Action<Sys4NativeSurfaceTransitionQueue.Command,Sys4NativeQueueType2.Place,ulong>? DiagnosticType2Done;internal ulong ScratchKey24F(int slot)=>targets[slot];
    public void CompositeType2(Sys4NativeSurfaceTransitionQueue.Command command,Sys4NativeQueueType2.Place place,uint clock)
    {
        if(nativeTargets==null||!nativeTargets.TryReadCurrentPhysicalKey(command.Surface10,out stripTarget)||!NativeRecordRegistry!.Surfaces.TryReadTextSource(command.Surface10,out var destination)||destination==null)
            throw new InvalidOperationException("Type2 destination lost its canonical physical epoch.");
        raster.RequireOuterScene();raster.RequireTarget(targets[36],targetTokens[36]);raster.RequireTarget(targets[37],targetTokens[37]);
        stripLeft=place.Left;stripTop=place.Top;stripBlend=destination.NativeKind418==1?2:0; // 47DE90: ONE/ZERO only for a selected kind1 target
        Sys4NativeQueueType2.Draw(command.Type2!.Mode34,command.Type2.Thickness38,command.Start4,command.Delay8,command.DurationC,clock,place,this);
        DiagnosticType2Done?.Invoke(command,place,stripTarget);
    }
    void Sys4NativeQueueType2.IStrips.Draw(int source,int left,int top,int right,int bottom)
    {
        var token=targetTokens[source];
        var part=Sys4NativeSpriteClip.Clip(new Sys4NativeSourceRectangle(left,top,right,bottom),new Sys4NativeSourceRectangle(0,0,token.Width,token.Height),left,top,0,false,0,0);
        if(!part.Drawable)return;
        left=part.Rectangle.Left;top=part.Rectangle.Top;right=part.Rectangle.Right;bottom=part.Rectangle.Bottom;
        strip[0]=new Sys4PreparedTargetRaster.Draw{Source=targets[source],X=left,Y=top,Width=right-left,Height=bottom-top,Left=part.X-stripLeft,Top=part.Y-stripTop,M11=1,M22=1,Argb=uint.MaxValue,Blend=stripBlend};
        raster.RenderTarget(stripTarget,targets[source],strip);DiagnosticType2?.Invoke(source,left,top,right,bottom);
    }
    private readonly int fixedViewFirst,fixedViewCount;
    public Sys4NativeConfiguredViewState? ConfiguredViewState {get;}
    public int ViewFirst428=>ConfiguredViewState?.First428??fixedViewFirst;
    public int ViewCount42C=>ConfiguredViewState?.Count42C??fixedViewCount;
    internal Sys4PreparedType0QueueHost(Sys4PreparedTargetRaster raster,Sys4NativeSurfaceTransitionQueue queue,
        Sys4NativeQueueInitialization initialization,Sys4NativeOuterMatrixState matrix,
        IReadOnlyDictionary<int,ulong> targetBindings,IReadOnlyDictionary<int,ulong> resourceBindings,
        int selected,int level,int viewFirst,int viewCount,Action<int,bool> updateRecord,
        Sys4NativeConfiguredViewState? configuredView=null,Sys4NativeGraphicsWaitState? owner=null,
        Sys4NativeRecordRegistry? rawRegistry=null,Sys4PreparedNativeRenderTargets? nativeTargets=null)
    {
        if((rawRegistry==null)!=(nativeTargets==null)||rawRegistry!=null&&(owner==null||!rawRegistry.IsOwnedBy(owner)||!nativeTargets!.IsOwnedBySourceAndRaster(rawRegistry.Surfaces,raster)))
            throw new ArgumentException("Canonical queue targets require same raw registry/manager.");
        this.nativeTargets=nativeTargets;NativeRecordRegistry=rawRegistry;
        if((configuredView==null)!=(owner==null)||configuredView!=null&&
            (!configuredView.IsOwnedBy(owner!)||!queue.IsOwnedBy(owner!)))
            throw new ArgumentException("Live prepared queue view requires matching view/queue/manager owners.");
        this.raster=raster;this.initialization=initialization;this.matrix=matrix;this.updateRecord=updateRecord;
        ShaderLevelB614=level;fixedViewFirst=viewFirst;fixedViewCount=viewCount;ConfiguredViewState=configuredView;
        foreach(var binding in targetBindings){targets.Add(binding.Key,binding.Value);var token=raster.PreparedTarget(binding.Value);nativeTargets?.RequireCurrentPhysicalTarget(binding.Key,binding.Value,token);targetTokens.Add(binding.Key,token);}
        foreach(var binding in resourceBindings){resources.Add(binding.Key,binding.Value);resourceTokens.Add(binding.Key,raster.PreparedEffect(binding.Value));}
        var alpha=initialization.AlphaResource!=0?initialization.AlphaResource:(level<2?200:201);alphaResource=alpha;
        foreach(var binding in targetBindings)
        {
            // Callbacks depend on destination lifetime, not command key. A
            // later223 replacement may select another already prepared target.
            if(binding.Key==36||binding.Key==37)continue;
            fallback.Add(binding.Key,new Sys4PreparedQueueFallback(raster,binding.Key,binding.Value,targets[36],targets[37]));
            if(level>=1)fade.Add(binding.Key,new Sys4PreparedQueueFade(raster,binding.Key,binding.Value,targets[36],targets[37],resources[alpha]));
        }
        queue.PrepareKeyTraversal();SelectTarget(selected);
    }
    // Effects physically compile before active gameplay; logical native handles
    // become visible only when queue initialization visits them in native order.
    internal bool CommitPreparedResource(int resource)
    {
        if(!resources.TryGetValue(resource,out var key))return false;
        raster.RequireEffect(key,resourceTokens[resource]);
        var expected=resource==200?1:resource==201?2:resource==203?3:0;
        if(expected==0||resourceTokens[resource].Level!=expected)throw new InvalidOperationException("Prepared resource kind mismatch.");
        return true;
    }
    public void SelectTarget(int id)
    {
        // Canonical 0x20D selects through the shared source table (as NativeReachedSourceHistory):
        // created kind1/2 slots bound after construction are selectable; unbound slots still reject.
        if(nativeTargets!=null)
        {if(targets.TryGetValue(id,out var prepared)){raster.RequireTarget(prepared,targetTokens[id]);nativeTargets.RequireCurrentPhysicalTarget(id,prepared,targetTokens[id]);}nativeTargets.SelectCurrent(id);return;}
        var key=targets[id];raster.RequireTarget(key,targetTokens[id]);raster.SelectTarget(key);selectedTarget=id;
    }
    public void ClearSelectedTarget()
    {
        //Canonical owners clear the current selected slot,including created kind1/2 slots bound after construction (as SelectTarget).
        if(nativeTargets!=null){var id=SelectedTarget;if(targets.TryGetValue(id,out var prepared))raster.RequireTarget(prepared,targetTokens[id]);nativeTargets.ClearSelected();return;}
        raster.RequireTarget(targets[SelectedTarget],targetTokens[SelectedTarget]);raster.Clear(targets[SelectedTarget]);
    }
    internal void ClearSelectedTargetAndDepth()
    {if(nativeTargets==null)throw new InvalidOperationException("Native20E requires canonical color/depth target owner.");nativeTargets.ClearSelected();}
    public int PhysicalBeginScene()=>raster.BeginScene();
    public int PhysicalEndScene()=>raster.EndScene();
    public void UpdateRecordAndDraw(int id,bool configuredView)=>updateRecord(id,configuredView);
    public void SaveAndResetOuterMatrix()=>matrix.SaveAndReset();
    public void RestoreOuterMatrix()=>matrix.Restore();
    internal void ValidatePreparedTransitionTarget(int id)
    {
        if(!fallback.ContainsKey(id))throw new InvalidOperationException("Transition target was not prepared.");
        raster.RequireTarget(targets[id],targetTokens[id]);
    }
    //Setup-only:a canonical created kind1/2 destination slot backed by the prepared occurrence key (004862B0/0x1F8 re-creation).
    internal void PrepareCreatedDestination(int slot,ulong key)
    {
        if(nativeTargets==null||slot==36||slot==37||targets.ContainsKey(slot)||created.ContainsKey(key))
            throw new InvalidOperationException("Created queue destination requires canonical owners and a fresh unbound key.");
        created.Add(key,(slot,new Sys4PreparedQueueFallback(raster,slot,key,targets[36],targets[37]),
            ShaderLevelB614>=1?new Sys4PreparedQueueFade(raster,slot,key,targets[36],targets[37],resources[alphaResource]):null));
    }
    private (int Slot,Sys4PreparedQueueFallback Fallback,Sys4PreparedQueueFade? Fade) Created(int slot)
    {
        if(nativeTargets==null||!nativeTargets.TryReadCurrentPhysicalKey(slot,out var key)||!created.TryGetValue(key,out var owner)||owner.Slot!=slot)
            throw new NotSupportedException("Queued destination slot"+slot+" has no prepared composite for its current physical target.");
        return owner;
    }
    public void CompositeFallback(Sys4NativeSurfaceTransitionQueue.Command command,uint clock,bool pending)
    {
        if(fallback.TryGetValue(command.Surface10,out var prepared)){prepared.Composite(command,clock,pending);return;}
        Created(command.Surface10).Fallback.Composite(command,clock,pending);
    }
    public void CompositeShader(Sys4NativeSurfaceTransitionQueue.Command command,uint clock,bool pending)
    {
        if(fade.TryGetValue(command.Surface10,out var prepared)){prepared.Composite(command,clock,pending);return;}
        (Created(command.Surface10).Fade??throw new NotSupportedException("Queued created destination has no prepared shader fade at this level.")).Composite(command,clock,pending);
    }
}
}

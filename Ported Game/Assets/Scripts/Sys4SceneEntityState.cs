#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{

public readonly struct Sys4RawVector3
{
    public int X { get; }
    public int Y { get; }
    public int Z { get; }

    public Sys4RawVector3(int x, int y, int z)
    {
        X = x;
        Y = y;
        Z = z;
    }
}

public readonly struct Sys4SceneEntityVectors
{
    public Sys4RawVector3 Primary { get; }
    public Sys4RawVector3 Secondary { get; }
    public int ActiveScalar { get; }
    public bool ScalarActive { get; }
    public int NativeField2D0 { get; }

    public Sys4SceneEntityVectors(Sys4RawVector3 primary, Sys4RawVector3 secondary,
        int activeScalar = 0, bool scalarActive = false, int nativeField2D0 = 0)
    {
        Primary = primary;
        Secondary = secondary;
        ActiveScalar = activeScalar;
        ScalarActive = scalarActive;
        NativeField2D0 = nativeField2D0;
    }
}

public readonly struct Sys4EntityTransform21E
{
    public int NativeField3C { get; }
    public int NativeField50 { get; }
    public Sys4RawVector3 MatrixParametersAtAC { get; }

    public Sys4EntityTransform21E(int nativeField3C, int nativeField50, Sys4RawVector3 matrixParametersAtAC)
    {
        NativeField3C = nativeField3C;
        NativeField50 = nativeField50;
        MatrixParametersAtAC = matrixParametersAtAC;
    }
}

public readonly struct Sys4EntityTransform21F
{
    public int NativeField40 { get; }
    public int NativeField54 { get; }
    public Sys4RawVector3 AxisAt1F8 { get; }
    public int DegreesAt208 { get; }
    public int Radians { get; }

    public Sys4EntityTransform21F(int nativeField40, int nativeField54, Sys4RawVector3 axisAt1F8,
        int degreesAt208, int radians)
    {
        NativeField40 = nativeField40;
        NativeField54 = nativeField54;
        AxisAt1F8 = axisAt1F8;
        DegreesAt208 = degreesAt208;
        Radians = radians;
    }
}

public readonly struct Sys4EntityTransform220
{
    public int NativeField44 { get; }
    public int NativeField58 { get; }
    public Sys4RawVector3 MatrixParametersAt1AC { get; }

    public Sys4EntityTransform220(int nativeField44, int nativeField58, Sys4RawVector3 matrixParametersAt1AC)
    {
        NativeField44 = nativeField44;
        NativeField58 = nativeField58;
        MatrixParametersAt1AC = matrixParametersAt1AC;
    }
}

public sealed class Sys4EntityTransformState
{
    public bool NativeFlag2 { get; internal set; }
    public bool NativeStartPending { get; internal set; }
    private int _nativeField34;
    internal Sys4LayerRecord? NativeRecord {get;set;}
    public int NativeField34
    {
        get=>NativeRecord?.NativeField34??_nativeField34;
        internal set {if(NativeRecord!=null)NativeRecord.NativeField34=value;else _nativeField34=value;}
    }
    internal uint? AnimationClock { get; set; }
    public int AnimationElapsedMilliseconds { get; internal set; }
    public int NativeField68 { get; internal set; }
    public Sys4EntityTransform21E Transform21E { get; internal set; }
    public Sys4EntityTransform21F Transform21F { get; internal set; }
    public Sys4EntityTransform220 Transform220 { get; internal set; }
}

public readonly struct Sys4EntityAffine2D
{
    public float M11 { get; }
    public float M12 { get; }
    public float M21 { get; }
    public float M22 { get; }

    public Sys4EntityAffine2D(float m11, float m12, float m21, float m22)
    {
        M11 = m11;
        M12 = m12;
        M21 = m21;
        M22 = m22;
    }
}

public sealed class Sys4EntityPresentation1FFState
{
    public int NativeField68 { get; internal set; }
    public Sys4RawVector3 NativeVectorAt16C { get; internal set; }
}

public sealed class Sys4EntityPresentation1FDState
{
    public int NativeField68 { get; internal set; }
    public Sys4RawVector3 NativeVectorAt6C { get; internal set; }
}

public sealed class Sys4EntityPresentation1FEState
{
    public int NativeField68 { get; internal set; }
    public Sys4RawVector3 AxisAt1EC { get; internal set; }
    public int DegreesAt204 { get; internal set; }
    public int RadiansAtEC { get; internal set; }
}

public sealed class Sys4EntityComposition223State
{
    public int NativeField0 { get; internal set; }
    public int NativeField4 { get; internal set; }
    public int NativeField8 { get; internal set; }
    public int NativeFieldC { get; internal set; }
    public int SourceEntityIdAt10 { get; internal set; }
    public int NativeField14 { get; internal set; }
    public int NativeField18 { get; internal set; }
    public int NativeField1C { get; internal set; }
    public int NativeField20 { get; internal set; }
}

// Engine-neutral entity-vector lookup. Native entity records retain raw IEEE-754 bits;
// typed SYS4 float cells remain separate from integer cells in Sys4Vm.
public sealed class Sys4SceneEntityState
{
    private Func<int,bool>? _nativeObjectActive;
    private Func<int,Sys4LayerRecord?>? _nativeObject;
    internal void BindNativeGraphicsObjects(Func<int,Sys4LayerRecord?> lookup)
    {
        _nativeObject=lookup??throw new ArgumentNullException(nameof(lookup));
        _nativeObjectActive=id=>_nativeObject(id) is {} record&&(record.NativeFlags&1)!=0;
    }
    internal bool HasTransformChannels(int entityId)=>_transforms.TryGetValue(entityId,out var state)&&state.NativeFlag2;
    private readonly Dictionary<int, Sys4SceneEntityVectors> _entities = new();
    private readonly Dictionary<int, int> _scalarTable = new();
    private readonly Dictionary<int, Sys4EntityTransformState> _transforms = new();
    private readonly Dictionary<int, Sys4EntityPresentation1FDState> _presentation1FD = new();
    private readonly Dictionary<int, Sys4EntityPresentation1FEState> _presentation1FE = new();
    private readonly Dictionary<int, Sys4EntityPresentation1FFState> _presentation1FF = new();
    private readonly Dictionary<int, Sys4EntityComposition223State> _composition223 = new();
    private readonly HashSet<int> _secondaryVectorWrites = new();
    private readonly List<int> _retirementKeys = new();
    public void PrepareRetirementStorage()
    {
        var largest=Math.Max(_entities.Count,Math.Max(_transforms.Count,Math.Max(_presentation1FD.Count,
            Math.Max(_presentation1FE.Count,Math.Max(_presentation1FF.Count,
                Math.Max(_composition223.Count,_secondaryVectorWrites.Count))))));
        if(_retirementKeys.Capacity<largest)_retirementKeys.Capacity=largest;
    }

    public int PrimaryReadCount { get; private set; }
    public int SecondaryReadCount { get; private set; }
    public int MissingReadCount { get; private set; }
    public int ScalarReadCount { get; private set; }
    public int ScalarMissingReadCount { get; private set; }
    public int ScalarTableReadCount { get; private set; }
    public int SwapOrMoveCount { get; private set; }
    public int PrimaryWriteCount { get; private set; }
    public int SecondaryWriteCount { get; private set; }
    public int CreatedOnWriteCount { get; private set; }
    public int DirtyMarkCount { get; private set; }
    public int Transform21ECallCount { get; private set; }
    public int Transform21FCallCount { get; private set; }
    public int Transform220CallCount { get; private set; }
    public int TransformAppliedCount { get; private set; }
    public int TransformInactiveSkipCount { get; private set; }
    public int TransformCreatedCount { get; private set; }
    public int TransformSecondaryDirtyMarkCount { get; private set; }
    public int WorldVectorQueryCount { get; private set; }
    public int WorldVectorSuccessCount { get; private set; }
    public int WorldVectorMissingCount { get; private set; }
    public int Presentation1FDCallCount { get; private set; }
    public int Presentation1FDCreatedCount { get; private set; }
    public int Presentation1FDWriteCount { get; private set; }
    public int LastPresentation1FDEntityId { get; private set; }
    public int Presentation1FECallCount { get; private set; }
    public int Presentation1FECreatedCount { get; private set; }
    public int Presentation1FEWriteCount { get; private set; }
    public int LastPresentation1FEEntityId { get; private set; }
    public int Presentation1FFCallCount { get; private set; }
    public int Presentation1FFCreatedCount { get; private set; }
    public int Presentation1FFWriteCount { get; private set; }
    public int LastPresentation1FFEntityId { get; private set; }
    public int Composition223CallCount { get; private set; }
    public int Composition223CreatedCount { get; private set; }
    public int Composition223SourceEnsureCount { get; private set; }
    public int LastComposition223TargetId { get; private set; }

    public void InvalidateLayerScaleRange(int firstEntityId, int count)
    {
        //00484370 erases the whole retained graphics map entry. All fields of
        //that entry retire together; a reused ID receives constructor defaults.
        //The separate indexed scalar bank is not part of that map entry.
        //843C0 compares the wrapped signed end before visiting any key.
        if(count>1&&unchecked(firstEntityId+count)<=firstEntityId)return;
        var nativeCount = count > 1 ? count : 1;
        RetireRange(_entities,firstEntityId,nativeCount);
        RetireRange(_transforms,firstEntityId,nativeCount);
        RetireRange(_presentation1FD,firstEntityId,nativeCount);
        RetireRange(_presentation1FE,firstEntityId,nativeCount);
        RetireRange(_presentation1FF,firstEntityId,nativeCount);
        RetireRange(_composition223,firstEntityId,nativeCount);
        if(_secondaryVectorWrites.Count==0)return;
        if(nativeCount<=_secondaryVectorWrites.Count)
        {
            for(var offset=0;offset<nativeCount;offset++)_secondaryVectorWrites.Remove(unchecked(firstEntityId+offset));
            return;
        }
        _retirementKeys.Clear();
        foreach(var id in _secondaryVectorWrites)
            if(unchecked((uint)id-(uint)firstEntityId)<(uint)nativeCount)_retirementKeys.Add(id);
        foreach(var id in _retirementKeys)_secondaryVectorWrites.Remove(id);
    }

    private void RetireRange<T>(Dictionary<int,T> records,int first,int count)
    {
        if(records.Count==0)return;
        if(count<=records.Count)
        {for(var offset=0;offset<count;offset++)records.Remove(unchecked(first+offset));return;}
        // No callbacks or observable removal order. Match the wrapped native
        // ID set by inspecting only existing records when the range is sparse.
        // Retained private scratch avoids a fresh array/list per retirement.
        _retirementKeys.Clear();
        foreach(var pair in records)
            if(unchecked((uint)pair.Key-(uint)first)<(uint)count)_retirementKeys.Add(pair.Key);
        foreach(var id in _retirementKeys)records.Remove(id);
    }

    public void Set(int entityId, Sys4RawVector3 primary, Sys4RawVector3 secondary) =>
        _entities[entityId] = _entities.TryGetValue(entityId, out var existing)
            ? new Sys4SceneEntityVectors(primary, secondary, existing.ActiveScalar, existing.ScalarActive,
                existing.NativeField2D0)
            : new Sys4SceneEntityVectors(primary, secondary);

    public void SetScalar(int entityId, int value, bool active = true)
    {
        var existing = _entities.TryGetValue(entityId, out var entity) ? entity : default;
        _entities[entityId] = new Sys4SceneEntityVectors(
            existing.Primary, existing.Secondary, value, active, existing.NativeField2D0);
    }

    public void SetScalarTable(int index, int value) => _scalarTable[index] = value;

    public void WriteVector(int entityId, Sys4RawVector3 vector, bool secondary)
    {
        var existed = _entities.TryGetValue(entityId, out var existing);
        _entities[entityId] = secondary
            ? new Sys4SceneEntityVectors(existing.Primary, vector, existing.ActiveScalar, existing.ScalarActive,
                existing.NativeField2D0)
            : new Sys4SceneEntityVectors(vector, existing.Secondary, existing.ActiveScalar, existing.ScalarActive,
                existing.NativeField2D0);
        if (secondary)
        {
            SecondaryWriteCount++;
            _secondaryVectorWrites.Add(entityId);
        }
        else
            PrimaryWriteCount++;
        if (!existed)
            CreatedOnWriteCount++;
        DirtyMarkCount++;
    }

    public int AuxiliaryWriteCount { get; private set; }
    public int AuxiliaryCreatedCount { get; private set; }

    public void WriteNativeField2D0(int entityId, int value)
    {
        var existed = _entities.TryGetValue(entityId, out var existing);
        _entities[entityId] = new Sys4SceneEntityVectors(existing.Primary, existing.Secondary,
            existing.ActiveScalar, existing.ScalarActive, value);
        AuxiliaryWriteCount++;
        if (!existed)
            AuxiliaryCreatedCount++;
    }

    public bool TryGetNativeField2D0(int entityId, out int value)
    {
        if (_entities.TryGetValue(entityId, out var entity))
        {
            value = entity.NativeField2D0;
            return true;
        }
        value = 0;
        return false;
    }

    public bool TryGet(int entityId, out Sys4SceneEntityVectors entity) =>
        _entities.TryGetValue(entityId, out entity);

    // Native ADV draw helpers store sprite top-left in entity secondary vector, then rewrite it
    // after the layer record was created. Renderer must consume this live vector instead of the
    // stale draw-command offset. Raw cells remain IEEE-754 single bits.
    public bool TryGetWrittenSecondaryVector(int entityId, out Sys4RawVector3 vector)
    {
        if (_secondaryVectorWrites.Contains(entityId) && _entities.TryGetValue(entityId, out var entity))
        {
            vector = entity.Secondary;
            return true;
        }
        vector = default;
        return false;
    }

    public bool TryReadWorldVector(int entityId, out Sys4RawVector3 vector)
    {
        WorldVectorQueryCount++;
        if (_entities.TryGetValue(entityId, out var entity))
        {
            vector = entity.Primary;
            WorldVectorSuccessCount++;
            return true;
        }
        vector = default;
        WorldVectorMissingCount++;
        return false;
    }

    public bool TryGetTransform(int entityId, out Sys4EntityTransformState state) =>
        _transforms.TryGetValue(entityId, out state!);

    public bool TryGetEffectiveScale(int entityId, out Sys4RawVector3 vector)
    {
        vector = _presentation1FD.TryGetValue(entityId, out var baseState)
            ? baseState.NativeVectorAt6C
            : FloatVector(1f, 1f, 1f);
        if (!_transforms.TryGetValue(entityId, out var transform) || !transform.NativeFlag2 ||
            transform.Transform21E.NativeField50 <= 0)
            return baseState != null;
        vector = Interpolate(vector, transform.Transform21E.MatrixParametersAtAC,
            transform, transform.Transform21E.NativeField3C,
            transform.Transform21E.NativeField50);
        return true;
    }

    public bool TryGetEffectiveTranslation(int entityId, out Sys4RawVector3 vector)
    {
        vector = _presentation1FF.TryGetValue(entityId, out var baseState)
            ? baseState.NativeVectorAt16C
            : FloatVector(0f, 0f, 0f);
        if (!_transforms.TryGetValue(entityId, out var transform) || !transform.NativeFlag2 ||
            transform.Transform220.NativeField58 <= 0)
            return baseState != null;
        vector = Interpolate(vector, transform.Transform220.MatrixParametersAt1AC,
            transform, transform.Transform220.NativeField44,
            transform.Transform220.NativeField58);
        return true;
    }

    public bool TryGetEffectiveAffine2D(int entityId, out Sys4EntityAffine2D affine)
    {
        TryGetEffectiveScale(entityId, out var scale);
        var scaleX = RawFloat(scale.X);
        var scaleY = RawFloat(scale.Y);
        var baseRadians = _presentation1FE.TryGetValue(entityId, out var rotation)
            ? RawFloat(rotation.RadiansAtEC)
            : 0f;
        var baseCos = (float)Math.Cos(baseRadians);
        var baseSin = (float)Math.Sin(baseRadians);
        var m11 = scaleX * baseCos;
        var m12 = scaleX * baseSin;
        var m21 = -scaleY * baseSin;
        var m22 = scaleY * baseCos;
        var animated = false;
        if (_transforms.TryGetValue(entityId, out var transform) && transform.NativeFlag2 &&
            transform.Transform21F.NativeField54 > 0)
        {
            var targetRadians = RawFloat(transform.Transform21F.Radians);
            var targetCos = (float)Math.Cos(targetRadians);
            var targetSin = (float)Math.Sin(targetRadians);
            var progress = TransformProgress(transform, transform.Transform21F.NativeField40,
                transform.Transform21F.NativeField54);
            m11 = Lerp(m11, scaleX * targetCos, progress);
            m12 = Lerp(m12, scaleX * targetSin, progress);
            m21 = Lerp(m21, -scaleY * targetSin, progress);
            m22 = Lerp(m22, scaleY * targetCos, progress);
            animated = true;
        }
        affine = new Sys4EntityAffine2D(m11, m12, m21, m22);
        return animated || rotation != null || scaleX != 1f || scaleY != 1f;
    }

    public bool TryGetPresentation1FD(int entityId, out Sys4EntityPresentation1FDState state) =>
        _presentation1FD.TryGetValue(entityId, out state!);

    public void ApplyPresentation1FD(int entityId, Sys4RawVector3 vector)
    {
        Presentation1FDCallCount++;
        LastPresentation1FDEntityId = entityId;
        if (!_entities.ContainsKey(entityId))
        {
            _entities[entityId] = default;
            Presentation1FDCreatedCount++;
        }
        if (!_presentation1FD.TryGetValue(entityId, out var state))
        {
            state = new Sys4EntityPresentation1FDState();
            _presentation1FD[entityId] = state;
        }
        state.NativeField68 = 1;
        state.NativeVectorAt6C = vector;
        Presentation1FDWriteCount++;
        DirtyMarkCount++;
    }

    public bool TryGetPresentation1FE(int entityId, out Sys4EntityPresentation1FEState state) =>
        _presentation1FE.TryGetValue(entityId, out state!);

    public void ApplyPresentation1FE(int entityId, Sys4RawVector3 axis, int degrees, int radians)
    {
        Presentation1FECallCount++;
        LastPresentation1FEEntityId = entityId;
        if (!_entities.ContainsKey(entityId))
        {
            _entities[entityId] = default;
            Presentation1FECreatedCount++;
        }
        if (!_presentation1FE.TryGetValue(entityId, out var state))
        {
            state = new Sys4EntityPresentation1FEState();
            _presentation1FE[entityId] = state;
        }
        state.NativeField68 = 1;
        state.AxisAt1EC = axis;
        state.DegreesAt204 = degrees;
        state.RadiansAtEC = radians;
        Presentation1FEWriteCount++;
        DirtyMarkCount++;
    }

    public bool TryGetPresentation1FF(int entityId, out Sys4EntityPresentation1FFState state) =>
        _presentation1FF.TryGetValue(entityId, out state!);

    public void ApplyPresentation1FF(int entityId, Sys4RawVector3 vector)
    {
        Presentation1FFCallCount++;
        LastPresentation1FFEntityId = entityId;
        if (!_entities.ContainsKey(entityId))
        {
            _entities[entityId] = default;
            Presentation1FFCreatedCount++;
        }
        if (!_presentation1FF.TryGetValue(entityId, out var state))
        {
            state = new Sys4EntityPresentation1FFState();
            _presentation1FF[entityId] = state;
        }
        state.NativeField68 = 1;
        state.NativeVectorAt16C = vector;
        Presentation1FFWriteCount++;
        DirtyMarkCount++;
    }

    public bool TryGetComposition223(int targetId, out Sys4EntityComposition223State state) =>
        _composition223.TryGetValue(targetId, out state!);

    public void ApplyComposition223(int targetId, int sourceEntityId, int field14, int field1C,
        int field18, int field20, int field8, int fieldC)
    {
        Composition223CallCount++;
        LastComposition223TargetId = targetId;
        if (!_entities.ContainsKey(sourceEntityId))
        {
            _entities[sourceEntityId] = default;
            Composition223SourceEnsureCount++;
        }
        if (!_composition223.TryGetValue(targetId, out var state))
        {
            state = new Sys4EntityComposition223State();
            _composition223[targetId] = state;
            Composition223CreatedCount++;
        }
        state.NativeField0 = 0;
        state.NativeField4 = 0;
        state.NativeField8 = field8;
        state.NativeFieldC = fieldC;
        state.SourceEntityIdAt10 = sourceEntityId;
        state.NativeField14 = field14;
        state.NativeField1C = field1C;
        state.NativeField18 = field18;
        state.NativeField20 = field20;
        DirtyMarkCount++;
    }

    public bool ApplyTransform21E(int entityId, int firstLink, int secondLink, Sys4RawVector3 parameters)
    {
        Transform21ECallCount++;
        if (!TryPrepareTransform(entityId, out var state))
            return false;
        state.Transform21E = new Sys4EntityTransform21E(firstLink, secondLink, parameters);
        FinishTransform(state);
        return true;
    }

    public bool ApplyTransform21F(int entityId, int firstLink, int secondLink, Sys4RawVector3 axis,
        int degrees, int radians)
    {
        Transform21FCallCount++;
        if (!TryPrepareTransform(entityId, out var state))
            return false;
        state.Transform21F = new Sys4EntityTransform21F(firstLink, secondLink, axis, degrees, radians);
        FinishTransform(state);
        return true;
    }

    public bool ApplyTransform220(int entityId, int firstLink, int secondLink, Sys4RawVector3 parameters)
    {
        Transform220CallCount++;
        if (!TryPrepareTransform(entityId, out var state))
            return false;
        state.Transform220 = new Sys4EntityTransform220(firstLink, secondLink, parameters);
        FinishTransform(state);
        return true;
    }

    private bool TryPrepareTransform(int entityId, out Sys4EntityTransformState state)
    {
        if (!_entities.TryGetValue(entityId, out var entity))
        {
            entity = default;
            _entities[entityId] = entity;
            TransformCreatedCount++;
            DirtyMarkCount++;
        }
        //00485A40 gates on graphics object flags&1, the same retained object
        //activated by004855E0. The scalar field is not that activation bit.
        if (!(_nativeObjectActive?.Invoke(entityId) ?? entity.ScalarActive))
        {
            TransformInactiveSkipCount++;
            state = null!;
            return false;
        }
        if (!_transforms.TryGetValue(entityId, out state!))
        {
            state = new Sys4EntityTransformState();
            _transforms[entityId] = state;
        }
        state.NativeRecord=_nativeObject?.Invoke(entityId);
        return true;
    }

    private void FinishTransform(Sys4EntityTransformState state)
    {
        // All finite channels belong to one native graphics record. Starting
        // any channel resets its shared +34 clock, including color/atlas.
        if(state.NativeRecord!=null)state.NativeRecord.NativeFlags|=2;
        state.NativeFlag2 = true;
        state.NativeStartPending = true;
        state.NativeField34 = 0;
        state.AnimationClock = null;
        state.AnimationElapsedMilliseconds = 0;
        state.NativeField68 = 1;
        TransformAppliedCount++;
        DirtyMarkCount++;
        TransformSecondaryDirtyMarkCount++;
    }

    // Native FUN_00479170 uses one record start timestamp (+0x34), then independently
    // interpolates scale/rotation/translation matrices through delay/duration pairs
    // (+0x3C/+0x50, +0x40/+0x54, +0x44/+0x58). Completed targets become new bases.
    public bool AdvanceAnimations(int elapsedMilliseconds = 16)
    {
        if (elapsedMilliseconds <= 0)
            return false;
        var changed = false;
        foreach (var pair in _transforms)
        {
            var state = pair.Value;
            if (!state.NativeFlag2)
                continue;
            state.AnimationClock = null;
            if (state.NativeStartPending)
            {
                // Native +0x34 stores the current manager clock on first update; elapsed is zero.
                state.NativeStartPending = false;
                changed = true;
                continue;
            }
            state.AnimationElapsedMilliseconds = checked(state.AnimationElapsedMilliseconds + elapsedMilliseconds);
            var active = false;
            active |= AdvanceScale(pair.Key, state);
            active |= AdvanceRotation(pair.Key, state);
            active |= AdvanceTranslation(pair.Key, state);
            state.NativeFlag2 = active;
            if (!active)
            {
                CompleteTransformClock(state);
        state.AnimationClock = null;
                state.AnimationElapsedMilliseconds = 0;
                state.NativeStartPending = false;
            }
            changed = true;
        }
        if (changed)
            DirtyMarkCount++;
        return changed;
    }

    public bool UpdateAnimations(uint now)=>UpdateAnimations(now,null);

    internal bool UpdateNativeFiniteAnimations(uint now,Sys4NativeGraphicsWaitState owner)
        =>UpdateAnimations(now,owner);

    private bool UpdateAnimations(uint now,Sys4NativeGraphicsWaitState? owner)
    {
        var changed=false;
        foreach(var pair in _transforms)changed|=UpdateAnimationRecord(pair.Key,pair.Value,now,owner);
        if(changed)DirtyMarkCount++;
        return changed;
    }
    internal bool UpdateNativeFiniteAnimation(int id,uint now,Sys4NativeGraphicsWaitState owner)
    {
        if(!owner.ManagerPassActive||owner.ClockB56C!=now)
            throw new InvalidOperationException("Native transform requires active manager and captured clock.");
        var changed=_transforms.TryGetValue(id,out var state)&&UpdateAnimationRecord(id,state,now,owner);
        if(changed)DirtyMarkCount++;
        return changed;
    }
    private bool UpdateAnimationRecord(int id,Sys4EntityTransformState state,uint now,Sys4NativeGraphicsWaitState? owner)
    {
        var changed=false;
        if(!state.NativeFlag2)return false;
        if(owner!=null&&(state.NativeRecord==null||(state.NativeRecord.NativeFlags&0x10003)!=3))return false;
        var force=false;
        if(owner!=null){TryGetNativeField2D0(id,out var detached);force=owner.ForceAppliesToRecord(detached);}
        var previousStart=state.NativeField34;var previousElapsed=state.AnimationElapsedMilliseconds;
        if(state.NativeField34==0)state.NativeField34=unchecked((int)now);
        state.NativeStartPending=state.NativeField34==0;
        state.AnimationClock=now;
        state.AnimationElapsedMilliseconds=unchecked((int)(now-(uint)state.NativeField34));
        var active=AdvanceScale(id,state,now,force)|AdvanceRotation(id,state,now,force)|AdvanceTranslation(id,state,now,force);
        state.NativeFlag2=active;
        if(!active){CompleteTransformClock(state);state.AnimationElapsedMilliseconds=0;state.NativeStartPending=false;}
        changed|=previousStart!=state.NativeField34||previousElapsed!=state.AnimationElapsedMilliseconds||!active;
        return changed;
    }

    private static void CompleteTransformClock(Sys4EntityTransformState state)
    {
        if(state.NativeRecord is {} record&&(record.NativeColorAnimationActive||record.NativeAtlasAnimationActive))return;
        state.NativeField34=0;
        if(state.NativeRecord!=null)state.NativeRecord.NativeFlags&=~2u;
    }

    private bool AdvanceScale(int entityId, Sys4EntityTransformState state,uint? now=null,bool force=false)
    {
        var channel = state.Transform21E;
        if (channel.NativeField50 <= 0)
            return false;
        if (!force&&ChannelPending(state,channel.NativeField3C,channel.NativeField50,now))
            return true;
        if (!_presentation1FD.TryGetValue(entityId, out var baseState))
            _presentation1FD[entityId] = baseState = new Sys4EntityPresentation1FDState();
        baseState.NativeField68 = 1;
        baseState.NativeVectorAt6C = channel.MatrixParametersAtAC;
        state.Transform21E = default;
        return false;
    }

    private bool AdvanceRotation(int entityId, Sys4EntityTransformState state,uint? now=null,bool force=false)
    {
        var channel = state.Transform21F;
        if (channel.NativeField54 <= 0)
            return false;
        if (!force&&ChannelPending(state,channel.NativeField40,channel.NativeField54,now))
            return true;
        if (!_presentation1FE.TryGetValue(entityId, out var baseState))
            _presentation1FE[entityId] = baseState = new Sys4EntityPresentation1FEState();
        baseState.NativeField68 = 1;
        baseState.AxisAt1EC = channel.AxisAt1F8;
        baseState.DegreesAt204 = channel.DegreesAt208;
        baseState.RadiansAtEC = channel.Radians;
        state.Transform21F = default;
        return false;
    }

    private bool AdvanceTranslation(int entityId, Sys4EntityTransformState state,uint? now=null,bool force=false)
    {
        var channel = state.Transform220;
        if (channel.NativeField58 <= 0)
            return false;
        if (!force&&ChannelPending(state,channel.NativeField44,channel.NativeField58,now))
            return true;
        if (!_presentation1FF.TryGetValue(entityId, out var baseState))
            _presentation1FF[entityId] = baseState = new Sys4EntityPresentation1FFState();
        baseState.NativeField68 = 1;
        baseState.NativeVectorAt16C = channel.MatrixParametersAt1AC;
        state.Transform220 = default;
        return false;
    }

    private static bool ChannelPending(Sys4EntityTransformState state,int delay,int duration,uint? now)=>
        now is uint clock?clock<unchecked((uint)state.NativeField34+(uint)delay+(uint)duration):
        state.AnimationElapsedMilliseconds<checked(delay+duration);

    private static Sys4RawVector3 Interpolate(Sys4RawVector3 start, Sys4RawVector3 target,
        Sys4EntityTransformState state, int delay, int duration)
    {
        var progress = TransformProgress(state, delay, duration);
        return FloatVector(
            Lerp(RawFloat(start.X), RawFloat(target.X), progress),
            Lerp(RawFloat(start.Y), RawFloat(target.Y), progress),
            Lerp(RawFloat(start.Z), RawFloat(target.Z), progress));
    }

    private static float TransformProgress(Sys4EntityTransformState state, int delay, int duration)
    {
        if (state.AnimationClock is uint now)
        {
            var delayed = unchecked((uint)state.NativeField34 + (uint)delay);
            if (now <= delayed) return 0f;
            if (now >= unchecked(delayed + (uint)duration)) return 1f;
            return unchecked(now - delayed) / (float)duration;
        }
        return Progress(state.AnimationElapsedMilliseconds, delay, duration);
    }

    private static float Progress(int elapsed, int delay, int duration)
    {
        if (elapsed <= delay)
            return 0f;
        if (elapsed >= checked(delay + duration))
            return 1f;
        return (float)(elapsed - delay) / duration;
    }

    private static float Lerp(float start, float target, float progress) =>
        start + (target - start) * progress;

    private static float RawFloat(int value) => BitConverter.Int32BitsToSingle(value);

    private static Sys4RawVector3 FloatVector(float x, float y, float z) => new(
        BitConverter.SingleToInt32Bits(x), BitConverter.SingleToInt32Bits(y),
        BitConverter.SingleToInt32Bits(z));

    public Sys4RawVector3 Read(int entityId, bool secondary)
    {
        if (secondary)
            SecondaryReadCount++;
        else
            PrimaryReadCount++;
        if (_entities.TryGetValue(entityId, out var vectors))
            return secondary ? vectors.Secondary : vectors.Primary;
        MissingReadCount++;
        return default;
    }

    public int ReadScalar(int entityId)
    {
        ScalarReadCount++;
        if (_entities.TryGetValue(entityId, out var entity) && entity.ScalarActive)
            return entity.ActiveScalar;
        ScalarMissingReadCount++;
        return -1;
    }

    public int ReadScalarTable(int index)
    {
        ScalarTableReadCount++;
        return _scalarTable.TryGetValue(index, out var value) ? value : 0;
    }

    public void SwapOrMove(int firstId, int secondId)
    {
        var hasFirst = _entities.TryGetValue(firstId, out var first);
        var hasSecond = _entities.TryGetValue(secondId, out var second);
        if (hasFirst && hasSecond)
        {
            _entities[firstId] = second;
            _entities[secondId] = first;
        }
        else if (hasFirst)
        {
            _entities.Remove(firstId);
            _entities[secondId] = first;
        }
        else if (hasSecond)
        {
            _entities.Remove(secondId);
            _entities[firstId] = second;
        }
        var firstSecondaryWritten = _secondaryVectorWrites.Contains(firstId);
        var secondSecondaryWritten = _secondaryVectorWrites.Contains(secondId);
        _secondaryVectorWrites.Remove(firstId);
        _secondaryVectorWrites.Remove(secondId);
        if (firstSecondaryWritten)
            _secondaryVectorWrites.Add(secondId);
        if (secondSecondaryWritten)
            _secondaryVectorWrites.Add(firstId);
        var hasFirstTransform = _transforms.TryGetValue(firstId, out var firstTransform);
        var hasSecondTransform = _transforms.TryGetValue(secondId, out var secondTransform);
        if (hasFirstTransform && hasSecondTransform)
        {
            _transforms[firstId] = secondTransform!;
            _transforms[secondId] = firstTransform!;
        }
        else if (hasFirstTransform)
        {
            _transforms.Remove(firstId);
            _transforms[secondId] = firstTransform!;
        }
        else if (hasSecondTransform)
        {
            _transforms.Remove(secondId);
            _transforms[firstId] = secondTransform!;
        }
        var hasFirstPresentation1FD = _presentation1FD.TryGetValue(firstId, out var firstPresentation1FD);
        var hasSecondPresentation1FD = _presentation1FD.TryGetValue(secondId, out var secondPresentation1FD);
        if (hasFirstPresentation1FD && hasSecondPresentation1FD)
        {
            _presentation1FD[firstId] = secondPresentation1FD!;
            _presentation1FD[secondId] = firstPresentation1FD!;
        }
        else if (hasFirstPresentation1FD)
        {
            _presentation1FD.Remove(firstId);
            _presentation1FD[secondId] = firstPresentation1FD!;
        }
        else if (hasSecondPresentation1FD)
        {
            _presentation1FD.Remove(secondId);
            _presentation1FD[firstId] = secondPresentation1FD!;
        }
        var hasFirstPresentation1FE = _presentation1FE.TryGetValue(firstId, out var firstPresentation1FE);
        var hasSecondPresentation1FE = _presentation1FE.TryGetValue(secondId, out var secondPresentation1FE);
        if (hasFirstPresentation1FE && hasSecondPresentation1FE)
        {
            _presentation1FE[firstId] = secondPresentation1FE!;
            _presentation1FE[secondId] = firstPresentation1FE!;
        }
        else if (hasFirstPresentation1FE)
        {
            _presentation1FE.Remove(firstId);
            _presentation1FE[secondId] = firstPresentation1FE!;
        }
        else if (hasSecondPresentation1FE)
        {
            _presentation1FE.Remove(secondId);
            _presentation1FE[firstId] = secondPresentation1FE!;
        }
        var hasFirstPresentation = _presentation1FF.TryGetValue(firstId, out var firstPresentation);
        var hasSecondPresentation = _presentation1FF.TryGetValue(secondId, out var secondPresentation);
        if (hasFirstPresentation && hasSecondPresentation)
        {
            _presentation1FF[firstId] = secondPresentation!;
            _presentation1FF[secondId] = firstPresentation!;
        }
        else if (hasFirstPresentation)
        {
            _presentation1FF.Remove(firstId);
            _presentation1FF[secondId] = firstPresentation!;
        }
        else if (hasSecondPresentation)
        {
            _presentation1FF.Remove(secondId);
            _presentation1FF[firstId] = secondPresentation!;
        }
        SwapOrMoveCount++;
        DirtyMarkCount++;
    }
}

}

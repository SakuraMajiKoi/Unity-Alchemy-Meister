using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeGraphicsFiniteManagerTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native finite manager: "+name);}
        static int F(float value)=>BitConverter.SingleToInt32Bits(value);
        foreach(var flags in new uint[]{1,3,5,7,0x10001,0x10003,0x10005,0x10007,0,2,4,6})
        foreach(var detached in new[]{0,1,2,3})
        foreach(var force in new[]{false,true})
        {
            var vm=new Sys4Vm();var render=vm.RenderState;var entities=vm.SceneEntityState;
            render.Draw(52010,42,10,20,30,40,0,0);
            entities.ApplyPresentation1FF(52010,new Sys4RawVector3(F(-1024),0,0));
            entities.ApplyTransform220(52010,400,500,default);
            entities.ApplyTransform21E(52010,100,800,new Sys4RawVector3(F(2),F(2),F(2)));
            entities.ApplyTransform21F(52010,200,700,new Sys4RawVector3(0,0,F(1)),F(90),F(MathF.PI/2));
            render.ApplyLayerProperty202(52010,100,800,0,0x123456);
            render.ApplyLayerProperty239(52010,0,1000,28,7,1);
            entities.WriteNativeField2D0(52010,detached);
            render.TryGetLayer(52010,out var record);record.NativeFlags=flags;
            var owner=new Sys4NativeGraphicsWaitState();owner.ObserveClock(1000);
            if(force)owner.RequestForceCompletion();
            Check(owner.BeginManager(true),"successful device begin services record pass");
            render.UpdateNativeFiniteRecords(1000,entities,owner);
            var single=new Sys4Vm();var sr=single.RenderState;var se=single.SceneEntityState;
            sr.Draw(52010,42,10,20,30,40,0,0);
            se.ApplyPresentation1FF(52010,new Sys4RawVector3(F(-1024),0,0));
            se.ApplyTransform220(52010,400,500,default);
            se.ApplyTransform21E(52010,100,800,new Sys4RawVector3(F(2),F(2),F(2)));
            se.ApplyTransform21F(52010,200,700,new Sys4RawVector3(0,0,F(1)),F(90),F(MathF.PI/2));
            sr.ApplyLayerProperty202(52010,100,800,0,0x123456);
            sr.ApplyLayerProperty239(52010,0,1000,28,7,1);se.WriteNativeField2D0(52010,detached);
            sr.TryGetLayer(52010,out var singleRecord);singleRecord.NativeFlags=flags;
            // Unreached entrance must retain its sentinel and transform channel.
            sr.Draw(52011,42,0,0,1,1,0,0);se.ApplyTransform220(52011,0,10,default);
            sr.TryGetLayer(52011,out var untouched);
            var so=new Sys4NativeGraphicsWaitState();so.ObserveClock(1000);if(force)so.RequestForceCompletion();so.BeginManager(true);
            sr.UpdateNativeFiniteRecord(52010,1000,se,so);
            Check(singleRecord.NativeField34==record.NativeField34&&singleRecord.NativeFlags==(record.NativeFlags|(flags&0x10000))&&
                singleRecord.NativeField60Argb==record.NativeField60Argb&&singleRecord.NativeField64Argb==record.NativeField64Argb&&
                singleRecord.NativeField4C==record.NativeField4C&&singleRecord.NativeField5C==record.NativeField5C&&
                singleRecord.X==record.X&&singleRecord.Y==record.Y&&singleRecord.Width==record.Width&&
                se.HasTransformChannels(52010)==entities.HasTransformChannels(52010)&&
                so.PendingB57C==owner.PendingB57C&&so.DirtyB574==owner.DirtyB574,"reached per-record state matches proved full finite phase without suppression clear");
            Check(untouched.NativeField34==0&&se.HasTransformChannels(52011),"per-record helper does not advance unrelated entrance");
            so.EndManager();
            var active=(flags&0x10001)==1;
            var finite=active&&(flags&2)!=0;
            var forced=finite&&force&&(detached&1)==0;
            // Records without finite flag do not enter00479170's channel body.
            Check(record.NativeField34==(finite&&!forced?1000:0),"active/non-suppressed finite records own first timestamp");
            Check(owner.PendingB57C==(finite&&!forced&&(detached&1)==0?1:0),"detached and ambient state cannot invent finite wait");
            Check(owner.DirtyB574==(finite?1:0),"finite completion still marks native dirty");
            Check((record.NativeFlags&0x10000)==0,"successful map pass clears suppression on every record");
            Check(record.NativeColorAnimationActive==!forced&&record.NativeAtlasAnimationActive==!forced,
                "force completes coupled color/atlas only for reached non-detached finite record");
            if(forced)
            {
                Check(!entities.HasTransformChannels(52010)&&record.NativeField4C==0&&record.NativeField5C==0&&
                    record.NativeField60Argb==0x00123456&&record.NativeField64Argb==0xffffffff,
                    "force commits all targets and resets native color/channel words");
                entities.TryGetEffectiveTranslation(52010,out var translated);
                Check(translated.X==0&&record.X==190&&record.Y==140&&(record.NativeFlags&2)==0,
                    "forced entrance settles authored target and atlas final frame");
            }
            owner.EndManager();Check(owner.ForceB578==0,"successful pass consumes force once");
        }
        var joined=new Sys4Vm();joined.RenderState.Draw(52100,42,0,0,10,10,0,0);
        joined.SceneEntityState.ApplyPresentation1FF(52100,new Sys4RawVector3(0,F(400),0));
        joined.SceneEntityState.ApplyTransform220(52100,100,800,default);
        joined.RenderState.ApplyLayerProperty202(52100,0,100,128,0xFFFFFF);
        joined.SceneEntityState.WriteNativeField2D0(52100,3);
        joined.RenderState.TryGetLayer(52100,out var layer);
        var state=new Sys4NativeGraphicsWaitState();
        foreach(var clock in new uint[]{1000,1100,1500,1900})
        {
            state.ObserveClock(clock);state.BeginManager(true);
            joined.RenderState.UpdateNativeFiniteRecords(clock,joined.SceneEntityState,state);state.EndManager();
            joined.SceneEntityState.TryGetEffectiveTranslation(52100,out var translation);
            joined.SceneEntityState.TryGetNativeField2D0(52100,out var detached);
            var expected=clock<=1100?400:clock==1500?200:0;
            Check(BitConverter.Int32BitsToSingle(translation.Y)==expected,"status entrance samples authored intermediate translation");
            Check(detached==(clock<1900?3:2),"last coupled finite channel clears detachment bit alone");
            Check(layer.NativeField34==(clock<1900?1000:0),"short color channel cannot reset long entrance timestamp");
        }
        // A static detached object must retain its word: no finite body ran.
        joined.SceneEntityState.WriteNativeField2D0(52100,3);
        state.ObserveClock(2000);state.BeginManager(true);joined.RenderState.UpdateNativeFiniteRecords(2000,joined.SceneEntityState,state);
        joined.SceneEntityState.TryGetNativeField2D0(52100,out var staticDetached);
        Check(staticDetached==3,"static detached object is not normalized by unexecuted finite body");
        state.EndManager();
        state.RequestForceCompletion();
        Check(!state.BeginManager(false)&&state.ForceB578==1,"unavailable device retains force and starts no pass");
        var rejected=false;
        try{joined.RenderState.UpdateNativeFiniteRecords(2000,joined.SceneEntityState,state);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"failed device begin cannot mutate animation records");
        state.BeginManager(true);rejected=false;
        try{joined.RenderState.UpdateNativeFiniteRecords(2001,joined.SceneEntityState,state);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"uncaptured clock cannot age records");
        state.EndManager();
        File.WriteAllText(Path.Combine(output,"native-graphics-finite-manager-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,scope="ordinary retained finite-record phase00479170/00489C40; coupled channels, force, detachment, suppression and authored entrance intermediates",
            remaining="embedded range/queued/ambient managers, production recorded session binding and native rendered parity; no full manager acceptance"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}

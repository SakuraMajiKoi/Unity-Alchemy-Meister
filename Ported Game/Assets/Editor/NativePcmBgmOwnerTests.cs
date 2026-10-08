#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using Kamidori.Scripting;

internal static class NativePcmBgmOwnerTests
{
    private sealed class Tables : ISys4NativePcmMusicTables
    {
        internal int Reads;
        internal uint LastBank, LastIndex;
        internal bool CapturedTail, NullPacked;
        public uint FlatCount => 3;
        public uint PackedBankCount => 2;
        public object? ReadFlatWord(uint index) { Reads++; LastIndex=index; return index==0?null:(object)(100u+index); }
        public uint ReadPackedCount(uint bank) => bank==0?2u:1u;
        public object? ReadPackedAllocationWord(uint bank,uint index)
        {
            Reads++; LastBank=bank; LastIndex=index;
            if(index==ReadPackedCount(bank)&&!CapturedTail)
                throw new NotSupportedException("Uncaptured native allocation word.");
            return NullPacked?null:(object)(200u+bank*10u+index);
        }
    }
    private sealed class Catalog : ISys4NativePcmCatalog
    {
        internal readonly List<string> Events;
        internal int Calls;
        internal object? Word,Control;
        internal bool Fail;
        internal Catalog(List<string> events) { Events=events; }
        public object Resolve(object? control,object? word,ref int mode)
        {
            Events.Add("resolve"); Calls++; Word=word; Control=control; mode=99;
            if(Fail)throw new IOException("Owned resolver failure.");
            return this;
        }
    }
    private sealed class Sound : ISys4NativePcmSound
    {
        internal readonly List<string> Events=new();
        internal int Base=10000,Physical=10000,Raw,LoadResult=1,StartResult=-7,Starts,Loads,Mode,LastChannel;
        public int Query(int channel) { LastChannel=channel; Events.Add("query"); return Raw; }
        public int ReadChannelBaseVolume(int channel) { LastChannel=channel; return Base; }
        public void StoreChannelBaseVolume(int channel,int volume) { LastChannel=channel; Base=volume; Events.Add("store"); }
        public int SetChannelVolume(int channel,int volume) { LastChannel=channel; Base=Physical=volume; Events.Add("set"); return 1; }
        public int ApplyChannelVolume(int channel,int volume) { LastChannel=channel; Physical=volume; Events.Add("apply"); return 1; }
        public int LoadChannel(int channel,object catalog,object source) { LastChannel=channel; Loads++; Events.Add("load"); if(!ReferenceEquals(catalog,source))throw new Exception("Resolver ownership lost."); return LoadResult; }
        public int StartChannel(int channel,int mode) { LastChannel=channel; Starts++; Mode=mode; Events.Add("start"); return StartResult; }
        public int StopChannel(int channel) { LastChannel=channel; Events.Add("stop"); return 1; }
    }
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string message) { checks++; if(!value)throw new InvalidOperationException("Native PCM: "+message); }
        var tables=new Tables(); var pcm=new Sys4NativePcmBgmBackend(tables);
        Check(pcm.Mode40C==0&&pcm.ReadStoredBaseVolume()==1&&!pcm.IsPlaying(),"MusicBase constructor and absent-wrapper getter/query");
        pcm.SetBaseAndPhysicalVolume(7);pcm.StoreBaseVolume(8);pcm.ApplyPhysicalVolume(9);pcm.Stop();
        Check(pcm.StartOwned(-1,8)==1&&pcm.Mode40C==0&&tables.Reads==0,"absent wrapper returns success before table validation/writes");
        var sound=new Sound();var catalog=new Catalog(sound.Events);pcm.Bind(sound,null);
        Check(pcm.StartOwned(3,8)==1&&pcm.Mode40C==0&&sound.Loads==0,"absent catalog also returns before writes");
        pcm.Bind(sound,catalog);pcm.MusicControl408=tables;
        foreach(var id in new[]{0,1,5,0xffffff,unchecked((int)0x80000001u),-1,0x03000001,0x01000000,0x01000003})
        {
            var beforeReads=tables.Reads;var beforeMode=pcm.Mode40C;
            Check(pcm.StartOwned(id,23)==0,"invalid native signed/unsigned selection returns zero");
            Check(tables.Reads==beforeReads&&pcm.Mode40C==beforeMode&&sound.Loads==0,"invalid selection precedes table word/mode/load");
        }
        Check(pcm.StartOwned(2,6)==-7&&tables.LastIndex==0&&catalog.Word==null,"flat first selection2 reads zero-index word with no packed-null guard");
        Check(sound.Mode==6&&pcm.Mode40C==6&&ReferenceEquals(catalog.Control,tables),"resolver temporary99 does not replace retained mode6/control");
        Check(string.Join(",",sound.Events)=="resolve,load,start","resolve/load/start order");
        sound.Events.Clear();Check(pcm.StartOwned(4,-3)==-7&&tables.LastIndex==2&&(uint)catalog.Word! ==102u,"flat last logical selection reads exact word");
        Check(sound.LastChannel==11&&sound.Mode==-3,"raw start status/mode and shared slot11");
        sound.LoadResult=0;sound.Events.Clear();var starts=sound.Starts;
        Check(pcm.StartOwned(3,41)==0&&pcm.Mode40C==41&&sound.Starts==starts,"load failure retains mode, does not dispatch start");
        Check(string.Join(",",sound.Events)=="resolve,load","load failure has no fabricated rollback/start");
        sound.LoadResult=1;catalog.Fail=true;sound.Events.Clear();var loads=sound.Loads;
        try { pcm.StartOwned(3,42);Check(false,"resolver exception must propagate"); }
        catch(IOException) { Check(pcm.Mode40C==42&&sound.Loads==loads,"resolver failure after mode write propagates without load"); }
        catalog.Fail=false;sound.Events.Clear();
        Check(pcm.StartOwned(0x01000001,55)==-7&&tables.LastBank==0&&tables.LastIndex==1&&(uint)catalog.Word! ==201u,"packed guards low-1 but reads raw low index1");
        Check(sound.Mode==55&&pcm.Mode40C==55,"packed resolver temporary also separate");
        tables.NullPacked=true;loads=sound.Loads;
        Check(pcm.StartOwned(0x01000001,88)==0&&pcm.Mode40C==55&&sound.Loads==loads,"packed null word rejects before mode");
        tables.NullPacked=false;
        try { pcm.StartOwned(0x01000002,88);Check(false,"uncaptured one-past native allocation cannot be guessed"); }
        catch(NotSupportedException) { Check(pcm.Mode40C==55&&sound.Loads==loads,"uncaptured tail fails before mode/load"); }
        tables.CapturedTail=true;
        Check(pcm.StartOwned(0x01000002,77)==-7&&tables.LastIndex==2&&(uint)catalog.Word! ==202u,"separately captured allocation tail preserves raw native read");
        Check(pcm.StartOwned(0x02000001,78)==-7&&tables.LastBank==1&&tables.LastIndex==1,"second bank uses one-based bank selector");
        pcm.SetBaseAndPhysicalVolume(4000);Check(sound.Base==4000&&sound.Physical==4000,"normal setter changes base/physical together");
        pcm.StoreBaseVolume(7000);Check(pcm.ReadStoredBaseVolume()==7000&&sound.Physical==4000,"slot24 stored gain distinct from physical");
        pcm.ApplyPhysicalVolume(2000);Check(sound.Base==7000&&sound.Physical==2000,"slot1C physical gain distinct from base");
        foreach(var raw in new[]{0,1,-7,int.MaxValue}) { sound.Raw=raw;Check(pcm.IsPlaying()==(raw!=0)&&sound.LastChannel==11,"same shared raw query normalized"); }
        pcm.Stop();Check(sound.Events[sound.Events.Count-1]=="stop"&&sound.LastChannel==11,"stop uses same channel owner");
        pcm.Bind(null,catalog);pcm.Start(3,91);Check(pcm.LastStartResult==1&&pcm.Mode40C==78,"absent rebind success never claims playback/mode write");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"native-pcm-owner365-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Native PCM shared-slot11/table selection/failure ordering/gain adapter. Captured fake owners only; no physical backend, native table producer, audio timing, persistence or C3 acceptance.\"}");
    }
}

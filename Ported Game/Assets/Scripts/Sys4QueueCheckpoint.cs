#nullable enable
using System;
using System.IO;
namespace Kamidori.Scripting
{
// Numeric command component only. Physical surfaces/targets and manager state
// are separate paired owners, never reconstructed from these logical IDs.
// Caller must capture synchronously at a completed whole-session/host pass.
// Local pass/transaction checks do not replace that barrier or add thread safety.
internal sealed partial class Sys4NativeSurfaceTransitionQueue
{
    private const uint WorkspaceQueueMagic=0x3157514B; // owned KQW1
    private const byte WorkspaceQueueVersion=1;
    internal void WriteWorkspaceState(BinaryWriter writer,Sys4NativeGraphicsWaitState expectedManager,int maximumCommands)
    {
        if(writer==null)throw new ArgumentNullException(nameof(writer));
        if(maximumCommands<0)throw new ArgumentOutOfRangeException(nameof(maximumCommands));
        if(Type3Enabled)throw new NotSupportedException("Workspace queue version1 cannot capture the native type3 profile.");
        if(manager==null||!ReferenceEquals(manager,expectedManager)||manager.ManagerPassActive||enqueueDepth!=0)
            throw new InvalidOperationException("Queue capture requires its same inactive manager and completed target preparation.");
        if(commands.Count>maximumCommands)throw new InvalidOperationException("Queue capture exceeds selected command budget.");
        foreach(var c in commands.Values)if(c.Type3!=null||c.Type2!=null)
            throw new NotSupportedException("Workspace queue version1 cannot capture native type2 or type3 state.");
        writer.Write(WorkspaceQueueMagic);writer.Write(WorkspaceQueueVersion);writer.Write(preparedKeys!=null);writer.Write(commands.Count);
        foreach(var c in commands.Values)
        {
            writer.Write(c.Key);writer.Write(c.Start4);writer.Write(c.Delay8);writer.Write(c.DurationC);writer.Write(c.Surface10);
            writer.Write(c.FirstA14);writer.Write(c.FirstB18);writer.Write(c.CountA1C);writer.Write(c.CountB20);
        }
    }
    // The containing checkpoint chooses its resource limit and verifies the
    // supplied manager, surfaces, clocks and total payload identity/extent.
    internal static Sys4NativeSurfaceTransitionQueue ReadWorkspaceState(BinaryReader reader,Sys4NativeGraphicsWaitState manager,int maximumCommands)
    {
        if(reader==null)throw new ArgumentNullException(nameof(reader));
        if(manager==null)throw new ArgumentNullException(nameof(manager));
        if(manager.ManagerPassActive)throw new InvalidOperationException("Queue restore requires an inactive selected manager.");
        if(maximumCommands<0)throw new ArgumentOutOfRangeException(nameof(maximumCommands));
        if(reader.ReadUInt32()!=WorkspaceQueueMagic||reader.ReadByte()!=WorkspaceQueueVersion)
            throw new InvalidDataException("Unsupported workspace queue component.");
        var flag=reader.ReadByte();if(flag>1)throw new InvalidDataException("Noncanonical workspace queue traversal flag.");
        var count=reader.ReadInt32();if(count<0||count>maximumCommands)throw new InvalidDataException("Workspace queue exceeds selected command budget.");
        // Do not allocate from untrusted count; collect only complete rows.
        var rows=new System.Collections.Generic.List<Command>();var previous=0;
        for(var n=0;n<count;n++)
        {
            var key=reader.ReadInt32();var start=reader.ReadInt32();var delay=reader.ReadInt32();var duration=reader.ReadInt32();var surface=reader.ReadInt32();
            var firstA=reader.ReadInt32();var firstB=reader.ReadInt32();var countA=reader.ReadInt32();var countB=reader.ReadInt32();
            if(n!=0&&key<=previous)throw new InvalidDataException("Workspace queue keys are not strictly ordered.");
            rows.Add(new Command(key,start,delay,duration,surface,firstA,countA,firstB,countB));previous=key;
        }
        var queue=new Sys4NativeSurfaceTransitionQueue(manager);foreach(var row in rows)queue.commands.Add(row.Key,row);
        if(flag!=0)queue.PrepareKeyTraversal();
        return queue;
    }
}
}

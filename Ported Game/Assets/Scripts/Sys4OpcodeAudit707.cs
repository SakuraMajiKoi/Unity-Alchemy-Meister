#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
namespace Kamidori.Scripting
{
// Opt-in canonical-owner ID-only telemetry. Never observes operands, strings,
// images or voices; never disables or substitutes the native integer kernel.
internal sealed class Sys4OpcodeAudit707
{
 private static Sys4OpcodeAudit707? shared;private readonly string root;private int snapshots,owners;
 private readonly Dictionary<uint,long> attempts=new(),successes=new(),refusals=new(),entries=new();private long kernelInstructions,kernelCalls;
 internal Sys4OpcodeAudit707(string root){this.root=root;}
 internal static Sys4OpcodeAudit707? AttachFromCommandLine()
 {
  var args=Environment.GetCommandLineArgs();if(Array.IndexOf(args,"--canonical-opcode-audit707")<0)return null;
  if(shared==null)
  {
   int n=Array.IndexOf(args,"-logFile");if(n<0||n+1>=args.Length)throw new InvalidOperationException("Opcode707 requires explicit isolated log root");
   var root=Path.GetDirectoryName(Path.GetFullPath(args[n+1]))!;var allowed=Path.GetFullPath(Path.Combine(Environment.CurrentDirectory,"Tools","Artifacts","Frontend576"))+Path.DirectorySeparatorChar;
   if(!root.StartsWith(allowed,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Opcode707 root must be isolated workspace artifacts");shared=new Sys4OpcodeAudit707(root);
  }
  shared.owners++;return shared;
 }
 private static void Add(Dictionary<uint,long> d,uint op){d.TryGetValue(op,out var n);d[op]=n+1;}
 internal void Attempt(uint op)=>Add(attempts,op);internal void Success(uint op)=>Add(successes,op);internal void Refused(uint op)=>Add(refusals,op);
 internal void Kernel(uint entry,int count){if(count<=0)return;Add(entries,entry);kernelCalls++;kernelInstructions+=count;}
 internal void Flush()
 {
  string Dict(Dictionary<uint,long> d)=>"{"+string.Join(",",d.OrderBy(p=>p.Key).Select(p=>"\""+p.Key.ToString("X3")+"\":"+p.Value))+"}";
  var s="{\"schema\":1,\"canonicalOwners\":"+owners+",\"managedAttempts\":"+Dict(attempts)+",\"managedSucceeded\":"+Dict(successes)+",\"managedRefused\":"+Dict(refusals)+",\"kernelEntryLowerBounds\":"+Dict(entries)+",\"kernelCalls\":"+kernelCalls+",\"kernelInstructions\":"+kernelInstructions+",\"scope\":\"Canonical VM owners only. Successful dispatch is not native semantic parity. Native kernel retained; internal per-op histogram unavailable, entry IDs are lower bounds only. No operands/scripts/text/media.\"}";
  using var f=new FileStream(Path.Combine(root,"opcode707-"+(++snapshots).ToString("D4")+".json"),FileMode.CreateNew,FileAccess.Write);var bytes=Encoding.UTF8.GetBytes(s);f.Write(bytes,0,bytes.Length);
 }
}
}

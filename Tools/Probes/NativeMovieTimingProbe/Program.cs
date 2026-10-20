using System.Text.Json;
using Kamidori.Runtime;

if(args.Length!=1)throw new ArgumentException("Fresh result directory required");
var output=Path.GetFullPath(args[0]);
if(!Directory.Exists(output)||Directory.EnumerateFileSystemEntries(output).Any())throw new InvalidOperationException("Existing empty output directory required");
var checks=0;var validCases=0;var malformedCases=0;var truncatedCases=0;var legacyCases=0;
void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException(name);}
byte[] Packet(uint flags,double[] values)
{
    using var data=new MemoryStream();using var writer=new BinaryWriter(data);
    writer.Write(flags);foreach(var value in values)writer.Write(value);
    return data.ToArray();
}
void Valid(uint flags,double[] values)
{
    var packet=Packet(flags,values);Check(packet.Length==44,"ABI payload length");
    using var data=new MemoryStream();data.Write(packet);using(var w=new BinaryWriter(data,System.Text.Encoding.UTF8,true))w.Write(0x13579BDF);
    data.Position=0;using var reader=new BinaryReader(data);
    var timing=Sys4MovieControlTiming.Read(reader,true);Check(timing!=null,"new timing presence");
    var expected=new double?[]{(flags&1)!=0?values[0]:null,(flags&1)!=0?values[1]:null,(flags&2)!=0?values[2]:null,(flags&2)!=0?values[3]:null,(flags&2)!=0?values[4]:null};
    var actual=new[]{timing.RunMilliseconds,timing.MuteMilliseconds,timing.PostCurrentMilliseconds,timing.PostStopMilliseconds,timing.PostRateMilliseconds};
    for(int i=0;i<5;i++)Check(actual[i]==expected[i],"duration/knownness field"+i);
    Check(data.Position==44&&reader.ReadInt32()==0x13579BDF,"following audio/record field alignment");validCases++;
}
Valid(0,new double[5]);
foreach(var flags in new uint[]{1,2,3})foreach(var value in new[]{0.0,0.000001,0.125,1234567.25})
    Valid(flags,new[]{(flags&1)!=0?value:0,(flags&1)!=0?value/2:0,(flags&2)!=0?value/4:0,(flags&2)!=0?value/8:0,(flags&2)!=0?value/16:0});
foreach(var invalidFlag in new uint[]{4,8,0x80000000,uint.MaxValue})
{
    using var data=new MemoryStream(Packet(invalidFlag,new double[5]));using var reader=new BinaryReader(data);var rejected=false;
    try{Sys4MovieControlTiming.Read(reader,true);}catch(InvalidDataException){rejected=true;}
    Check(rejected,"unknown flag rejected");malformedCases++;
}
foreach(var field in Enumerable.Range(0,5))foreach(var value in new[]{-1.0,double.NaN,double.PositiveInfinity,double.NegativeInfinity})
{
    var values=new double[5];values[field]=value;using var data=new MemoryStream(Packet(3,values));using var reader=new BinaryReader(data);var rejected=false;
    try{Sys4MovieControlTiming.Read(reader,true);}catch(InvalidDataException){rejected=true;}
    Check(rejected,"invalid duration field"+field);malformedCases++;
}
foreach(var field in Enumerable.Range(0,5))
{
    var values=new double[5];values[field]=1;using var data=new MemoryStream(Packet(0,values));using var reader=new BinaryReader(data);var rejected=false;
    try{Sys4MovieControlTiming.Read(reader,true);}catch(InvalidDataException){rejected=true;}
    Check(rejected,"unexecuted operation duration field"+field);malformedCases++;
}
var complete=Packet(3,new[]{1.0,.5,.25,.125,.0625});
for(int length=0;length<complete.Length;length++)
{
    using var data=new MemoryStream(complete.AsSpan(0,length).ToArray());using var reader=new BinaryReader(data);var rejected=false;
    try{Sys4MovieControlTiming.Read(reader,true);}catch(EndOfStreamException){rejected=true;}
    Check(rejected,"truncated prefix"+length);truncatedCases++;
}
foreach(var length in new[]{0,1,4,8,44,80})
{
    using var data=new MemoryStream(new byte[length]);using var reader=new BinaryReader(data);
    Check(Sys4MovieControlTiming.Read(reader,false)==null&&data.Position==0,"legacy leaves stream untouched length"+length);legacyCases++;
}
using(var f=new FileStream(Path.Combine(output,"result.json"),FileMode.CreateNew,FileAccess.Write))JsonSerializer.Serialize(f,new{status="PASS",checks,validCases,malformedCases,truncatedCases,legacyCases,
    scope="Exact linked KMB5 split-timing parser synthetic memory fixtures only; known zero versus absent, legacy no-read, alignment and invalid payloads; no backend/native-engine/Unity/latency proof"},new JsonSerializerOptions{WriteIndented=true});
Console.WriteLine($"PASS {checks} parser checks; valid{validCases}/malformed{malformedCases}/truncated{truncatedCases}/legacy{legacyCases}");

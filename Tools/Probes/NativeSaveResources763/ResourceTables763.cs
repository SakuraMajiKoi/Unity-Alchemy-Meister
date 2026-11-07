using System.Buffers.Binary;

// Investigation DTO, deliberately unconnected to any VM/resource decoder.
// Native40D1E0@40DAA1..40DACD copies100*12 and1000*20 bytes from
// VM+415C and VM+4FDBC to scratch8E144 and8E5F4. Payload starts8E110.
// Native40FAA0@410B08..410D76 supplies selection and receiver arguments.
internal sealed class ResourceTables763
{
    internal const int PrefixBytes=0x5304,PrimaryCount=100,SecondaryCount=1000;
    internal sealed record Primary(int Index,int Id,int Flag,int OpaqueWord)
    {public bool Selected=>Flag==1&&Id>=0;}
    internal sealed record Secondary(int Index,int Id,int Parameter,int Flag,int OpaqueWord3,int OpaqueWord4)
    {public bool Selected=>Flag==1&&Id>=0;}
    internal Primary[] A {get;}
    internal Secondary[] B {get;}
    internal ResourceTables763(ReadOnlySpan<byte> payload)
    {
        if(payload.Length<PrefixBytes)throw new InvalidDataException("Resource prefix is truncated.");
        A=new Primary[PrimaryCount];B=new Secondary[SecondaryCount];
        for(int i=0;i<A.Length;i++)
        {int at=0x34+i*12;A[i]=new(i,I(payload,at),I(payload,at+4),I(payload,at+8));}
        for(int i=0;i<B.Length;i++)
        {int at=0x4e4+i*20;B[i]=new(i,I(payload,at),I(payload,at+4),I(payload,at+8),I(payload,at+12),I(payload,at+16));}
    }
    private static int I(ReadOnlySpan<byte> p,int at)=>BinaryPrimitives.ReadInt32LittleEndian(p.Slice(at,4));
}

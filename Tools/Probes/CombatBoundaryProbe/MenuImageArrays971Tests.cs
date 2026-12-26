using Kamidori.Runtime;
using Kamidori.Scripting;

// 971: the worker that decodes the menu images ahead of play uses its arrays again. Prints counts, bytes and numeric ids only.
// 1. Every image that it prepared is, byte by byte, the image of a fresh decode, although the arrays start with foreign contents.
// 2. The arrays are reused: far fewer new bytes than decoded bytes; the unused ones stay within their bound and go with the list.
// 3. The array owner itself: a longer free array serves, a foreign length is not kept, the longest unused length makes room.
internal static class MenuImageArrays971Tests
{
    private static readonly System.Reflection.FieldInfo Owner=typeof(Sys4CanonicalMenuImages957).GetField("buffers971",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;
    // Before the first pass: arrays with foreign contents wait for the worker.
    internal static Sys4ImageBuffers963 Begin(Sys4CanonicalMenuImages957 menu)
    {
        var buffers=(Sys4ImageBuffers963)Owner.GetValue(menu)!;
        foreach(int length in Enumerable.Range(12,11).Select(n=>1<<n)){var dirty=new byte[length];Array.Fill(dirty,(byte)0xA5);buffers.Return(dirty);}
        return buffers;
    }
    internal static void End(Sys4CanonicalSession s,Sys4CanonicalMenuImages957 menu,Sys4ImageBuffers963 buffers,Action<bool,string> expect)
    {
        long decoded=0;int same=0,other=0;
        foreach(int id in menu.Classified.Order.Where(id=>menu.Admits(id)))
        {
            Sys4NativeImageRgba fresh;try{fresh=Sys4NativeImageRgba.Decode(s.Vfs.ResolveNumeric(id).ReadAllBytes(),32);}catch(Exception e)when(e is not OutOfMemoryException){continue;}
            decoded+=fresh.Pixels.Length;if(s.Cold.Loader!.CopyPreparedImageForSetup(id,0,s.Raster).Pixels.AsSpan().SequenceEqual(fresh.Pixels))same++;else if(other++<5)expect(false,"image "+id+" differs from a fresh decode");
        }
        expect(same>1000&&other==0,"images compared: "+same+" same, "+other+" different");
        expect(buffers.NewBytes971>0&&buffers.NewBytes971*2<decoded,"the arrays were not reused: "+buffers.NewBytes971+" new of "+decoded+" decoded bytes");
        expect(buffers.HeldBytes971<=Sys4ImageBuffers963.MaximumBytes,"bound of unused arrays");expect(Owner.GetValue(menu)==null,"the arrays outlive the list");
        Pool(expect);
        Console.WriteLine("ARRAYS971 images="+same+" decodedMB="+(decoded>>20)+" newMB="+(buffers.NewBytes971>>20)+" unusedMB="+(buffers.HeldBytes971>>20));
    }
    private static void Pool(Action<bool,string> expect)
    {
        var pool=new Sys4ImageBuffers963();var a=pool.Rent(5000);expect(a.Length==8192,"next power of two");pool.Return(a);
        expect(ReferenceEquals(pool.Rent(2000),a),"twice the length serves");pool.Return(a);
        var b=pool.Rent(4097);expect(ReferenceEquals(a,b),"the same array again");pool.Return(new byte[5000]);expect(pool.HeldBytes971==0,"a foreign length is not kept");
        var big=new Sys4ImageBuffers963();big.Return(new byte[1<<20]);var wide=big.Rent(1<<18);expect(wide.Length==1<<20,"a free array of four times the length serves");expect(big.Rent(1<<18).Length==1<<18,"nothing free: a new one of its own length");
        big.Return(wide);expect(big.Rent(1<<17).Length==1<<17,"eight times the length does not serve");
        var full=new Sys4ImageBuffers963();full.Return(new byte[1<<16]);for(int n=0;n<8;n++)full.Return(new byte[8<<20]);
        expect(full.HeldBytes971<=Sys4ImageBuffers963.MaximumBytes,"full pool stays within its bound");long before=full.NewBytes971;full.Rent(1<<16);expect(full.NewBytes971-before==1<<16,"the length unused for the longest time made room");
        before=full.NewBytes971;full.Rent(8<<20);expect(full.NewBytes971==before,"the length in use stayed");
    }
}

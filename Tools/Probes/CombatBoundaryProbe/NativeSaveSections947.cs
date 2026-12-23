using System.Buffers.Binary;

// Reusable comparison of two native type3/20 save payloads. Deliberately has its
// own byte walk (no encoder/reader/model code), so it can judge both. Saved text
// is reported by entry index, length and byte position only, never by content.
public static class NativeSaveSections947
{
    public enum Section
    {
        Header,SoundEffects,PrimaryResources,SecondaryResources,Frames,UnusedReturnWords,BankCounts,Integers,Floats,
        StringWords,Strings,StringSlack,IntegerPointers,StringPointers,IgnoredBank5,RecordHeader,Records,RecordPadding,
        Manager,CopiedRecord,AllocationTail,Extent
    }
    // Index: row, frame, cell or string number; for Records it is the record ID.
    // A null side means that side has no such item, or that text is withheld.
    public readonly record struct Difference(Section Section,string Field,long Index,uint? Left,uint? Right);

    private const int Frames=0x5304,FrameBytes=0x414,RecordBytes=0x2e4,Stride=0xb94;
    private sealed class Layout
    {
        internal int FrameCount,CountsAt,StringWordsAt,StringWords,HeaderAt,RecordCount,ManagerAt;
        internal readonly int[] Counts=new int[6],At=new int[6];
        internal (int At,int Length)[] Text=Array.Empty<(int,int)>();internal int SlackAt;
    }
    private static uint U(ReadOnlySpan<byte> p,int at)=>BinaryPrimitives.ReadUInt32LittleEndian(p.Slice(at,4));
    private static Layout? Walk(ReadOnlySpan<byte> p)
    {
        var x=new Layout();
        bool Count(ReadOnlySpan<byte> b,long at,out int value){value=0;if(at<0||at+4>b.Length)return false;uint v=U(b,(int)at);value=(int)v;return v<=(uint)b.Length;}
        if(!Count(p,0,out int cutoff))return null;
        x.FrameCount=cutoff+1;long at=Frames+(long)x.FrameCount*FrameBytes;if(at+24>p.Length)return null;x.CountsAt=(int)at;
        for(int n=0;n<x.FrameCount;n++)if(U(p,Frames+n*FrameBytes+8)>256)return null;
        for(int n=0;n<6;n++)if(!Count(p,at+n*4,out x.Counts[n]))return null;
        at+=24;x.At[0]=(int)at;at+=x.Counts[0]*4L;if(at>p.Length)return null;x.At[1]=(int)at;at+=x.Counts[1]*4L;
        if(!Count(p,at,out x.StringWords))return null;x.StringWordsAt=(int)at;at+=4;x.At[2]=(int)at;long end=at+x.StringWords*4L;if(end>p.Length)return null;
        x.Text=new (int,int)[x.Counts[2]];int cursor=(int)at;
        for(int n=0;n<x.Text.Length;n++)
        {int length=p.Slice(cursor,(int)end-cursor).IndexOf((byte)0);if(length<0)return null;x.Text[n]=(cursor,length);cursor+=length+1;}
        x.SlackAt=cursor;at=end;
        for(int n=3;n<6;n++){x.At[n]=(int)at;at+=x.Counts[n]*4L;if(at>p.Length)return null;}
        if(!Count(p,at,out int width)||width!=RecordBytes||!Count(p,at+4,out x.RecordCount))return null;
        x.HeaderAt=(int)at;at+=8+(long)x.RecordCount*Stride;if(at+8+RecordBytes>p.Length)return null;x.ManagerAt=(int)at;
        long words=cutoff*0x105L+0x53ea+x.StringWords+0x2f1+x.RecordCount*0x2e8L+x.Counts.Sum(c=>(long)c);
        return words*4-8==p.Length?x:null;
    }
    // Empty result means byte-equal payloads. If one side's framing is broken,
    // only the first differing count (or the extent) is reported: nothing after
    // it can be located reliably. Two broken payloads are refused.
    public static List<Difference> Compare(ReadOnlySpan<byte> left,ReadOnlySpan<byte> right)
    {
        var found=new List<Difference>();Layout? a=Walk(left),b=Walk(right);
        if(a==null&&b==null)throw new ArgumentException("Neither payload has a valid native framing.");
        if(a==null||b==null){Broken(left,right,(a??b)!,found);return found;}
        Words(Section.Header,"Cutoff",left,right,0,0,1,found);Words(Section.Header,"CutoffParent",left,right,4,4,1,found);Words(Section.Header,"MusicTrack",left,right,8,8,1,found);
        Words(Section.SoundEffects,"Identity",left,right,12,12,10,found);
        Rows(Section.PrimaryResources,new[]{"Id","Flag","OpaqueWord"},left,right,0x34,100,found);
        Rows(Section.SecondaryResources,new[]{"Id","Parameter","Flag","OpaqueWord3","OpaqueWord4"},left,right,0x4e4,1000,found);
        for(int n=0;n<Math.Max(a.FrameCount,b.FrameCount);n++)
        {
            int at=Frames+n*FrameBytes;
            if(n>=a.FrameCount||n>=b.FrameCount)
            {found.Add(new(Section.Frames,"Present",n,n<a.FrameCount?1u:null,n<b.FrameCount?1u:null));continue;}
            void Field(string name,int offset,Section section,ReadOnlySpan<byte> l,ReadOnlySpan<byte> r)
            {uint x=U(l,at+offset),y=U(r,at+offset);if(x!=y)found.Add(new(section,name,n,x,y));}
            Field("Parent",0,Section.Frames,left,right);Field("ScriptId",4,Section.Frames,left,right);Field("ReturnCount",8,Section.Frames,left,right);
            uint used=Math.Max(U(left,at+8),U(right,at+8));
            for(int k=0;k<256;k++)Field("Return["+k+"]",12+k*4,k<used?Section.Frames:Section.UnusedReturnWords,left,right);
            Field("BlockIndex",0x40c,Section.Frames,left,right);Field("CodeIndex",0x410,Section.Frames,left,right);
        }
        for(int n=0;n<6;n++)if(a.Counts[n]!=b.Counts[n])found.Add(new(Section.BankCounts,"Bank"+n,n,(uint)a.Counts[n],(uint)b.Counts[n]));
        Bank(0,Section.Integers,left,right);Bank(1,Section.Floats,left,right);
        Words(Section.StringWords,"DWORDs",left,right,a.StringWordsAt,b.StringWordsAt,1,found);
        for(int n=0;n<Math.Min(a.Text.Length,b.Text.Length);n++)
        {
            var (x,xl)=a.Text[n];var (y,yl)=b.Text[n];
            if(xl!=yl)found.Add(new(Section.Strings,"ByteLength",n,(uint)xl,(uint)yl));
            int same=left.Slice(x,xl).CommonPrefixLength(right.Slice(y,yl));
            if(same<Math.Min(xl,yl))found.Add(new(Section.Strings,"Byte["+same+"]",n,null,null));
        }
        Bytes(Section.StringSlack,0,left.Slice(a.SlackAt,a.At[3]-a.SlackAt),right.Slice(b.SlackAt,b.At[3]-b.SlackAt),found);
        Bank(3,Section.IntegerPointers,left,right);Bank(4,Section.StringPointers,left,right);Bank(5,Section.IgnoredBank5,left,right);
        Words(Section.RecordHeader,"Count",left,right,a.HeaderAt+4,b.HeaderAt+4,1,found);
        Records(left,right,a,b,found);
        Words(Section.Manager,"4ACAC",left,right,a.ManagerAt,b.ManagerAt,1,found);Words(Section.Manager,"4ACB0",left,right,a.ManagerAt+4,b.ManagerAt+4,1,found);
        Words(Section.CopiedRecord,"Word",left,right,a.ManagerAt+8,b.ManagerAt+8,185,found);
        int tail=8+RecordBytes;Bytes(Section.AllocationTail,0,left.Slice(a.ManagerAt+tail),right.Slice(b.ManagerAt+tail),found);
        if(found.Count==0&&!left.SequenceEqual(right))throw new InvalidOperationException("Section walk missed a byte difference.");
        return found;
        void Bank(int bank,Section section,ReadOnlySpan<byte> l,ReadOnlySpan<byte> r)=>
            Words(section,"Cell",l,r,a.At[bank],b.At[bank],Math.Min(a.Counts[bank],b.Counts[bank]),found);
    }
    private static void Records(ReadOnlySpan<byte> left,ReadOnlySpan<byte> right,Layout a,Layout b,List<Difference> found)
    {
        List<(int Id,int At)> Read(ReadOnlySpan<byte> p,Layout x)
        {var rows=new List<(int,int)>();for(int n=0,at=x.HeaderAt+8;n<x.RecordCount;n++,at+=Stride)rows.Add(((int)U(p,at),at));return rows;}
        var l=Read(left,a);var r=Read(right,b);
        var byId=r.GroupBy(x=>x.Id).ToDictionary(g=>g.Key,g=>new Queue<int>(g.Select(x=>x.At)));var matched=new List<int>();
        foreach(var (id,at) in l)
        {
            if(!byId.TryGetValue(id,out var queue)||queue.Count==0){found.Add(new(Section.Records,"Present",id,1,null));continue;}
            int other=queue.Dequeue();matched.Add(other);
            for(int k=0;k<185;k++){uint x=U(left,at+4+k*4),y=U(right,other+4+k*4);if(x!=y)found.Add(new(Section.Records,"Word["+k+"]",id,x,y));}
            Bytes(Section.RecordPadding,id,left.Slice(at+4+RecordBytes,Stride-4-RecordBytes),right.Slice(other+4+RecordBytes,Stride-4-RecordBytes),found);
        }
        foreach(var (id,at) in r)if(byId[id].Contains(at))found.Add(new(Section.Records,"Present",id,null,1));
        if(!matched.SequenceEqual(matched.OrderBy(x=>x)))found.Add(new(Section.Records,"Order",-1,null,null));
    }
    private static void Broken(ReadOnlySpan<byte> left,ReadOnlySpan<byte> right,Layout x,List<Difference> found)
    {
        bool Check(Section section,string field,long index,int at,ReadOnlySpan<byte> l,ReadOnlySpan<byte> r)
        {
            uint? p=at+4<=l.Length?U(l,at):null,q=at+4<=r.Length?U(r,at):null;
            if(p==q)return false;found.Add(new(section,field,index,p,q));return true;
        }
        if(Check(Section.Header,"Cutoff",0,0,left,right))return;
        for(int n=0;n<x.FrameCount;n++)if(Check(Section.Frames,"ReturnCount",n,Frames+n*FrameBytes+8,left,right))return;
        for(int n=0;n<6;n++)if(Check(Section.BankCounts,"Bank"+n,n,x.CountsAt+n*4,left,right))return;
        if(Check(Section.StringWords,"DWORDs",0,x.StringWordsAt,left,right))return;
        if(left.Length==right.Length)
        {
            for(int n=0;n<x.Text.Length;n++)
            {int l=left.Slice(x.Text[n].At).IndexOf((byte)0),r=right.Slice(x.Text[n].At).IndexOf((byte)0);if(l!=r){found.Add(new(Section.Strings,"ByteLength",n,l<0?null:(uint)l,r<0?null:(uint)r));return;}}
        }
        if(Check(Section.RecordHeader,"Width",0,x.HeaderAt,left,right)||Check(Section.RecordHeader,"Count",0,x.HeaderAt+4,left,right))return;
        found.Add(new(Section.Extent,"PayloadBytes",0,(uint)left.Length,(uint)right.Length));
    }
    private static void Words(Section section,string field,ReadOnlySpan<byte> left,ReadOnlySpan<byte> right,int a,int b,int count,List<Difference> found)
    {
        if(left.Slice(a,count*4).SequenceEqual(right.Slice(b,count*4)))return;
        for(int n=0;n<count;n++){uint x=U(left,a+n*4),y=U(right,b+n*4);if(x!=y)found.Add(new(section,field,n,x,y));}
    }
    private static void Rows(Section section,string[] fields,ReadOnlySpan<byte> left,ReadOnlySpan<byte> right,int at,int rows,List<Difference> found)
    {
        for(int n=0;n<rows;n++)for(int k=0;k<fields.Length;k++,at+=4)
        {uint x=U(left,at),y=U(right,at);if(x!=y)found.Add(new(section,fields[k],n,x,y));}
    }
    private static void Bytes(Section section,long index,ReadOnlySpan<byte> left,ReadOnlySpan<byte> right,List<Difference> found)
    {
        if(left.SequenceEqual(right))return;
        if(left.Length!=right.Length)found.Add(new(section,"ByteLength",index,(uint)left.Length,(uint)right.Length));
        for(int n=0;n<Math.Min(left.Length,right.Length);n++)if(left[n]!=right[n])found.Add(new(section,"Byte["+n+"]",index,left[n],right[n]));
    }
    public static string Summary(IEnumerable<Difference> differences)=>
        string.Join("; ",differences.GroupBy(d=>d.Section).Select(g=>g.Key+"="+g.Count()));
}

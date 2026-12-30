using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// 972: the text state behind a load (size, face, colours, edge, name box). Numbers and hashes only, never a message.
internal static class Text972Tests
{
    private const int Budget=64*1024*1024;
    // The message logs of the user's original saves. A native load runs the setup of SYSTEM4 again (0x71 for the layouts 1 to 9 at 1FC..25C), so
    // nine groups 1..9 in a row on one record index are a load; the next text record is the first message that the original showed after it.
    internal static void Logs(string root)
    {
        int loads=0,shown=0;var states=new SortedDictionary<string,int>();var others=new SortedDictionary<string,int>();var places=new SortedDictionary<string,int>();
        foreach(string path in Directory.GetFiles(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),"SAVE*.DAT").OrderBy(p=>p.Length).ThenBy(p=>p,StringComparer.Ordinal))
        {
            if(!int.TryParse(Path.GetFileNameWithoutExtension(path)[4..],out int slot))continue;
            var document=Sys4NativeSaveContainer710.Read(NativeSharedSave952Tests.Read(path),Budget);var log=Sys4NativeHistory950.Read(document.Trailer.Span,Budget);
            var g=log.Groups.ToArray();var r=log.Records.ToArray();var first=new HashSet<int>();
            string State(Sys4NativeHistory950.Record x)=>"layout="+x.Slot+" size="+x.Size+" fill="+x.Word550.ToString("X6")+" edge="+x.Word554.ToString("X6")+" 558="+x.Word558.ToString("X6")+" effect="+x.Effect;
            var line=new List<string>();
            for(int n=0;n+8<g.Length;n++)
            {
                bool setup=true;for(int k=0;k<9;k++)setup&=g[n+k].Slot==k+1&&g[n+k].RecordIndex==g[n].RecordIndex;if(!setup)continue;
                loads++;int at=g[n].RecordIndex;int text=Array.FindIndex(r,Math.Min(at,r.Length),x=>(x.Flags&0x60000000u)==0&&x.Text.Length>0);
                line.Add("group="+n+" record="+at+(text<0?" (no text behind it)":" text="+text+" "+State(r[text])));if(text>=0&&first.Add(text)){shown++;string place="layout="+r[text].Slot+" at="+r[text].Left+","+r[text].Top+(r.Skip(text+1).TakeWhile(x=>(x.Flags&1)==0).FirstOrDefault(x=>x.Text.Length>0&&x.Top!=r[text].Top) is {} below?" next line="+(below.Top-r[text].Top):" one line");places[place]=places.GetValueOrDefault(place)+1;states[State(r[text])]=states.GetValueOrDefault(State(r[text]))+1;}
            }
            for(int n=0;n<r.Length;n++)if((r[n].Flags&0x60000000u)==0&&r[n].Text.Length>0&&!first.Contains(n))others[State(r[n])]=others.GetValueOrDefault(State(r[n]))+1;
            if(r.Length>0||line.Count>0)Console.WriteLine("LOG slot="+slot+" groups="+g.Length+" records="+r.Length+" loads="+line.Count+(line.Count==0?"":" | "+string.Join(" | ",line.Take(12))));
        }
        Console.WriteLine("LOADS "+loads+" first messages "+shown);foreach(var x in places)Console.WriteLine("PLACE "+x.Key+" n="+x.Value);foreach(var x in states)Console.WriteLine("FIRST "+x.Key+" n="+x.Value);foreach(var x in others)Console.WriteLine("OTHER "+x.Key+" n="+x.Value);
    }
    // The parts of a word that a line break divides: letters on both sides, and the unit behind the first part (half of the size wide) would have passed
    // the right border of layout 1 (word 24, 305h after 1C1), so the message wrapped there (0045B9AD..B9E4); an authored line end stands before the border.
    private const int Border=0x305;
    internal static List<int> Splits(Sys4NativeHistory950.Record[] r)
    {
        static byte[] Cut(byte[] b){int n=Array.IndexOf(b,(byte)0);return n<0?b:b[..n];}
        static bool Letter(byte b)=>b>='a'&&b<='z'||b>='A'&&b<='Z';var found=new List<int>();
        // 0045B0A0 and 06F write the break as a record of its own without text, so it lies between the two parts.
        int before=-1;bool broken=false;
        for(int n=0;n<r.Length;n++)
        {
            if((r[n].Flags&0x60000004u)!=0)continue;if((r[n].Flags&1)!=0){before=-1;broken=false;}broken|=(r[n].Flags&8)!=0;byte[] b=Cut(r[n].Text.ToArray());if(b.Length==0)continue;
            if(broken&&before>=0){byte[] a=Cut(r[before].Text.ToArray());if(Letter(a[^1])&&Letter(b[0])&&r[before].Right+r[before].Size/2>Border)found.Add(n);}
            before=n;broken=false;
        }
        return found;
    }
    // Words that the messages in the logs of the original and of the user's saves wrapped inside.
    // 00456490 draws a page from these records alone and breaks a line only at that flag, so a page breaks where the message broke.
    internal static void Breaks(string root)
    {
        int total=0;var states=new SortedDictionary<string,int>();string user=Path.Combine(root,"Ported Game/Saves/DevelopmentSlots949/profile-manual956");
        foreach(string path in Directory.GetFiles(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),"SAVE*.DAT").Concat(Directory.GetFiles(user,"SAVE0?.DAT")).OrderBy(p=>p.Length).ThenBy(p=>p,StringComparer.Ordinal))
        {
            string name=Path.GetFileNameWithoutExtension(path)[4..];if(!int.TryParse(name,out _))continue;bool own=path.StartsWith(user,StringComparison.Ordinal);
            var r=Sys4NativeHistory950.Read(Sys4NativeSaveContainer710.Read(NativeSharedSave952Tests.Read(path),Budget).Trailer.Span,Budget).Records.ToArray();int split=0,lines=0;var widths=new SortedDictionary<string,int>();
            lines=r.Count(x=>(x.Flags&0x60000005u)==0&&(x.Flags&8)!=0);foreach(int n in Splits(r)){split++;string at="size="+r[n].Size+" flags="+r[n].Flags.ToString("X");widths[at]=widths.GetValueOrDefault(at)+1;}
            total+=split;if(split>0||own)Console.WriteLine("BREAKS "+(own?"user ":"original ")+name+" records="+r.Length+" lines="+lines+" splitWords="+split+" "+string.Join(" | ",widths.Select(x=>x.Key+" n="+x.Value)));
        }
        Console.WriteLine("BREAKS total "+total);
    }
    internal static string Face(string face)=>face.Length==0?"none":string.Join("-",face.Select(x=>((int)x).ToString("X")));
    // What SAVE.BIN@26D0..277C leaves behind before it asks for the load: size 22, fill FFFFFF, face 279, bold, secondary size 8, line spacing 10; effect
    // and edge are cells of the running game (FD498..FD49A, as CHECKCONFIG writes them: 545454, 3, 1); aspect 1 is SYSTEM4@330.
    // For test callers that are no running game. A null stays what it was before: a caller without a text object.
    // 974: OtherFace, when set, is the font that the caller of the load has chosen.
    internal static string OtherFace="";
    internal static Sys4NativeTextCaller972 Caller(Sys4Vm candidate)=>new(22,OtherFace.Length>0?OtherFace:candidate.TryGetGlobalString(0x279,out var face)&&face.Length>0?face:Sys4CanonicalFonts.ProfileFace,700,1,3,0xFFFFFF,0x545454,10,8,1,1){Layouts=Layouts()};
    // The layouts as SYSTEM4 leaves them: cursors 079 @33C..470, records of text 213 @4A0 and of the name @60C and @628. The ranges of 2 to 7 are calculated there and stay empty here.
    private static Sys4NativeAdvLayouts.Caller972 Layouts()
    {
        var all=Enumerable.Range(0,10).Select(n=>
        {
            var l=new Sys4NativeAdvLayouts.Layout();if(n is >=1 and <=6){l.Set(0x1c,63);l.Set(0x20,28);}else if(n==7){l.Set(0x1c,10);l.Set(0x20,11);}else if(n>=8){l.Set(0x1c,1);l.Set(0x20,1);}
            if(n is 1 or >=8){l.Set(0x68,n==1?55000:59000);l.Set(0x6c,500);}return l.Copy972();
        }).ToArray();
        return new(all.Select(x=>x.Words).ToArray(),all.Select(x=>x.Known).ToArray());
    }
    // The rows top..bottom of a BGRA picture as PNG.
    internal static void Png(string path,byte[] bgra,int width,int top,int bottom)
    {
        var rows=new MemoryStream();using(var z=new System.IO.Compression.ZLibStream(rows,System.IO.Compression.CompressionLevel.Fastest,true))
            for(int y=top;y<bottom;y++){z.WriteByte(0);var line=new byte[width*3];for(int x=0;x<width;x++)for(int k=0;k<3;k++)line[x*3+k]=bgra[(y*width+x)*4+2-k];z.Write(line);}
        using var file=File.Create(path);file.Write(new byte[]{0x89,0x50,0x4E,0x47,0xD,0xA,0x1A,0xA});
        void Chunk(string name,byte[] data)
        {
            var body=System.Text.Encoding.ASCII.GetBytes(name).Concat(data).ToArray();uint crc=uint.MaxValue;foreach(byte b in body){crc^=b;for(int k=0;k<8;k++)crc=(crc&1)!=0?crc>>1^0xEDB88320:crc>>1;}crc=~crc;
            byte[] Big(uint v)=>new[]{(byte)(v>>24),(byte)(v>>16),(byte)(v>>8),(byte)v};file.Write(Big((uint)data.Length));file.Write(body);file.Write(Big(crc));
        }
        int h=bottom-top;Chunk("IHDR",new byte[]{0,0,(byte)(width>>8),(byte)width,0,0,(byte)(h>>8),(byte)h,8,2,0,0,0});Chunk("IDAT",rows.ToArray());Chunk("IEND",Array.Empty<byte>());
    }
    internal static void Run(string root,string output,string selection)
    {
        if(selection=="logs")Logs(root);
        else if(selection=="breaks")Breaks(root);
        else if(selection.StartsWith("load:",StringComparison.Ordinal))NativeSaveReload954Tests.Text972(root,output,selection[5..]);
        else throw new ArgumentException("text972: "+selection);
    }
}

using System.Text.Json;
using Kamidori.Scripting;
// 662: multi-character ruby preparation pieces. Whole-reading extent (Sys4PreparedNativeFont.MeasureAnsi) against the
// independent probe oracle (own DC/font, GetTextExtentPoint32A == GetTextExtentExPointA), and font355C8 GGO glyphs.
// Synthetic LOGFONTs only; no game text is printed.
internal static class Ruby662Tests
{
    private static byte[] LogFont(int height,int width,string face)
    {
        var raw=new byte[60];BitConverter.GetBytes(height).CopyTo(raw,0);BitConverter.GetBytes(width).CopyTo(raw,4);raw[23]=1; //DEFAULT_CHARSET
        var name=Sys4TextEncoding.ShiftJis.GetBytes(face);Array.Copy(name,0,raw,28,Math.Min(31,name.Length));return raw;
    }
    internal static void Run(string output)
    {
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("Ruby662: "+why);}
        var faces=new[]{"ＭＳ ゴシック","ＭＳ 明朝","メイリオ"};var samples=new[]{"The God Captor","AB","x y","ab-cd"};var rows=new List<object>();
        foreach(var face in faces)
        {
            var f448=LogFont(-8,-4,face);var f355=LogFont(8,4,face);
            foreach(var s in samples)
            {
                var bytes=Sys4TextEncoding.ShiftJis.GetBytes(s);var a=Sys4PreparedNativeFont.MeasureAnsi(f448,bytes);var o=RubyExtentOracle.Measure(f448,bytes);
                Check(a==o,"whole-reading extent equals oracle for "+face+" sample"+Array.IndexOf(samples,s));rows.Add(new{face=Array.IndexOf(faces,face),sample=Array.IndexOf(samples,s),cx=a.Width,cy=a.Height});
            }
            var letters=samples[0].Where(c=>c!=' ').Distinct().Select(c=>(uint)c).ToArray();
            foreach(var format in new[]{1,5,6})
            {
                var font=Sys4PreparedNativeFont.Prepare(f355,letters,new[]{format});
                Check(letters.All(c=>font.GetGlyph(c,format).HasBitmap),"font355C8 nonblank glyphs have bitmaps, format"+format);
                Check(font.Ascent>0&&font.Ascent<=8,"font355C8 tmAscent within the 8-pixel cell");
            }
        }
        bool Refused(Action x){try{x();return false;}catch(ArgumentException){return true;}}
        Check(Refused(()=>Sys4PreparedNativeFont.MeasureAnsi(LogFont(-8,-4,faces[0]),new byte[]{0x41,0,0x42})),"embedded NUL refused");
        Check(Refused(()=>Sys4PreparedNativeFont.MeasureAnsi(LogFont(-8,-4,faces[0]),Array.Empty<byte>())),"empty refused");
        File.WriteAllText(Path.Combine(output,"ruby662.json"),JsonSerializer.Serialize(new{status="PASS",checks,rows,scope="GDI extent/glyph preparation pieces on synthetic LOGFONTs. ADV placement, Unity pixels and native pixel parity are separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" ruby checks");
    }
}

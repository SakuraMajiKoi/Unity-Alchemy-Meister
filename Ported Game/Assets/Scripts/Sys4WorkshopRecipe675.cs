#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
namespace Kamidori.Scripting
{
// Development-only named recipe and expected outcome. No VM/state deserializer.
internal static class Sys4WorkshopRecipe675
{
    internal const string Recipe="workshop675-first-home-day30-last-choice-v1";
    internal const string Header="KAMIDORI-DEVELOPMENT-WORKSHOP-RECIPE-1";
    internal const int MaximumBytes=64*1024*1024; // explicit format/admission budget
    internal static string Admit(string root,string slot)
    {
        if(string.IsNullOrWhiteSpace(slot)||slot.Length>80||slot.Any(c=>!(c>='a'&&c<='z'||c>='A'&&c<='Z'||c>='0'&&c<='9'||c=='-'||c=='_')))throw new ArgumentException("A simple development state slot name is required.");
        var folder=Path.GetFullPath(root);var file=Path.Combine(folder,slot+".wds");
        for(var p=new DirectoryInfo(folder);p!=null;p=p.Parent)if(p.Exists&&(p.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Development state root crosses a reparse point.");
        if(File.Exists(file)&&(File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)throw new IOException("Development state is a reparse point.");
        return file;
    }
    internal static void Write(string root,string slot,IReadOnlyDictionary<string,string> outcome)
    {
        var file=Admit(root,slot);if(File.Exists(file))throw new IOException("Development state slot already exists; overwrite is unavailable.");
        var lines=new[]{Header,Recipe}.Concat(outcome.OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key+"\t"+p.Value)).ToArray();
        if(lines.Any(l=>l.Contains('\r')||l.Contains('\n'))||lines.Skip(2).Any(l=>l.Count(c=>c=='\t')!=1))throw new InvalidDataException("Noncanonical recipe fields.");
        var bytes=new UTF8Encoding(false,true).GetBytes(string.Join("\n",lines)+"\n");if(bytes.Length>MaximumBytes)throw new InvalidDataException("Development recipe exceeds budget.");
        Directory.CreateDirectory(root);Admit(root,slot);
        var pending=file+"."+Guid.NewGuid().ToString("N")+".pending";
        using(var f=new FileStream(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(bytes,0,bytes.Length);f.Flush(true);}
        File.Move(pending,file); // no overwrite; failures retain pending evidence
    }
    internal static SortedDictionary<string,string> Read(string root,string slot)
    {
        var file=Admit(root,slot);using var f=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(f.Length>MaximumBytes)throw new InvalidDataException("Development recipe exceeds budget.");
        using var reader=new StreamReader(f,new UTF8Encoding(false,true),false);
        if(reader.ReadLine()!=Header||reader.ReadLine()!=Recipe)throw new InvalidDataException("Unsupported development recipe.");
        var result=new SortedDictionary<string,string>(StringComparer.Ordinal);string? previous=null,line;
        while((line=reader.ReadLine())!=null)
        {var fields=line.Split('\t');if(fields.Length!=2||fields[0].Length==0||(previous!=null&&string.CompareOrdinal(previous,fields[0])>=0))throw new InvalidDataException("Duplicate, unordered or malformed recipe field.");result.Add(fields[0],fields[1]);previous=fields[0];}
        if(result.Count==0)throw new InvalidDataException("Empty recipe outcome.");return result;
    }
    internal static string[] Differences(IReadOnlyDictionary<string,string> expected,IReadOnlyDictionary<string,string> actual)
        =>expected.Keys.Union(actual.Keys).OrderBy(x=>x,StringComparer.Ordinal).Where(k=>!expected.TryGetValue(k,out var a)||!actual.TryGetValue(k,out var b)||a!=b).ToArray();
}
}

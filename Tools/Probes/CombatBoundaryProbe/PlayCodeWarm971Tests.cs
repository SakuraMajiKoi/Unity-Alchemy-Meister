using System.Reflection;
using System.Text.RegularExpressions;
using Kamidori.Scripting;

// 971: the list of play methods that the Title's helper compiles.
// 1. Every named type and method exists (a renamed method would silently go back to being compiled in a frame of play).
// 2. No method is named twice or already in the list of the load. 3. One run compiles all of them, a second run does nothing.
internal static class PlayCodeWarm971Tests
{
    internal static void Run()
    {
        int checks=0,failures=0;void Expect(bool ok,string what){checks++;if(!ok){failures++;Console.WriteLine("FAILED "+what);}}
        const BindingFlags all=BindingFlags.Static|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;
        Dictionary<string,HashSet<string>> Read(Type list)
        {
            var rows=new Dictionary<string,HashSet<string>>();
            foreach(string table in new[]{"Runtime","Scripting"})
                foreach(string row in ((string)list.GetField(table,all)!.GetRawConstantValue()!).Split(';',StringSplitOptions.RemoveEmptyEntries))
                {
                    int at=row.IndexOf(':');string name="Kamidori."+table+"."+row[..at];if(!rows.TryGetValue(name,out var names))rows.Add(name,names=new());
                    foreach(string method in row[(at+1)..].Split(','))Expect(names.Add(method),"named twice: "+name+":"+method);
                }
            return rows;
        }
        var play=Read(typeof(Sys4PlayCodeWarm971));var load=Read(typeof(Sys4LoadCodeWarm966));var assembly=typeof(Sys4PlayCodeWarm971).Assembly;int named=0;
        foreach(var row in play)
        {
            var type=assembly.GetType(row.Key,false);Expect(type!=null,"type "+row.Key);if(type==null)continue;
            // A method of its own, or one that the compiler made from it.
            var made=type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all)).Select(m=>m.Name)
                .Concat(type.GetNestedTypes(BindingFlags.NonPublic).Where(t=>t.Name.StartsWith('<')).SelectMany(t=>t.GetMethods(all).Select(m=>m.Name).Append(t.Name))).ToHashSet();
            foreach(string name in row.Value)
            {
                named++;Expect(made.Contains(name)||made.Any(m=>m.StartsWith("<"+name+">",StringComparison.Ordinal)),"method "+row.Key+":"+name);
                Expect(!load.TryGetValue(row.Key,out var other)||!other.Contains(name),"already in the list of the load: "+row.Key+":"+name);
            }
        }
        Expect(play.Count>50&&named>200,"the list was read: "+play.Count+" types, "+named+" methods");
        Sys4PlayCodeWarm971.Run();int first=Sys4PlayCodeWarm971.Methods;Expect(first>=named&&Sys4PlayCodeWarm971.Missing==0,"compiled "+first+" for "+named+" names, "+Sys4PlayCodeWarm971.Missing+" types missing");
        Sys4PlayCodeWarm971.Run();Expect(Sys4PlayCodeWarm971.Methods==first,"a second run compiled again");
        Console.WriteLine("PLAYCODE971 types="+play.Count+" names="+named+" compiled="+first+" ms="+Sys4PlayCodeWarm971.Milliseconds.ToString("F0")+" checks="+checks+" failures="+failures);
        if(failures!=0)throw new InvalidOperationException(failures+" failures");
    }
}

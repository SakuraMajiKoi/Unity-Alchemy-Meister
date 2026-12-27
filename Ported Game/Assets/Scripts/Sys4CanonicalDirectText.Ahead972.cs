#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// 972: PrepareStrings in slices, for the strings of a story that is not called yet. The work hardly depends on the number of strings: it visits every
// profile (17582 after a load) twice, 10 to 13 ms each time, in the update that calls the story. In slices it fits into the passes in which a place only waits.
// Every other extension of the vocabulary finishes the open slices first, so between two slices nobody sees a character or a string that only some profiles have.
// If one string is refused, nothing is added: the call of its story prepares it as before and raises the original refusal.
internal sealed partial class Sys4CanonicalDirectText
{
    private const int ProfilesOfSlice972=2500; // host value: 2 to 3 ms
    private IEnumerator<int>? open972;
    internal bool Ahead972=>open972!=null;
    internal string[] Fresh972(IEnumerable<string> texts)=>texts.Where(t=>!Strings.Contains(t)).Distinct(StringComparer.Ordinal).ToArray();
    internal void Begin972(string[] fresh){Finish972();if(fresh.Length>0)open972=Slices972(fresh).GetEnumerator();}
    internal void Step972()
    {
        if(open972 is not {} work)return;
        bool more=false;try{more=work.MoveNext();}finally{if(!more&&ReferenceEquals(open972,work))open972=null;}
    }
    private void Finish972(){while(open972!=null)Step972();}
    private IEnumerable<int> Slices972(string[] fresh)
    {
        var wanted=new SortedSet<uint>();foreach(string text in fresh)Chars(text,wanted);wanted.ExceptWith(Characters);
        if(wanted.Count>0)
        {
            using(Sys4GdiFontFacts953.Begin())foreach(int n in signatureNodes)PrepareSignaturePackets(graph.Node(n),wanted);
            Characters.UnionWith(wanted);yield return 0;
            for(int n=0;n<profileList.Count;n++){profileList[n].SelectAppendedPackets();if(n%ProfilesOfSlice972==ProfilesOfSlice972-1)yield return n;}
            yield return 0;
        }
        var encoded=fresh.Select(Sys4PreparedNativeDirectText.EncodedString.Encode).ToArray();var panel=new Sys4PreparedNativeDirectText.PreparedPanel953(encoded);
        var shared=new Dictionary<string,Sys4PreparedNativeDirectText.PreparedVocabulary>(StringComparer.Ordinal);
        Sys4PreparedNativeDirectText.PreparedVocabulary? Choose(int n)
        {
            if(shared.TryGetValue(profileKeys953[n],out var known)&&known.Matches(profileList[n]))return known;
            var made=profileList[n].TryPrepareAppended953(panel);if(made!=null)shared[profileKeys953[n]]=made;return made;
        }
        var chosen=new Sys4PreparedNativeDirectText.PreparedVocabulary[profileList.Count];
        for(int n=0;n<chosen.Length;n++){if(Choose(n) is not {} one)yield break;chosen[n]=one;if(n%ProfilesOfSlice972==ProfilesOfSlice972-1)yield return n;}
        yield return 0;
        // Packets that others added since then change only the generation that a vocabulary names: the profile is asked again.
        for(int n=0;n<chosen.Length;n++)
        {
            profileList[n].UseAppendedVocabulary953(chosen[n].Matches(profileList[n])?chosen[n]:Choose(n)??throw new InvalidOperationException("An admitted string was refused later."));
            if(n%ProfilesOfSlice972==ProfilesOfSlice972-1)yield return n;
        }
        foreach(var e in encoded){Strings.Add(e.Text);appended.Add(e);}
    }
}
}

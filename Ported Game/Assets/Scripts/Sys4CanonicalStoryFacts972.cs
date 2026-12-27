#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
namespace Kamidori.Scripting
{
// 972: what the load boundary of a story (Sys4CanonicalAdvText) selects from its script, each list in instruction order. A script never changes,
// so the Town's look-ahead makes this on a worker; without it the boundary makes it itself. SC0510 has 1.3 MB and was walked eight times.
// Only the selection by opcode and operand kind is kept: what the boundary asks of the session and of the texts it still asks every time.
internal sealed class Sys4CanonicalStoryFacts972
{
    internal readonly int[] Sizes;                          // 0x75 literal, distinct
    internal readonly uint[] Weights;                       // 0x2BD literal
    internal readonly bool ChangesFace;                     // 0x1A5
    internal readonly Sys4Instruction[] StringWrites;       // 0x192 into a global string
    internal readonly (Sys4Instruction Write,uint Bank)[] PointerWrites; // 0x192 through a pointer that one of the four commands before binds to a global string
    internal readonly (Sys4Instruction Site,Sys4Instruction? Before)[] PictureSites; // 0x1F9 of the story's picture cell, and the command before it
    internal readonly (int Offset,int Id)[] Music,Voices;   // 0xB7 or 0xBF, 0xC4, literal
    private Sys4CanonicalStoryFacts972(Sys4Script script)
    {
        var sizes=new List<int>();var weights=new List<uint>();var strings=new List<Sys4Instruction>();var pointers=new List<(Sys4Instruction,uint)>();var sites=new List<(Sys4Instruction,Sys4Instruction?)>();var music=new List<(int,int)>();var voices=new List<(int,int)>();
        var all=script.Instructions;int count=all.Count;
        for(int k=0;k<count;k++)
        {
            var i=all[k];
            switch(i.Opcode)
            {
                case 0x75:if(i.ArgumentCount==1&&i.Argument(0).Type==0)sizes.Add(unchecked((int)i.Argument(0).RawValue));break;
                case 0x2BD:if(i.ArgumentCount==1&&i.Argument(0).Type==0)weights.Add(i.Argument(0).RawValue);break;
                case 0xB7:case 0xBF:case 0xC4:
                    if(i.ArgumentCount==1&&i.Argument(0).Type==0)(i.Opcode==0xC4?voices:music).Add((i.ByteOffset,unchecked((int)i.Argument(0).RawValue)));break;
                case 0x1A5:ChangesFace=true;break;
                case 0x1F9:if(i.ArgumentCount>=2&&i.Argument(0) is {Type:3,RawValue:0xFD41B})sites.Add((i,k>0?all[k-1]:null));break;
                case 0x192:
                    if(i.ArgumentCount!=2)break;
                    if(i.Argument(0).Type==5)strings.Add(i);
                    else if(i.Argument(0).Type is 8 or 14)
                        for(int m=k-1;m>=0&&m>=k-4;m--)
                        {
                            var q=all[m];if(!(q.Opcode==0x61&&q.ArgumentCount==3||q.Opcode==0x12C&&q.ArgumentCount==5)||q.Argument(0).Type!=i.Argument(0).Type||q.Argument(0).RawValue!=i.Argument(0).RawValue)continue;
                            if(q.Argument(1).Type==5)pointers.Add((i,q.Argument(1).RawValue));break;
                        }
                    break;
            }
        }
        Sizes=sizes.Distinct().ToArray();Weights=weights.ToArray();StringWrites=strings.ToArray();PointerWrites=pointers.ToArray();PictureSites=sites.ToArray();Music=music.ToArray();Voices=voices.ToArray();
    }
    private static readonly ConditionalWeakTable<Sys4Script,Sys4CanonicalStoryFacts972> kept=new ConditionalWeakTable<Sys4Script,Sys4CanonicalStoryFacts972>();
    internal static Sys4CanonicalStoryFacts972 Of(Sys4Script script)=>kept.GetValue(script,s=>new Sys4CanonicalStoryFacts972(s));
}
}

#nullable enable
using System;
using System.IO;
using System.Text;
namespace Kamidori.Scripting
{
//472530 sound section ->registered integer cells via474870/atoi/42DD80.
//Only complete signed decimal Int32 is admitted here. Other atoi grammar and
//overflow remain refused. Missing values stay unknown: no first-run merge or
//NOSETMUSIC/persistence order, physical setting or backend selection is claimed.
internal sealed class Sys4NativeSoundInput724
{
    private static readonly string[] Keys={"Sound","Music","SE","Voice","Movie","Volume0","Volume1","Volume2","Volume3","Volume4","MusicFadeOnVoicePlaying","MusicFadeOnVoicePlayingVolume","UseDirectSound","UseDirectSoundEmuration","DirectSoundCooperativeLevel"};
    private readonly int?[] values;
    private Sys4NativeSoundInput724(int?[] values){this.values=values;}
    internal Sys4NativeSoundInput724 WithStoredWrite923(string key,int value)
    {
        int index=Array.IndexOf(Keys,key);
        if(index<0)throw new NotSupportedException("Unadmitted stored sound preference key.");
        var copy=(int?[])values.Clone();copy[index]=value;
        return new Sys4NativeSoundInput724(copy);
    }
    internal bool TryRead(string key,out int value)
    {
        int n=Array.IndexOf(Keys,key);value=0;
        if(n<0||!values[n].HasValue)return false;
        value=values[n]!.Value;return true;
    }
    internal static Sys4NativeSoundInput724 Read(Sys4NativeSettings710 input)
    {
        if(input==null)throw new ArgumentNullException(nameof(input));
        var prepared=new int?[Keys.Length];byte[] section=Encoding.ASCII.GetBytes("sound");
        for(int n=0;n<Keys.Length;n++)
        {
            if(!input.TryGet(section,Encoding.ASCII.GetBytes(Keys[n]),out var value))continue;
            var bytes=value.Span;int at=0;bool negative=false;
            if(bytes.Length>0&&(bytes[0]==(byte)'-'||bytes[0]==(byte)'+')){negative=bytes[0]==(byte)'-';at++;}
            if(at==bytes.Length)throw new InvalidDataException("Unadmitted native sound integer grammar.");
            long magnitude=0,limit=negative?2147483648L:int.MaxValue;
            for(;at<bytes.Length;at++)
            {
                byte b=bytes[at];if(b<(byte)'0'||b>(byte)'9')throw new InvalidDataException("Unadmitted native sound integer grammar.");
                magnitude=magnitude*10+b-(byte)'0';
                if(magnitude>limit)throw new InvalidDataException("Unadmitted native sound integer overflow.");
            }
            prepared[n]=(int)(negative?-magnitude:magnitude);
        }
        return new Sys4NativeSoundInput724(prepared);
    }
}
}

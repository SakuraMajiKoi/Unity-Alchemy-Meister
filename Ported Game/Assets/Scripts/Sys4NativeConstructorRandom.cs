#nullable enable
namespace Kamidori.Scripting
{
internal readonly struct Sys4NativeConstructorRandom
{
    internal readonly uint Key593AC,EncodedZero593B0,Reseed;
    internal readonly int Draws;
    private Sys4NativeConstructorRandom(uint key,uint zero,uint reseed,int draws)
    {Key593AC=key;EncodedZero593B0=zero;Reseed=reseed;Draws=draws;}
    internal static Sys4NativeConstructorRandom Prepare(uint milliseconds)
    {
        //413E50: timeGetTime()/100,558356/558368 CRT,4052E0 ROL21.
        var state=milliseconds/100u;var draws=0;
        uint Next(){state=unchecked(state*0x343fdu+0x269ec3u);draws++;return(state>>16)&0x7fffu;}
        uint key;do{key=unchecked((Next()<<16)+Next());}while(key==0);
        uint reseed=0;for(var pair=0;pair<8;pair++)reseed=unchecked(reseed+(Next()<<16)+Next());
        return new Sys4NativeConstructorRandom(key,(key<<21)|(key>>11),reseed,draws);
    }
}
}

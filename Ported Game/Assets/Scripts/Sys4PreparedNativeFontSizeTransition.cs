using System;
namespace Kamidori.Scripting
{
//163D0 -> optional52080 ->52320. Prepared outside gameplay; not a live command owner.
internal sealed class Sys4PreparedNativeFontSizeTransition
{
 private readonly byte[] prepass;
 internal Sys4PreparedNativeFontLayout Layout {get;}
 internal int NativeCallCount {get;}
 private Sys4PreparedNativeFontSizeTransition(byte[] prepass,Sys4PreparedNativeFontLayout layout,int calls){this.prepass=prepass;Layout=layout;NativeCallCount=calls;}
 internal byte ReadPrepassByte(int offset)=>prepass[offset];
 internal static Sys4PreparedNativeFontSizeTransition Prepare(byte[] primary,byte[] rotated,int requestedSize,int sourceB61C,
  float scaleX,float scaleY,int displayAspect,int aspect,int weight,int catalogIndex,int catalogPitch,uint previousReferenceBox,byte[] currentGeometry)
 {
  if(primary==null||primary.Length!=60||rotated==null||rotated.Length!=60||currentGeometry==null||currentGeometry.Length!=20||requestedSize<1||requestedSize>4096||(uint)aspect>2)
   throw new ArgumentException("Explicit bounded preceding font/reference/current geometry required.");
  var p=(byte[])primary.Clone();var r=(byte[])rotated.Clone();var gm=(byte[])currentGeometry.Clone();var calls=0;
  Put(p,0,-requestedSize);Put(r,0,-requestedSize);
  if(aspect==0){Put(p,4,-(requestedSize/2));Put(r,4,-(requestedSize/2));}
  else
  {
   //Native163D0 retains rotated width and calibrates primary against preceding reference state.
   var calibrated=Sys4PreparedNativeGlobalFont.Prepare(p,requestedSize,requestedSize,aspect,displayAspect,weight,catalogIndex,catalogPitch,previousReferenceBox,gm);
   p=calibrated.CopyRecord();gm=calibrated.CopyGeometry();calls+=calibrated.NativeCallCount;
  }
  var prepass=new byte[140];Buffer.BlockCopy(p,0,prepass,0,60);Buffer.BlockCopy(r,0,prepass,60,60);Buffer.BlockCopy(gm,0,prepass,120,20);
  //52320 resets heights again, rebuilds reference, then performs its separate global calibration.
  var layout=Sys4PreparedNativeFontLayout.Prepare(p,r,requestedSize,false,sourceB61C,scaleX,scaleY,displayAspect,aspect,weight,catalogIndex,catalogPitch);calls+=layout.NativeCallCount;
  return new Sys4PreparedNativeFontSizeTransition(prepass,layout,calls);
 }
 private static void Put(byte[] p,int at,int value){var bits=unchecked((uint)value);for(var n=0;n<4;n++)p[at+n]=(byte)(bits>>(8*n));}
}
}

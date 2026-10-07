#nullable enable
using System;
using System.Runtime.CompilerServices;
namespace Kamidori.Scripting
{
internal interface ISys4PreparedDividedSourceSink
{
    void Draw(Sys4PreparedDividedSource.Child child,Sys4NativeSourceRectangle rectangle,float x,float y,float z,uint argb);
}
//431EB0 positive in-grid traversal. Native source/texture/division producer remains required.
internal sealed class Sys4PreparedDividedSource
{
    internal sealed class Child
    {
        internal readonly object Texture;
        internal readonly Sys4NativeSpriteGeometry Geometry;
        internal readonly int ActualWidth,ActualHeight;
        internal Child(object texture,int actualWidth,int actualHeight)
        {Texture=texture??throw new ArgumentNullException(nameof(texture));ActualWidth=actualWidth;ActualHeight=actualHeight;Geometry=new Sys4NativeSpriteGeometry(actualWidth,actualHeight);}
    }
    private readonly Child[] children;
    private readonly int division,columns,rows;
    internal Sys4PreparedDividedSource(int sourceWidth,int sourceHeight,int divisionSize,Child[] actualChildren)
    {
        if(sourceWidth<1||sourceWidth>16777216||sourceHeight<1||sourceHeight>16777216||divisionSize<1||divisionSize>16777216)throw new ArgumentException("Required positive exact24 native source/division facts.");
        division=divisionSize;columns=1+(sourceWidth-1)/division;rows=1+(sourceHeight-1)/division;
        if(actualChildren==null||(long)columns*rows!=actualChildren.Length)throw new ArgumentException("Required row-major prepared actual native children.");
        for(var n=0;n<actualChildren.Length;n++)if(actualChildren[n]==null)throw new ArgumentException("Missing native source child.");
        children=(Child[])actualChildren.Clone();
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float AddInteger(int integer,float value)
    {
        var result=BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)((double)integer+value)));
        var magnitude=unchecked((uint)BitConverter.SingleToInt32Bits(result))&0x7fffffff;
        if(magnitude>=0x7f800000||magnitude!=0&&magnitude<0x800000)throw new NotSupportedException("Native child position outside prepared normal arithmetic domain.");
        return result;
    }
    internal int Draw(Sys4NativeSourceRectangle rectangle,float x,float y,float z,uint argb,ISys4PreparedDividedSourceSink sink)
    {
        if(sink==null)throw new ArgumentNullException(nameof(sink));
        if(rectangle.Left<0||rectangle.Top<0||rectangle.Right<rectangle.Left||rectangle.Bottom<rectangle.Top||
            rectangle.Right>16777216||rectangle.Bottom>16777216||rectangle.Right>(long)columns*division||rectangle.Bottom>(long)rows*division)
            throw new NotSupportedException("Native divided draw requires recovered positive in-grid rectangle.");
        if(rectangle.Left==rectangle.Right||rectangle.Top==rectangle.Bottom)return 0;
        // Input Z is deliberately discarded by native431EB0. Validate only used XY.
        var xb=unchecked((uint)BitConverter.SingleToInt32Bits(x))&0x7fffffff;var yb=unchecked((uint)BitConverter.SingleToInt32Bits(y))&0x7fffffff;
        if(xb>=0x7f800000||yb>=0x7f800000||xb!=0&&xb<0x800000||yb!=0&&yb<0x800000)throw new NotSupportedException("Native divided XY outside prepared arithmetic domain.");
        var firstX=rectangle.Left/division;var firstY=rectangle.Top/division;
        var lastX=rectangle.Right/division+(rectangle.Right%division!=0?1:0);
        var lastY=rectangle.Bottom/division+(rectangle.Bottom%division!=0?1:0);
        var count=0;var currentY=y;
        for(var row=firstY;row<lastY;row++)
        {
            var top=row==firstY?rectangle.Top%division:0;
            var bottom=row==lastY-1&&rectangle.Bottom%division!=0?rectangle.Bottom%division:division;
            var currentX=x;
            for(var column=firstX;column<lastX;column++)
            {
                var left=column==firstX?rectangle.Left%division:0;
                var right=column==lastX-1&&rectangle.Right%division!=0?rectangle.Right%division:division;
                sink.Draw(children[row*columns+column],new Sys4NativeSourceRectangle(left,top,right,bottom),currentX,currentY,0f,argb);
                currentX=AddInteger(right-left,currentX);count++;
            }
            currentY=AddInteger(bottom-top,currentY);
        }
        return count;
    }
}
}

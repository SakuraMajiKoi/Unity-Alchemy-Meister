#nullable enable
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Kamidori.Scripting
{
// Static in-bounds subset of DividedTexture::Draw00431EB0. Division size is
// supplied by the native owner; the PE default256 is not a runtime override.
internal static class Sys4NativeDividedTextureGeometry
{
    internal readonly struct Fragment
    {
        internal int TileIndex { get; }
        internal int TileX { get; }
        internal int TileY { get; }
        // Requested child size from00433670. Actual D3D allocation dimensions
        // must come from the prepared owner's GetLevelDesc, as in0046B020.
        internal int TileWidth { get; }
        internal int TileHeight { get; }
        internal int X { get; }
        internal int Y { get; }
        internal int Width { get; }
        internal int Height { get; }
        // Advance the local draw position before applying the parent's native
        // matrix. Preserve the matrix/anchor; do not rotate around each tile.
        internal int OffsetX { get; }
        internal int OffsetY { get; }
        internal Fragment(int index,int tileX,int tileY,int tileWidth,int tileHeight,
            int x,int y,int width,int height,int offsetX,int offsetY)
        {TileIndex=index;TileX=tileX;TileY=tileY;TileWidth=tileWidth;TileHeight=tileHeight;
            X=x;Y=y;Width=width;Height=height;OffsetX=offsetX;OffsetY=offsetY;}
    }
    internal static IReadOnlyList<Fragment> Split(int sourceWidth,int sourceHeight,
        int divisionSize,int x,int y,int width,int height)
    {
        if(sourceWidth<=0||sourceHeight<=0||divisionSize<=0)
            throw new ArgumentOutOfRangeException(nameof(divisionSize));
        //0047DAC0 clips source rectangles before the divided wrapper. That
        // surrounding position/view contract is intentionally not guessed here.
        if(x<0||y<0||width<0||height<0||(long)x+width>sourceWidth||(long)y+height>sourceHeight)
            throw new InvalidOperationException("Native divided source clipping remains outside this static contract.");
        if(width==0||height==0)return Array.Empty<Fragment>();
        var columns=1+(sourceWidth-1)/divisionSize;
        var right=x+width;var bottom=y+height;
        var fragments=new List<Fragment>();
        for(var tileY=y/divisionSize;tileY<1+(bottom-1)/divisionSize;tileY++)
            for(var tileX=x/divisionSize;tileX<1+(right-1)/divisionSize;tileX++)
            {
                var originX=checked(tileX*divisionSize);var originY=checked(tileY*divisionSize);
                var tileWidth=Math.Min(divisionSize,sourceWidth-originX);
                var tileHeight=Math.Min(divisionSize,sourceHeight-originY);
                var firstX=Math.Max(x,originX);var firstY=Math.Max(y,originY);
                var lastX=Math.Min(right,originX+tileWidth);var lastY=Math.Min(bottom,originY+tileHeight);
                fragments.Add(new Fragment(checked(tileY*columns+tileX),tileX,tileY,tileWidth,tileHeight,
                    firstX-originX,firstY-originY,lastX-firstX,lastY-firstY,firstX-x,firstY-y));
            }
        return new ReadOnlyCollection<Fragment>(fragments);
    }
}
}

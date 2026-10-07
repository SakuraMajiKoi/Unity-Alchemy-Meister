using Kamidori.Runtime;

internal static class SurfaceCopyProof
{
    internal static object Run()
    {
        var cases = 0;
        // Independent sample oracle uses native bottom-up BGR24 and padded rows.
        foreach (var dimensions in new[]{(7,5,4,3),(3,2,7,5),(368,368,304,304)})
        foreach (var inset in new[]{0,1,-1,400,int.MaxValue})
        {
            var (width,height,destinationWidth,destinationHeight) = dimensions;
            var stride = (width*3+3)&~3;
            var bgr = new byte[stride*height];
            var rgba = new byte[width*height*4];
            for (var y=0;y<height;y++) for (var x=0;x<width;x++)
            {
                var p=(y*width+x)*4; var q=(height-y-1)*stride+x*3;
                rgba[p]=(byte)(x*13+y*7); rgba[p+1]=(byte)(y*17+x*3); rgba[p+2]=(byte)(x+y*23);
                rgba[p+3]=3; // Native RGB24 output must be opaque, regardless of decoder alpha.
                bgr[q]=rgba[p+2]; bgr[q+1]=rgba[p+1]; bgr[q+2]=rgba[p];
            }
            var actual=Enumerable.Repeat((byte)91,destinationWidth*destinationHeight*4).ToArray();
            var expected=(byte[])actual.Clone();
            for (var y=0;y<destinationHeight;y++) for(var x=0;x<destinationWidth;x++)
            {
                if(x<Math.Max(0,inset)||y<Math.Max(0,inset)||x>=width||y>=height) continue;
                var p=(y*destinationWidth+x)*4; var q=(height-y-1)*stride+x*3;
                expected[p]=bgr[q+2]; expected[p+1]=bgr[q+1]; expected[p+2]=bgr[q]; expected[p+3]=255;
            }
            Sys4MovieSurfaceCopy.CopyRgb24(rgba,width,height,actual,destinationWidth,destinationHeight,
                inset,inset,destinationWidth,destinationHeight);
            if(!actual.SequenceEqual(expected)) throw new InvalidDataException("Native sample clipping differs.");
            cases++;
        }
        var rejected = false;
        try { Sys4MovieSurfaceCopy.CopyRgb24(new byte[4],1,1,new byte[4],1,1,0,0,2,1); }
        catch (ArgumentOutOfRangeException) { rejected=true; }
        if (!rejected) throw new InvalidDataException("Destination bounds not enforced.");
        return new {status="PASS",cases,destinationBounds="PASS",scope="RGB24-to-RGBA:no-mask:no-scaling:no-VM-integration"};
    }
}

#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace Kamidori.Scripting
{
public sealed partial class Sys4PreparedNativeFont
{
    // One synchronous preparation owner, one exact selected LOGFONTA at a time.
    // Every request still queries metrics/glyphs in order and restores caller DPI.
    // No glyph-result cache, cross-batch provider lifetime or escaped GDI handles.
    internal sealed class QueryBatch936:IDisposable
    {
        private readonly int thread=Thread.CurrentThread.ManagedThreadId;
        private readonly Action? afterSelection;
        private byte[]? selected;
        private IntPtr dc,font,previous;
        private bool disposed,querying;
        internal int Queries936{get;private set;}
        internal int Opened936{get;private set;}
        internal int Reused936{get;private set;}
        internal int Retired936{get;private set;}
        internal int NativeCallCount936{get;private set;}
        internal bool HasOpenEntry936=>dc!=IntPtr.Zero||font!=IntPtr.Zero;
        // Optional exception seam for owned headless cleanup tests only.
        internal QueryBatch936(Action? afterSelection=null){this.afterSelection=afterSelection;}
        private void RequireThread()
        {
            if(Thread.CurrentThread.ManagedThreadId!=thread)throw new InvalidOperationException("Font query batch requires its preparation thread.");
        }
        private void Select(byte[] profile)
        {
            if(selected!=null&&selected.AsSpan().SequenceEqual(profile)){Reused936++;return;}
            Release();
            NativeCallCount936++;dc=CreateICA("DISPLAY",IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
            if(dc==IntPtr.Zero)throw new InvalidOperationException("Native DISPLAY information DC creation failed.");
            NativeCallCount936++;font=CreateFontIndirectA(Sys4GdiFontRequest953.Separate(profile));
            if(font==IntPtr.Zero)throw new InvalidOperationException("Native selected ANSI font creation failed.");
            NativeCallCount936++;previous=SelectObject(dc,font);
            if(previous==IntPtr.Zero||previous==new IntPtr(-1))throw new InvalidOperationException("Native selected ANSI font binding failed.");
            selected=(byte[])profile.Clone();Opened936++;
        }
        private void Release()
        {
            var failed=false;var hadSelection=selected!=null;
            if(previous!=IntPtr.Zero&&previous!=new IntPtr(-1))
            {
                NativeCallCount936++;var restored=SelectObject(dc,previous);
                failed|=restored==IntPtr.Zero||restored==new IntPtr(-1);
            }
            if(font!=IntPtr.Zero){NativeCallCount936++;failed|=!DeleteObject(font);}
            if(dc!=IntPtr.Zero){NativeCallCount936++;failed|=!DeleteDC(dc);}
            dc=font=previous=IntPtr.Zero;selected=null;
            if(hadSelection&&!failed)Retired936++;
            if(failed)throw new InvalidOperationException("Native font query batch cleanup failed; candidate cannot be adopted.");
        }
        internal Sys4PreparedNativeFont Prepare(byte[] profile,uint[] characters,int[] formats)
        {
            RequireThread();if(disposed)throw new ObjectDisposedException(nameof(QueryBatch936));
            if(querying)throw new InvalidOperationException("Font query batch does not admit reentrant work.");
            // Refuse invalid dimensions/arrays before copying, then validate the
            // owned snapshots too; a caller cannot change the admitted request.
            ValidateQuery936(profile,characters,formats);
            var captured=profile==null?null!:(byte[])profile.Clone();
            var codes=characters==null?null!:(uint[])characters.Clone();
            var requests=formats==null?null!:(int[])formats.Clone();
            ValidateQuery936(captured,codes,requests);
            Queries936++;var before=NativeCallCount936;
            var metrics=new byte[56];var prepared=new Dictionary<long,Glyph>();Exception? queryError=null;
            NativeCallCount936++;var dpi=SetThreadDpiAwarenessContext(new IntPtr(-1));
            if(dpi==IntPtr.Zero)throw new InvalidOperationException("Native DPI-unaware GDI preparation context unavailable.");
            querying=true;
            try
            {
                Select(captured);afterSelection?.Invoke();
                NativeCallCount936++;if(!GetTextMetricsA(dc,metrics))throw new InvalidOperationException("Native ANSI font metrics failed.");
                var matrix=new Matrix{M11=0x10000,M22=0x10000};
                foreach(var character in codes)
                foreach(var format in requests)
                {
                    var key=Key(character,format);if(prepared.ContainsKey(key))continue;
                    var gm=new byte[20];NativeCallCount936++;
                    var length=GetGlyphOutlineA(dc,character,(uint)format,gm,0,null!,ref matrix);
                    if(length==uint.MaxValue||(format!=0&&length>16*1024*1024))throw new InvalidOperationException("Native ANSI glyph query failed or exceeded preparation bound.");
                    var bitmap=format==0?Array.Empty<byte>():new byte[length];
                    if(length!=0&&format!=0)
                    {
                        NativeCallCount936++;var actual=GetGlyphOutlineA(dc,character,(uint)format,gm,length,bitmap,ref matrix);
                        if(actual!=length)throw new InvalidOperationException("Native ANSI glyph bitmap query changed size.");
                    }
                    var extentX=0;var extentY=0;
                    if(format==0)
                    {
                        var ansi=new byte[3];var characterLength=character<256?1:2;
                        ansi[0]=(byte)(characterLength==1?character:character>>8);if(characterLength==2)ansi[1]=(byte)character;
                        var extent=new byte[8];NativeCallCount936++;
                        if(!GetTextExtentPoint32A(dc,ansi,ansi[1]==0?1:2,extent))throw new InvalidOperationException("Native ANSI text extent query failed.");
                        extentX=BitConverter.ToInt32(extent,0);extentY=BitConverter.ToInt32(extent,4);
                    }
                    var glyph=new Glyph(format,gm,bitmap,extentX,extentY);
                    if(glyph.Width<0||glyph.Height<0||(bitmap.Length!=0&&checked((long)glyph.Stride*glyph.Height)>bitmap.Length))throw new InvalidOperationException("Native ANSI glyph packet dimensions exceed bitmap.");
                    prepared.Add(key,glyph);
                }
            }
            catch(Exception error)
            {
                queryError=error;
                try{Release();}
                catch(Exception cleanupError){queryError=new AggregateException("Native font query and cleanup failed.",error,cleanupError);}
            }
            finally
            {
                querying=false;NativeCallCount936++;
                if(SetThreadDpiAwarenessContext(dpi)==IntPtr.Zero)
                {
                    var dpiError=new InvalidOperationException("Native GDI preparation could not restore caller DPI context.");
                    try{Release();}
                    catch(Exception cleanupError){queryError=queryError==null?cleanupError:new AggregateException(queryError,cleanupError);}
                    if(queryError!=null)throw new AggregateException("Native font query or cleanup and caller DPI restoration failed.",queryError,dpiError);
                    throw dpiError;
                }
            }
            if(queryError!=null)ExceptionDispatchInfo.Capture(queryError).Throw();
            // Actual calls during this request. Batch retirement is counted on the owner.
            return new Sys4PreparedNativeFont(captured,metrics,prepared,NativeCallCount936-before);
        }
        public void Dispose()
        {
            RequireThread();if(disposed)return;
            if(querying)throw new InvalidOperationException("Font query batch cannot retire during a query.");
            try{Release();}finally{disposed=true;}
        }
    }
}
}

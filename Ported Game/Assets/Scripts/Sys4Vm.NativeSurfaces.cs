#nullable enable
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal bool OwnsNativeSourceTable(Sys4NativeSurfaceGeometryRegistry sources)=>ReferenceEquals(_nativeRangeRenderPass?.NativeRecordRegistry?.Surfaces,sources);
    internal Sys4MovieRecord BindPreparedCanonicalMovie(Sys4NativeSurfaceGeometryRegistry sources,int slot,Sys4NativeSurfaceGeometry geometry,int resourceId)
    {
        if(!OwnsNativeSourceTable(sources)||!sources.SourceSetupAllowed||!sources.IsCurrent(slot,geometry)||geometry.NativeKind418!=0||geometry.Width<=0||geometry.Height<=0)
            throw new System.InvalidOperationException("Prepared movie requires current same-VM canonical ordinary source.");
        return RenderState.MovieState.BindPreparedCanonicalMovie(slot,resourceId,true);
    }
    private bool TryNativeSurfaceGeometryInstruction(Sys4NativeSurfaceGeometryRegistry surfaces,Sys4Instruction instruction,out string? error)
    {
        error=null;
        if(instruction.Opcode==0x23d)
        {
            if(instruction.ArgumentCount!=0){error="Native transient source cleanup expects zero arguments";return false;}
            EntryControlState.SetProgress(1);
            //417E90 walks ascending slots42..999. Movie destruction precedes
            //47B6B0 even when the source's B638 release lock retains its texture.
            for(var id=42;id<Sys4NativeSurfaceGeometryRegistry.SourceCount;id++)
            {
                if(!surfaces.RetireMovieForCommand(id)){error="Native transient movie ownership is not captured";return false;}
                if(!surfaces.ReleaseForCommand(id)){error="Native transient source destructor ownership is not captured";return false;}
            }
            return true;
        }
        if(instruction.Opcode==0x207)
        {
            if(instruction.ArgumentCount!=8){error="Native source copy expects eight arguments";return false;}
            EntryControlState.SetProgress(17);
            var copyLeft=Read(instruction.Argument(2),out error);if(error!=null)return false;
            var copyTop=Read(instruction.Argument(3),out error);if(error!=null)return false;
            var width=Read(instruction.Argument(4),out error);if(error!=null)return false;
            var copyLeftAgain=Read(instruction.Argument(2),out error);if(error!=null)return false;
            var right=unchecked(width+copyLeftAgain);
            var height=Read(instruction.Argument(5),out error);if(error!=null)return false;
            var copyTopAgain=Read(instruction.Argument(3),out error);if(error!=null)return false;
            var bottom=unchecked(height+copyTopAgain);
            var destinationLeft=Read(instruction.Argument(6),out error);if(error!=null)return false;
            var destinationTop=Read(instruction.Argument(7),out error);if(error!=null)return false;
            var destinationLeftAgain=Read(instruction.Argument(6),out error);if(error!=null)return false;
            var widthAgain=Read(instruction.Argument(4),out error);if(error!=null)return false;
            var destinationRight=unchecked(destinationLeftAgain+widthAgain);
            var destinationTopAgain=Read(instruction.Argument(7),out error);if(error!=null)return false;
            var heightAgain=Read(instruction.Argument(5),out error);if(error!=null)return false;
            var destinationBottom=unchecked(destinationTopAgain+heightAgain);
            var destinationId=Read(instruction.Argument(1),out error);if(error!=null)return false;
            var copySourceId=Read(instruction.Argument(0),out error);if(error!=null)return false;
            if(!surfaces.CopyForCommand(copySourceId,destinationId,new Sys4NativeSourceRectangle(copyLeft,copyTop,right,bottom),
                new Sys4NativeSourceRectangle(destinationLeft,destinationTop,destinationRight,destinationBottom)))
            {error="Native source copy physical owner/error policy requires recovery";return false;}
            return true;
        }
        if(instruction.Opcode==0x20b)
        {
            if(instruction.ArgumentCount!=7){error="Native surface fill expects seven arguments";return false;}
            EntryControlState.SetProgress(15);
            var x=Read(instruction.Argument(1),out error);if(error!=null)return false;
            var y=Read(instruction.Argument(2),out error);if(error!=null)return false;
            var width=Read(instruction.Argument(3),out error);if(error!=null)return false;
            var height=Read(instruction.Argument(4),out error);if(error!=null)return false;
            var alpha=Read(instruction.Argument(5),out error);if(error!=null)return false;if(alpha>255)alpha=255;
            var rgb=Read(instruction.Argument(6),out error);if(error!=null)return false;
            var slot=Read(instruction.Argument(0),out error);if(error!=null)return false;
            if(!surfaces.FillForCommand(slot,new Sys4NativeSourceRectangle(x,y,unchecked(x+width),unchecked(y+height)),0xff000000u|(unchecked((uint)rgb)&0xffffffu),alpha))
            {error="Native source fill owner/error policy requires recovery";return false;}
            return true;
        }
        if(instruction.Opcode is 0x1f9 or 0x249)
        {
            if(instruction.ArgumentCount!=3){error="Native source load expects three arguments";return false;}
            EntryControlState.SetProgress(7);
            var movieSlot=Read(instruction.Argument(1),out error);if(error!=null)return false;
            if(!surfaces.RetireMovieForCommand(movieSlot)){error="Native load movie ownership is not captured";return false;}
            var resource=Read(instruction.Argument(0),out error);if(error!=null)return false;
            var image=surfaces.ResolveImageForCommand(resource);
            if(image==null){error="Native prepared archive/source loader is unavailable";return false;}
            MarkNativeResourceOpen952(resource);
            try
            {
                var rawKey=Read(instruction.Argument(2),out error);if(error!=null)return false;
                var packedKey=Sys4NativeImagePreparation701.PackKey(rawKey);
                var repeatedSlot=Read(instruction.Argument(1),out error);if(error!=null)return false;
                if(!surfaces.LoadForCommand(image,repeatedSlot,packedKey,instruction.Opcode==0x249))
                {error="Native image loader failure/error policy requires recovery: resource="+resource+" slot="+repeatedSlot+" key="+rawKey+" divided="+(instruction.Opcode==0x249);return false;}
                return true;
            }
            finally{surfaces.ReleaseResolvedImage(image);} //Owned transport cleanup; native invalid/error paths remain gated.
        }
        if(instruction.Opcode==0x1f8)
        {
            if(instruction.ArgumentCount!=4){error="Native surface creation expects four arguments";return false;}
            EntryControlState.SetProgress(9);
            var movieId=Read(instruction.Argument(0),out error);if(error!=null)return false;
            if(!surfaces.RetireMovieForCommand(movieId)){error="Native creation movie ownership is not captured";return false;}
            var kind=Read(instruction.Argument(3),out error);if(error!=null)return false;
            var height=Read(instruction.Argument(2),out error);if(error!=null)return false;
            var width=Read(instruction.Argument(1),out error);if(error!=null)return false;
            var createdId=Read(instruction.Argument(0),out error);if(error!=null)return false;
            if(!surfaces.CreateForCommand(createdId,width,height,kind)){error="Native prepared source creation/backend error policy requires recovery";return false;}
            return true;
        }
        if(instruction.Opcode==0x1fa)
        {
            if(instruction.ArgumentCount!=1){error="Native surface release expects one argument";return false;}
            EntryControlState.SetProgress(3);
            var movieId=Read(instruction.Argument(0),out error);if(error!=null)return false;
            if(!surfaces.RetireMovieForCommand(movieId)){error="Native movie/source release ownership is not captured";return false;}
            var sourceIdAgain=Read(instruction.Argument(0),out error);if(error!=null)return false;
            if(!surfaces.ReleaseForCommand(sourceIdAgain)){error="Native source lock/destructor ownership is not captured";return false;}
            return true;
        }
        if(instruction.Opcode==0x216)
        {
            if(instruction.ArgumentCount!=2){error="Native resource identity expects two arguments";return false;}
            EntryControlState.SetProgress(5);
            var identitySourceId=Read(instruction.Argument(1),out error);if(error!=null)return false;
            var registry=_nativeRangeRenderPass?.NativeRecordRegistry;
            int identity;
            bool captured=registry!=null&&ReferenceEquals(registry.Surfaces,surfaces)
                ?registry.TryReadSourceIdentity945(identitySourceId,out identity):surfaces.TryReadResourceIdentity(identitySourceId,out identity);
            if(!captured){error="Native reload resource identity is not captured for source="+identitySourceId;return false;}
            return TryWrite(instruction.Argument(0),identity,ref error);
        }
        var query=instruction.Opcode==0x208;var count=query?3:5;
        if(instruction.ArgumentCount!=count){error=$"Native surface geometry expects {count} arguments";return false;}
        EntryControlState.SetProgress(1+2*count);
        if(query)
        {
            var id=Read(instruction.Argument(0),out error);if(error!=null)return false;
            if((uint)id>=Sys4NativeSurfaceGeometryRegistry.SourceCount){error="Native surface metrics error policy requires separate recovery";return false;}
            if(!surfaces.TryReadMetrics(id,out var width,out var height)){error="Uninitialized native source metrics remain unknown";return false;}
            return TryWrite(instruction.Argument(1),width,ref error)&&TryWrite(instruction.Argument(2),height,ref error);
        }
        var left=Read(instruction.Argument(1),out error);if(error!=null)return false;
        var top=Read(instruction.Argument(2),out error);if(error!=null)return false;
        var widthArg=Read(instruction.Argument(3),out error);if(error!=null)return false;
        var leftAgain=Read(instruction.Argument(1),out error);if(error!=null)return false;
        var heightArg=Read(instruction.Argument(4),out error);if(error!=null)return false;
        var topAgain=Read(instruction.Argument(2),out error);if(error!=null)return false;
        var sourceId=Read(instruction.Argument(0),out error);if(error!=null)return false;
        if(!surfaces.WriteBoundsExisting(sourceId,new Sys4NativeSourceRectangle(left,top,unchecked(leftAgain+widthArg),unchecked(topAgain+heightArg))))
        {error="Native surface bounds error policy requires existing captured source";return false;}
        return true;
    }
}
}

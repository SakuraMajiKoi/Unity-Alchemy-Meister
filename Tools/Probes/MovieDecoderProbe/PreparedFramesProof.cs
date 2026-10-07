using System.Security.Cryptography;
using Kamidori.Runtime;

static class PreparedFramesProof
{
    public static object Run(byte[] source,int resource,int surface,int width,int height,string firstHash)
    {
        string Hash(byte[] data)=>Convert.ToHexString(SHA256.HashData(data));
        Sys4PreparedMovieFrames.Identity Key(string location="fixture",long generation=1,int? w=null) =>
            new(location,Hash(source),resource,surface,generation,w??width,height);
        const int frameBudget=32;const long pixelBudget=16*1024*1024;
        var sourceCopy=(byte[])source.Clone();
        var task=Sys4PreparedMovieFrames.PrepareAsync(Key(),sourceCopy,CancellationToken.None,frameBudget,pixelBudget);
        sourceCopy[0]^=255; // Queued native reader must hold the immutable snapshot.
        var prepared=task.GetAwaiter().GetResult();
        if(prepared.FrameCount!=22 || !prepared.Matches(Key()))throw new InvalidOperationException("Prepared sequence/identity differs.");
        foreach(var changed in new[]{Key("override"),Key(generation:2),Key(w:width-1)})
            if(prepared.Matches(changed))throw new InvalidOperationException("Stale source/surface accepted.");
        var pixels=new byte[prepared.PixelByteCount];prepared.CopyPixels(Key(),0,pixels);
        if(Hash(pixels)!=firstHash)throw new InvalidOperationException("Prepared first-frame oracle differs.");
        pixels[0]^=255;prepared.CopyPixels(Key(),0,pixels);
        if(Hash(pixels)!=firstHash)throw new InvalidOperationException("Caller mutated retained pixels.");
        bool staleCopyRejected=false;
        try{prepared.CopyPixels(Key(generation:2),0,pixels);}catch(InvalidOperationException){staleCopyRejected=true;}
        if(!staleCopyRejected)throw new InvalidOperationException("Stale owner could publish pixels.");
        long previous=-1;
        for(var frame=0;frame<prepared.FrameCount;frame++){
            var pts=prepared.DecoderTimestampMilliseconds(frame);
            if(pts<previous)throw new InvalidOperationException("Prepared timestamps reverse.");previous=pts;
        }
        using var cancelled=new CancellationTokenSource();cancelled.Cancel();
        bool cancelRejected=false,budgetRejected=false,payloadRejected=false;
        try{Sys4PreparedMovieFrames.PrepareAsync(Key(),source,cancelled.Token,frameBudget,pixelBudget).GetAwaiter().GetResult();}
        catch(OperationCanceledException){cancelRejected=true;}
        try{Sys4PreparedMovieFrames.PrepareAsync(Key(),source,CancellationToken.None,1,pixelBudget).GetAwaiter().GetResult();}
        catch(InvalidOperationException){budgetRejected=true;}
        var corrupt=(byte[])source.Clone();corrupt[0]^=255;
        try{Sys4PreparedMovieFrames.PrepareAsync(Key(),corrupt,CancellationToken.None,frameBudget,pixelBudget).GetAwaiter().GetResult();}
        catch(InvalidOperationException){payloadRejected=true;}
        if(!cancelRejected||!budgetRejected||!payloadRejected)throw new InvalidOperationException("Prepared failure boundary missing.");
        return new{status="PASS",frames=prepared.FrameCount,immutableSource=true,immutablePixels=true,staleIdentityRejected=true,
            cancelRejected,budgetRejected,payloadRejected,staleCopyRejected,scope="pure-preparation:no-native-clock:no-audio:no-VM-entry"};
    }
}

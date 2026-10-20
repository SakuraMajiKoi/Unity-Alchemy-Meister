using System.Text.Json;
using Kamidori.Runtime;

internal static class CanonicalFramePublication557Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("FramePublication557: "+name);}
        void Reject(Action action,string name){var rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}Check(rejected,name);}
        var captures=0;var publications=0;var source=new byte[2*3*4];var visible=new byte[source.Length];
        for(var i=0;i<source.Length;i++)source[i]=(byte)(i+1);
        byte[]? buffer=null;
        var owner=new Sys4CanonicalFramePublication(2,3,bytes=>{captures++;buffer??=bytes;Check(ReferenceEquals(buffer,bytes),"capture buffer reused");source.CopyTo(bytes,0);},bytes=>{publications++;bytes.CopyTo(visible,0);});
        Check(owner.PublishedFrames==0&&captures==0&&publications==0,"construction does not capture or publish");
        Reject(owner.Presented,"cannot publish without a capture");
        owner.BeforePresent();Check(owner.PublishedFrames==0&&publications==0&&visible.All(b=>b==0),"capture alone never exposes pending bytes");
        Reject(owner.BeforePresent,"uncommitted capture is not overwritten");
        owner.Presented();Check(owner.PublishedFrames==1&&publications==1&&visible.SequenceEqual(source),"successful present commits exactly the staged frame");
        Reject(owner.Presented,"cannot publish twice");
        source[0]=100;owner.BeforePresent();Check(visible[0]==1&&owner.PublishedFrames==1,"old visible frame retained until next success");
        owner.Presented();Check(visible[0]==100&&owner.PublishedFrames==2&&captures==2,"second complete frame committed");
        owner.Dispose();var disposed=false;try{owner.BeforePresent();}catch(ObjectDisposedException){disposed=true;}Check(disposed,"retired publication cannot read borrowed device");
        var failedCapture=new Sys4CanonicalFramePublication(1,1,_=>throw new IOException("supplied capture failure"),_=>throw new Exception("must not publish"));
        var captureFailed=false;try{failedCapture.BeforePresent();}catch(IOException){captureFailed=true;}Check(captureFailed,"capture failure propagates");
        Reject(failedCapture.BeforePresent,"failed capture is not retried implicitly");Reject(failedCapture.Presented,"failed capture cannot publish");Check(failedCapture.PublishedFrames==0,"capture failure never accepted");failedCapture.Dispose();
        var failedUpload=new Sys4CanonicalFramePublication(1,1,_=>{},_=>throw new IOException("supplied upload failure"));failedUpload.BeforePresent();
        var uploadFailed=false;try{failedUpload.Presented();}catch(IOException){uploadFailed=true;}Check(uploadFailed,"upload failure propagates");
        Check(failedUpload.PublishedFrames==0,"failed upload not counted");Reject(failedUpload.BeforePresent,"failed upload stops future captures");failedUpload.Dispose();
        var noNativePresent=new Sys4CanonicalFramePublication(1,1,_=>{},_=>throw new Exception("failed native Present must not publish"));noNativePresent.BeforePresent();
        Check(noNativePresent.PublishedFrames==0,"missing success callback represents failed native Present");Reject(noNativePresent.BeforePresent,"failed native Present requires owner retirement");noNativePresent.Dispose();
        File.WriteAllText(Path.Combine(output,"canonical-frame-publication557.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Pure staged capture/success-only publication, reused buffer, no duplicate/stale commit, supplied capture/upload/native-Present failure and retirement. Not Unity GPU/frame/performance or native acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} canonical frame publication checks");
    }
}

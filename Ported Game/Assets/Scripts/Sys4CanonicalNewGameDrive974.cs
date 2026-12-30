#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// The New Game part of --canonical-drive972=newgame with --canonical-native-save956-test=new:<slot>, only in the guarded startup test: it
// stages input for the same guards as a player's. Sys4CanonicalDrive972 takes over in the session that the load makes.
internal static partial class Sys4CanonicalFieldDevelopment
{
    private static CanonicalNewGame974? newGame974;private static Sys4CanonicalDriveFrames964? newGameFrames974;private static string newGamePart974="";
    // After the ready Title of the guarded test. False: another test.
    private static bool DriveNewGame974(Sys4CanonicalUnityView view,Sys4VmTrace t)
    {
        if(request956?.Test!=Sys4DevelopmentSaves956.Test.New)return false;
        if(newGame974==null)
        {
            if(Sys4CanonicalDrive972.Read(Environment.GetCommandLineArgs())!=Sys4CanonicalDrive972.Route.NewGame||reportDirectory.Length==0||engineResets!=0)throw new InvalidOperationException("The save test new:<slot> needs --canonical-drive972=newgame and a report directory.");
            CanonicalInputTimes963.Title(); // The time of the ready Title; here no CanonicalTitleLoad736 takes it.
            newGame974=new CanonicalNewGame974(client,device,snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,request956.Slot,
                slot=>Saves956.ReadSlot(slot) is {} file?BitConverter.ToString(Sys4Sha256Bytes961.Hash(file)).Replace("-","").ToLowerInvariant():"",message=>UnityEngine.Debug.Log(message));
        }
        if(newGame974.Part!=newGamePart974){newGameFrames974?.Finish();newGamePart974=newGame974.Part;newGameFrames974=new Sys4CanonicalDriveFrames964(reportDirectory,"974-"+newGamePart974);}
        newGameFrames974!.Observe(view,client.Prepared.Core.Vm,t);newGame974.Step(t);return true;
    }
    // The last update of the New Game; it built the session that replaces it.
    private static void LeaveNewGame974(Sys4CanonicalUnityView view)
    {
        if(newGame974==null)return;
        newGameFrames974!.Finish();newGame974.Dispose();newGame974=null;
        UnityEngine.Debug.Log("CANONICAL_DRIVE974_LEAVING loadUpdateMs="+Sys4CanonicalDrive964.Ms(view.LastUpdateMilliseconds)+" fromNewGame=True");
    }
}
}
#endif

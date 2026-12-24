#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using Kamidori.Scripting;
using UnityEngine;
namespace Kamidori.Runtime
{
// Player test of the stop notice (964): raises one fault in the next pass, draws
// the last frame and the notice into its own texture, presses the notice's button
// with GUI events of this process only, and counts what Unity logged until the
// game closes. The button must close the game; this test never does on success.
// The test window is hidden, and Unity then draws no frame and calls no OnGUI. The
// test therefore calls the unchanged OnGUI methods in a GUI container of its own,
// as UI Toolkit does for an OnGUI handler (GUIUtility.BeginContainer, internal).
internal sealed class Sys4CanonicalStopTest964:MonoBehaviour
{
    private const int NoticeFrames=600,PressFrames=300; // Bounds of a broken notice.
    private string report="";private int exceptions,notices;private bool pressed;
    internal static void Arm(string report,Sys4Vm vm)
    {
        var owner=new GameObject("Stop test 964");DontDestroyOnLoad(owner);var test=owner.AddComponent<Sys4CanonicalStopTest964>();test.report=report;
        Application.logMessageReceived+=test.Logged;Application.quitting+=test.Quitting;test.StartCoroutine(test.Watch());
        void Raise(Sys4Script source,Sys4Instruction i){vm.ManagedInstruction-=Raise;throw new InvalidOperationException(Sys4CanonicalDrive964.Fault);}
        vm.ManagedInstruction+=Raise;Debug.Log("CANONICAL_DRIVE964_ARMED");
    }
    private void Logged(string text,string stack,LogType type)
    {if(type==LogType.Exception)exceptions++;else if(text.StartsWith("CANONICAL_STOP964 place=",StringComparison.Ordinal))notices++;}
    private IEnumerator Watch()
    {
        int n=0;while(!Sys4SessionStopView964.IsOpen){if(++n>NoticeFrames){Fail("no notice");yield break;}yield return null;}
        yield return null;var target=RenderTexture.GetTemporary(Screen.width,Screen.height,0,RenderTextureFormat.ARGB32);var prior=RenderTexture.active;
        RenderTexture.active=target;GL.Clear(true,true,Color.black);Gui(EventType.Repaint);
        var picture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGBA32,false);picture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);picture.Apply();
        RenderTexture.active=prior;RenderTexture.ReleaseTemporary(target);
        var bytes=picture.EncodeToPNG();File.WriteAllBytes(Path.Combine(report,"stop964.png"),bytes);Destroy(picture);
        using(var sha=System.Security.Cryptography.SHA256.Create())Debug.Log("CANONICAL_DRIVE964_NOTICE width="+Screen.width+" height="+Screen.height+" sha256="+BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant());
        // Unity may move the mouse position of an event when a clip opens; which clip keeps it is not documented. The log names the one that worked.
        for(int way=0;way<3;way++)
        {
            yield return null;bool taken=Gui(EventType.MouseDown,way)==EventType.Used;pressed=taken;if(taken)Gui(EventType.MouseUp,way);else continue;
            for(n=0;n<PressFrames;n++)yield return null;
        }
        Fail("the button did not close the game");
    }
    private const BindingFlags Any=BindingFlags.Static|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;private object? state;
    private static object? Call(Type type,string name,object? on,params object[] values)
    {
        foreach(var m in type.GetMethods(Any))if(m.Name==name&&m.GetParameters().Length==values.Length)return m.Invoke(on,values);
        throw new MissingMethodException(type.Name,name);
    }
    // way: 0 window clip, 1 no clip, 2 parent clip as UI Toolkit. Returns what became of the event; Used = a control took it.
    private EventType Gui(EventType type,int way=0)
    {
        var utility=typeof(GUIUtility);var clip=utility.Assembly.GetType("UnityEngine.GUIClip",true)!;state??=Activator.CreateInstance(utility.Assembly.GetType("UnityEngine.ObjectGUIState",true)!,true);
        var old=Event.current;GL.PushMatrix();GL.LoadPixelMatrix(0,Screen.width,Screen.height,0);Call(utility,"BeginContainer",null,state!);
        try
        {
            Event.current=new Event{type=type,button=0,clickCount=1,mousePosition=Sys4SessionStopView964.ButtonArea.center};Call(utility,"ResetGlobalState",null);GUI.enabled=true;
            var full=new Rect(0,0,Screen.width,Screen.height);if(way==0)Call(clip,"Internal_Push",null,full,Vector2.zero,Vector2.zero,false);else if(way==2)Call(clip,"Internal_PushParentClip",null,Matrix4x4.identity,full);
            var moved=Event.current.mousePosition;if(type!=EventType.Repaint)Event.current.mousePosition=Sys4SessionStopView964.ButtonArea.center;var seen=Event.current.type;
            foreach(var view in FindObjectsByType<Sys4CanonicalUnityView>(FindObjectsInactive.Exclude))if(view.isActiveAndEnabled)Call(typeof(Sys4CanonicalUnityView),"OnGUI",view);
            Call(typeof(Sys4SessionStopView964),"OnGUI",FindAnyObjectByType<Sys4SessionStopView964>());
            if(way==0)Call(clip,"Internal_Pop",null);else if(way==2)Call(clip,"Internal_PopParentClip",null);
            Debug.Log("CANONICAL_DRIVE964_GUI event="+type+" way="+way+" seen="+seen+" mouseAfterClip="+moved+" button="+Sys4SessionStopView964.ButtonArea+" after="+Event.current.type+" hot="+(GUIUtility.hotControl!=0));return Event.current.type;
        }
        finally{Call(utility,"EndContainer",null);if(old!=null)Event.current=old;GL.PopMatrix();}
    }
    private void Fail(string why){pressed=false;Debug.Log("CANONICAL_DRIVE964_STOP_FAILED "+why+" exceptions="+exceptions+" notices="+notices);Application.Quit(3);}
    private void Quitting(){Debug.Log("CANONICAL_DRIVE964_STOP_COMPLETE closedByButton="+pressed+" exceptions="+exceptions+" notices="+notices);}
    private void OnDestroy(){Application.logMessageReceived-=Logged;Application.quitting-=Quitting;}
}
}
#endif

#if UNITY_5_3_OR_NEWER
#nullable enable
using UnityEngine;
namespace Kamidori.Runtime
{
// Draws Sys4SessionStop964 over the last picture, in the game's own window. An
// own object: a failed handover disables or removes the view of the session.
internal sealed class Sys4SessionStopView964:MonoBehaviour
{
    private static Sys4SessionStopView964? open;
    private Sys4SessionStop964? stop;private Font? font;private Texture2D? face;
    internal static bool IsOpen=>open!=null;
    internal static Rect ButtonArea{get;private set;} // For the player test.
    // The first stop is the cause; a later one does not replace it.
    internal static void Show(Sys4SessionStop964 stop)
    {
        Debug.Log(stop.Marker+" noticeShown="+(open==null));if(open!=null)return;
        var owner=new GameObject("Session stop 964");DontDestroyOnLoad(owner);open=owner.AddComponent<Sys4SessionStopView964>();open.stop=stop;
        Cursor.visible=true;Cursor.SetCursor(null,Vector2.zero,CursorMode.Auto);
    }
    private void OnGUI()
    {
        if(stop==null)return;
        var color=GUI.color;
        try
        {
            GUI.depth=-1001;GUI.color=Color.white; // In front of the picture and of a save notice (959).
            int size=Mathf.Max(13,Screen.height/42);
            if(font==null)font=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Yu Gothic UI","Arial"},size);
            if(face==null){face=new Texture2D(1,1);face.SetPixel(0,0,Color.white);face.Apply();}
            GUIStyle Style(FontStyle weight,Color ink){var s=new GUIStyle(GUI.skin.label){font=font,fontSize=size,fontStyle=weight,wordWrap=true,alignment=TextAnchor.UpperLeft};s.normal.textColor=ink;return s;}
            void Fill(Rect area,Color ink){GUI.color=ink;GUI.DrawTexture(area,face,ScaleMode.StretchToFill);GUI.color=Color.white;}
            var title=Style(FontStyle.Bold,Color.white);var body=Style(FontStyle.Normal,Color.black);var code=Style(FontStyle.Italic,new Color(0.3f,0.3f,0.3f));
            float pad=size,width=Mathf.Min(Screen.width-2*pad,size*38),inner=width-2*pad,head=title.CalcHeight(new GUIContent(Sys4SessionStop964.Caption),inner)+pad*0.6f,bar=size*2.2f;
            float text=body.CalcHeight(new GUIContent(Sys4SessionStop964.Body),inner),extra=code.CalcHeight(new GUIContent(stop.Code),inner);
            float height=head+text+extra+bar+4*pad,x=(Screen.width-width)/2,y=Mathf.Max(0,(Screen.height-height)/2);
            Fill(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,0.45f));Fill(new Rect(x,y,width,height),new Color(0.94f,0.94f,0.94f));Fill(new Rect(x,y,width,head),new Color(0.6f,0.1f,0.1f));
            GUI.Label(new Rect(x+pad,y+pad*0.3f,inner,head),Sys4SessionStop964.Caption,title);
            GUI.Label(new Rect(x+pad,y+head+pad,inner,text),Sys4SessionStop964.Body,body);
            GUI.Label(new Rect(x+pad,y+head+2*pad+text,inner,extra),stop.Code,code);
            // Mouse only: a key that the player still holds must not close the game.
            var button=new GUIStyle(GUI.skin.button){font=font,fontSize=size};float bw=size*10;
            ButtonArea=new Rect(x+width-bw-pad,y+height-bar-pad*0.6f,bw,bar);if(GUI.Button(ButtonArea,"Close the game",button))Application.Quit();
        }
        finally{GUI.color=color;}
    }
    private void OnDestroy(){if(open==this)open=null;if(face!=null)Destroy(face);if(font!=null)Destroy(font);}
}
}
#endif

#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using UnityEngine;
namespace Kamidori.Runtime
{
// Shows one save notice over the game picture, in the game's own window. The
// original opens a system message box here; the port draws it, so nothing takes
// the focus. The held 19E waits for the answer, as the native call does.
internal sealed class Sys4SaveNoticeView959:MonoBehaviour
{
    private Sys4SaveNotice959? notice;private bool answered;private Font? font;private Texture2D? face;
    // Returns the question whether the player has answered.
    internal static Func<bool> Show(Sys4SaveNotice959 notice)
    {
        var owner=new GameObject("Save notice 959");DontDestroyOnLoad(owner);var view=owner.AddComponent<Sys4SaveNoticeView959>();view.notice=notice;
        return()=>view.answered;
    }
    private void OnGUI()
    {
        if(notice==null||answered)return;
        var color=GUI.color;
        try
        {
            GUI.depth=-1000;GUI.color=Color.white; // In front of the game picture. Unity reads it after this method and resets it before the next one: not restored.
            int size=Mathf.Max(13,Screen.height/42);
            if(font==null)font=Font.CreateDynamicFontFromOSFont(new[]{"Yu Gothic UI","Meiryo UI","MS UI Gothic","Segoe UI","Arial"},size);
            if(face==null){face=new Texture2D(1,1);face.SetPixel(0,0,Color.white);face.Apply();}
            GUIStyle Style(int points,FontStyle weight,Color ink){var s=new GUIStyle(GUI.skin.label){font=font,fontSize=points,fontStyle=weight,wordWrap=true,alignment=TextAnchor.UpperLeft};s.normal.textColor=ink;return s;}
            void Fill(Rect area,Color ink){GUI.color=ink;GUI.DrawTexture(area,face,ScaleMode.StretchToFill);GUI.color=Color.white;}
            var title=Style(size,FontStyle.Bold,Color.white);var body=Style(size,FontStyle.Normal,Color.black);var note=Style(size,FontStyle.Italic,new Color(0.3f,0.3f,0.3f));
            float pad=size,width=Mathf.Min(Screen.width-2*pad,size*38),inner=width-2*pad,head=title.CalcHeight(new GUIContent(notice.Caption),inner)+pad*0.6f,bar=size*2.2f;
            float text=body.CalcHeight(new GUIContent(notice.Body),inner),extra=notice.Note.Length==0?0:note.CalcHeight(new GUIContent(notice.Note),inner)+pad;
            float height=head+text+extra+bar+3*pad,x=(Screen.width-width)/2,y=Mathf.Max(0,(Screen.height-height)/2);
            Fill(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,0.45f));Fill(new Rect(x,y,width,height),new Color(0.94f,0.94f,0.94f));Fill(new Rect(x,y,width,head),new Color(0.6f,0.1f,0.1f));
            GUI.Label(new Rect(x+pad,y+pad*0.3f,inner,head),notice.Caption,title);GUI.Label(new Rect(x+pad,y+head+pad,inner,text),notice.Body,body);
            if(extra>0)GUI.Label(new Rect(x+pad,y+head+2*pad+text,inner,extra),notice.Note,note);
            var button=new GUIStyle(GUI.skin.button){font=font,fontSize=size};float bw=size*6,by=y+height-bar-pad*0.6f;
            var key=Event.current;bool enter=key.type==EventType.KeyDown&&(key.keyCode==KeyCode.Return||key.keyCode==KeyCode.KeypadEnter);
            if(notice.Native) // MB_YESNO; the original ignores which one.
            {
                if(GUI.Button(new Rect(x+width-2*bw-2*pad,by,bw,bar),"Yes",button)||GUI.Button(new Rect(x+width-bw-pad,by,bw,bar),"No",button)||enter)answered=true;
            }
            else if(GUI.Button(new Rect(x+width-bw-pad,by,bw,bar),"OK",button)||enter)answered=true;
        }
        finally{GUI.color=color;}
        if(answered)Destroy(gameObject);
    }
    // Also when the game closes: a removed notice never holds the script.
    private void OnDestroy(){answered=true;if(face!=null)Destroy(face);if(font!=null)Destroy(font);}
}
}
#endif

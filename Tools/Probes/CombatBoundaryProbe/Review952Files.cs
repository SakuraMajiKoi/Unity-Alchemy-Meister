using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;
using Origin=Kamidori.Scripting.Sys4NativeSharedOrigin952;
// Independent review of 949/952. Own folders only; hashes, names and states only.
internal static partial class NativeSaveStore949Tests
{
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]private static extern bool CreateHardLinkW(string link,string existing,IntPtr security);
    internal static void Review(string root,string output,string part)
    {
        output=Path.GetFullPath(output);TitleAssetResolver.WorkspaceRoot=Path.Combine(output,"StandInWorkspace");
        var admission=Admission(root,output);int checks=0,failures=0,serial=0;void Check(bool ok,string id){checks++;if(!ok){failures++;Console.WriteLine("FAIL "+id);}else if(!id.StartsWith("~"))Console.WriteLine("PASS "+id);}
        string[] shared=Enumerable.Range(0,7).Select(n=>Sha(ExpectedShared(root,n))).ToArray(),text=Enumerable.Range(0,7).Select(n=>Sha(ExpectedText(root,n))).ToArray();
        string H(string folder,string name){string p=Path.Combine(folder,name);return File.Exists(p)?Sha(Read(p)):"-";}
        string N(string[] list,string sha)=>sha=="-"?"-":Array.IndexOf(list,sha) is >=0 and var n?n.ToString():"?";
        string Show(string f)=>"SAVE.DAT="+N(shared,H(f,"SAVE.DAT"))+" SAVE.BAK="+N(shared,H(f,"SAVE.BAK"))+" RT.DAT="+N(text,H(f,"RT.DAT"))+" RT.BAK="+N(text,H(f,"RT.BAK"))+" slot2="+File.Exists(Path.Combine(f,"SAVE02.DAT"))+" left="+Directory.GetFiles(f).Count(p=>p.Contains("952"));
        void Clone(string from,string to){Directory.CreateDirectory(to);foreach(string p in Directory.GetFiles(from)){string n=Path.Combine(to,Path.GetFileName(p));File.WriteAllBytes(n,n.EndsWith("owner949")?"KMDEVSLOTS949-1"u8.ToArray():Read(p));}}
        // Seed: two complete saves, states 0 and 1.
        string seed=Path.Combine(output,"Seed");{var s=Store.OpenIsolatedTest(true,seed);var origin=Origin.AtStart(null,null);for(int n=0;n<2;n++){s.Submit(Request952(root,admission,n,n,origin));var r=Wait(s);Check(r.State==Store.State.Saved,"seed "+n+" "+r.State+" "+r.Error);origin=Origin.AfterSave(r.SharedSha256,r.ReadTextSha256);}s.Close(1000);}
        var old=new[]{"SAVE00.DAT","SAVE00.STH","SAVE01.DAT","SAVE01.STH"}.ToDictionary(n=>n,n=>H(seed,n));
        string Copy(string name){string to=Path.Combine(output,"Work",name+"-"+serial++);Clone(seed,to);return to;}
        bool Old(string f)=>old.All(p=>H(f,p.Key)==p.Value);
        bool Whole(string f)=>Old(f)&&N(shared,H(f,"SAVE.DAT")) is "1" or "2"&&N(text,H(f,"RT.DAT")) is "1" or "2";
        (Store.Outcome,string) Save(string f,Action<Store.Step,string>? observe,int slot=2,int state=2,bool recover=true)
        {
            var s=Store.OpenIsolatedTest(true,f,observe);s.Submit(Request952(root,admission,slot,state,OnDisk(f)));var r=Wait(s);string rec="";
            if(recover)try{rec=string.Join(",",s.Recover().Select(a=>a.Action));}catch(Exception e){rec="THROWS "+e.GetType().Name+": "+e.Message.Replace(f,"<root>");}
            s.Close(1000);return (r,rec);
        }
        string Recover(string f){var s=Store.OpenIsolatedTest(true,f);try{return string.Join(",",s.Recover().Select(a=>a.Action));}catch(Exception e)when(e is IOException or UnauthorizedAccessException){return "THROWS "+e.GetType().Name;}finally{s.Close(1000);}}
        string R(Store.Outcome r)=>r.State+"/"+r.Visibility+"/"+r.Reason;

        if(part=="foreign")
        {
            // Another program replaces a shared file after the worker compared it and before the commit.
            foreach(var (name,bytes,list) in new[]{("SAVE.DAT",ExpectedShared(root,5),shared),("RT.DAT",ExpectedText(root,5),text),("SAVE.BAK",ExpectedShared(root,5),shared)})
            {
                string f=Copy("Foreign");bool armed=true;var (r,rec)=Save(f,(s,p)=>{if(armed&&Label(s,p)=="ReadBackVerified@SAVE02.DAT.partial952"){armed=false;File.WriteAllBytes(Path.Combine(f,name),bytes);}});
                string sha=Sha(bytes);bool kept=Directory.GetFiles(f).Any(p=>Sha(Read(p))==sha);
                Console.WriteLine("NOTE foreign "+name+": "+R(r)+" recovery="+rec+" "+Show(f)+" foreignBytesKept="+kept);Check(!armed&&(name.EndsWith("BAK")||kept),"a newer valid "+name+" of another program survives a running save");
            }
            // Targets that no rename can replace, present before the save begins.
            foreach(var (id,make,clear) in new(string,Action<string>,Action<string>)[]{
                ("RT.DAT read-only",f=>File.SetAttributes(Path.Combine(f,"RT.DAT"),FileAttributes.ReadOnly),f=>File.SetAttributes(Path.Combine(f,"RT.DAT"),FileAttributes.Normal)),
                ("RT.BAK read-only",f=>File.SetAttributes(Path.Combine(f,"RT.BAK"),FileAttributes.ReadOnly),f=>File.SetAttributes(Path.Combine(f,"RT.BAK"),FileAttributes.Normal)),
                ("SAVE.DAT read-only",f=>File.SetAttributes(Path.Combine(f,"SAVE.DAT"),FileAttributes.ReadOnly),f=>File.SetAttributes(Path.Combine(f,"SAVE.DAT"),FileAttributes.Normal)),
                ("RT.BAK is a folder",f=>{File.Delete(Path.Combine(f,"RT.BAK"));Directory.CreateDirectory(Path.Combine(f,"RT.BAK"));},f=>Directory.Delete(Path.Combine(f,"RT.BAK")))})
            {
                string f=Copy("Blocked");make(f);var (r,rec)=Save(f,null);Console.WriteLine("NOTE "+id+": "+R(r)+" recovery="+rec+" "+Show(f));
                Check(Whole(f)&&r.State!=Store.State.Saved,id+": nothing lost and not reported as saved");
                Check(r.State is Store.State.Failed or Store.State.Refused,id+": refused before the commit instead of half published");
                Check(!rec.StartsWith("THROWS"),id+": Recover reports instead of throwing");
                clear(f);string again=Recover(f);var (n,_)=Save(f,null,File.Exists(Path.Combine(f,"SAVE02.DAT"))?3:2,2);Check(Whole(f)&&n.State==Store.State.Saved,id+": usable after the obstacle is gone: recovery="+again+" next="+R(n)+" "+Show(f));
            }
            // Hard links to files outside: replacing a name must not write through it.
            {
                string f=Copy("Hard"),outside=Path.Combine(output,"Outside");Directory.CreateDirectory(outside);var before=new Dictionary<string,string>();
                foreach(string n in new[]{"SAVE.DAT","SAVE.BAK","RT.DAT","RT.BAK"}){string o=Path.Combine(outside,n);File.WriteAllBytes(o,Read(Path.Combine(f,n)));File.Delete(Path.Combine(f,n));if(!CreateHardLinkW(Path.Combine(f,n),o,IntPtr.Zero))throw new IOException("link");before[n]=H(outside,n);}
                var (r,_)=Save(f,null);Check(r.State==Store.State.Saved&&before.All(p=>H(outside,p.Key)==p.Value),"hard-linked outside files keep their bytes: "+R(r));
            }
            // Roots.
            foreach(string bad in new[]{Path.Combine(output,"Original Save Games","x"),Path.Combine(output,"NativeImport710","x"),Path.Combine(output,"Eushully","SAVE"),Path.Combine(output,"Original Game.copy"),Path.Combine(output,"original translated game"),@"\\localhost\c$\x"})
            {bool refused=false;try{Store.OpenIsolatedTest(true,bad).Close(0);}catch(Exception e)when(e is IOException or ArgumentException){refused=true;}Check(refused&&!Directory.Exists(bad),"root refused: "+bad.Replace(output,"<out>").Replace(root.Replace('/','\\'),"<ws>"));}
            {string stand=Path.Combine(output,"Elsewhere","Ported Game","Saves","x");bool refused=false;try{Store.OpenIsolatedTest(true,stand).Close(0);}catch(IOException){refused=true;}Check(refused,"a Ported Game folder outside the redirected workspace is refused by name");}
            {string stand=Path.Combine(output,"StandIn","Doc","Readable_BIN_Files","new");bool refused=false;try{Store.OpenIsolatedTest(true,stand).Close(0);}catch(IOException){refused=true;}Check(refused,"a folder named Readable_BIN_Files is refused like the other reference folders");}
            {
                string real=Copy("Real"),link=Path.Combine(output,"Work","Junction");System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe",$"/c mklink /J \"{link}\" \"{real}\""){UseShellExecute=false,CreateNoWindow=true})!.WaitForExit();
                bool refused=false;try{Store.OpenIsolatedTest(true,link).Close(0);}catch(IOException){refused=true;}Check(Directory.Exists(link)&&refused,"junction root refused");
                refused=false;try{Store.OpenIsolatedTest(true,Path.Combine(link,"below")).Close(0);}catch(IOException){refused=true;}Check(refused&&!Directory.Exists(Path.Combine(real,"below")),"folder below a junction refused");Directory.Delete(link);
                var one=Store.OpenIsolatedTest(true,real);refused=false;try{Store.OpenIsolatedTest(true,real).Close(0);}catch(IOException){refused=true;}Check(refused,"second writer on one folder refused");one.Close(100);
            }
        }
        else
        {
            // Folder images at every step of the third save: exactly what a killed process leaves behind.
            var images=new List<(string Label,string Folder)>();var known=new HashSet<string>();string live=Copy("Live");
            var (saved,_)=Save(live,(s,p)=>{string sig=string.Join(",",Directory.GetFiles(live).Select(x=>Regex.Replace(Path.GetFileName(x),"[0-9a-f]{32}","#")+(x.Contains("952")?"":H(live,Path.GetFileName(x)))).Order());if(s is Store.Step.DataChunk or Store.Step.ThumbnailChunk||s==Store.Step.DataCreated)return;if(!known.Add(sig))return;string to=Path.Combine(output,"Images",images.Count.ToString("00"));
                // A temporary file that is still open cannot be copied; its image is covered by the next step.
                try{Clone(live,to);images.Add((Label(s,p),to));}catch(IOException){Directory.Delete(to,true);}},recover:false);
            Check(saved.State==Store.State.Saved&&images.Count>=12,"images of the third save: "+images.Count+" "+R(saved));
            string Work(string from){string to=Path.Combine(output,"Work","I"+serial++);Clone(from,to);return to;}
            if(part=="lost")
            {
                // The commit marker exists, one new file is lost or damaged before recovery runs.
                var commit=images.First(i=>Directory.GetFiles(i.Folder).Any(p=>p.EndsWith("commit952")));Console.WriteLine("NOTE image "+commit.Label);
                foreach(string name in new[]{"SAVE.BAK","SAVE.DAT","RT.BAK","RT.DAT","SAVE02.STH","SAVE02.DAT"})foreach(bool damage in new[]{false,true})
                {
                    string f=Work(commit.Folder);string temp=Directory.GetFiles(f,name+".*.partial952").Single();if(damage)Flip952(temp);else File.Delete(temp);
                    string rec=Recover(f);string state=Show(f);Console.WriteLine("NOTE "+(damage?"damaged ":"lost ")+name+": "+rec+" "+state);
                    Check(Whole(f),(damage?"damaged ":"lost ")+name+": older slots and one complete shared pair stay");
                    bool listed=File.Exists(Path.Combine(f,"SAVE02.DAT"));Check(!listed||N(shared,H(f,"SAVE.DAT"))=="2"&&N(text,H(f,"RT.DAT"))=="2"||!rec.Contains("RolledForward"),(damage?"damaged ":"lost ")+name+": a slot without its own shared state is not reported as completed");
                    Check(Recover(f)=="",(damage?"damaged ":"lost ")+name+": recovery is final");
                }
            }
            else // Recovery interrupted at every file it touches, for every image.
            {
                foreach(var (label,image) in images)
                {
                    string plain=Work(image);string first=Recover(plain);string want=Show(plain);Check(Whole(plain)&&Recover(plain)=="","~"+label+": undisturbed "+first+" "+want);int stops=0;
                    foreach(string name in Directory.GetFiles(image).Select(p=>Path.GetFileName(p)!).Where(n=>n!="owner949"&&!old.ContainsKey(n)))
                    {
                        string f=Work(image);string rec;using(var hold=new FileStream(Path.Combine(f,name),FileMode.Open,FileAccess.Read,FileShare.Read))rec=Recover(f);
                        if(rec.StartsWith("THROWS"))stops++;Check(Whole(f),"~"+label+" held "+name+": nothing lost, "+rec);
                        string second=Recover(f);Check(Show(f)==want&&Old(f),label+" interrupted at "+Regex.Replace(name,"[0-9a-f]{32}","#")+": "+rec+" then "+second+" settles like the undisturbed recovery: "+Show(f)+(Show(f)==want?"":" WANT "+want));
                    }
                    Console.WriteLine("NOTE "+label+": "+first+" interruptions="+stops);
                }
                // Repair of a damaged main file, interrupted.
                foreach(string kind in new[]{"SAVE","RT"})foreach(string name in new[]{kind+".DAT",kind+".BAK"})
                {string f=Copy("Repair");Flip952(Path.Combine(f,kind+".DAT"));string rec;using(var hold=new FileStream(Path.Combine(f,name),FileMode.Open,FileAccess.Read,FileShare.Read))rec=Recover(f);string second=Recover(f);Check(Old(f)&&N(kind=="SAVE"?shared:text,H(f,kind+".DAT"))=="0"&&Recover(f)=="","repair "+kind+" with "+name+" held: "+rec+" then "+second+" "+Show(f));}
            }
        }
        Console.WriteLine((failures==0?"PASS":"FAILED")+" R952 "+part+" checks="+checks+" failures="+failures);if(failures!=0)throw new InvalidDataException("R952 "+part+": "+failures+" failures");
    }
    private static void Flip952(string path){using var f=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.ReadWrite);f.Position=f.Length/2;int b=f.ReadByte();f.Position--;f.WriteByte((byte)(b^1));}
}

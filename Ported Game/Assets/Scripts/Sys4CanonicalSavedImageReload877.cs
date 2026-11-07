#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
//40FAA0@410C43..410D76 selects secondary flag1/nonnegativeID in slot order
//and calls47E4F0(ID,file,slot,rawParameter,0). The ordinary1F9backend uses
//that same loader. Parameter is already packed; never PackKey it again.
internal sealed class Sys4CanonicalSavedImageReload877
{
    internal readonly struct Entry
    {
        internal readonly int Slot,Resource;internal readonly uint PackedKey;
        internal Entry(int slot,int resource,uint key){Slot=slot;Resource=resource;PackedKey=key;}
    }
    private readonly Entry[] entries;
    internal IReadOnlyList<Entry> Entries=>Array.AsReadOnly(entries);
    internal bool Attempted{get;private set;}internal bool Completed{get;private set;}internal bool Faulted{get;private set;}
    internal int AppliedCount{get;private set;}
    internal Sys4CanonicalSavedImageReload877(Sys4NativeSaveResources764 saved)
    {
        if(saved==null)throw new ArgumentNullException(nameof(saved));
        if(saved.PrimaryReloadCount!=0)throw new NotSupportedException("Primary saved-resource receivers are not admitted by the image reload profile.");
        var rows=new List<Entry>();
        for(int n=0;n<saved.SecondaryRecords.Length;n++)
        {
            var row=saved.SecondaryRecords[n];if(!row.Reload)continue;
            rows.Add(new Entry(n,row.Id,row.Parameter));
        }
        entries=rows.ToArray();
    }
    internal void Apply(Sys4NativeSurfaceGeometryRegistry surfaces,Action<int,uint> prepare)
    {
        if(Attempted)throw new InvalidOperationException("Saved image reload is one-shot,including failures.");
        if(surfaces==null||prepare==null)throw new ArgumentNullException();
        Attempted=true;
        try
        {
            foreach(var row in entries)
            {
                prepare(row.Resource,row.PackedKey);
                var image=surfaces.ResolveImageForCommand(row.Resource)??throw new InvalidOperationException("Saved image has no owned prepared archive lease.");
                try
                {
                    //The native reload wrapper does not perform1F9's separate
                    //movie-bank retirement. Nonmovie owner admission is separate.
                    if(!surfaces.LoadForCommand(image,row.Slot,row.PackedKey,false))
                        throw new InvalidOperationException("Saved image initialization failed before candidate publication.");
                    AppliedCount++;
                }
                finally{surfaces.ReleaseResolvedImage(image);}
            }
            Completed=true;
        }
        catch{Faulted=true;throw;}
    }
}
}

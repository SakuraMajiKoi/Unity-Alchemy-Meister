#nullable enable
using System;
using System.Threading.Tasks;

namespace Kamidori.Scripting
{
internal interface ISys4NativeModalMovieBank
{
    void ValidateModalBank();
    bool HasModalOwner(int slot);
    Task CancelModalOwner(int slot);
}

//00411A40,00411Fxx modal branch. This explicitly covers the constructor-empty
//legacy56E5C route only; legacy fullscreen movies require a different owner.
//The preceding whole movie manager pass supplies captured local768, including
//its pre-EOF value. A transport barrier never starts another manager traversal.
internal sealed class Sys4NativeModalMoviePass
{
    private const uint ModalFlag=0x2000;
    private const uint ClickAction=0x10;
    private const int MovieSlots=1000;
    private readonly ISys4NativeModalMovieBank bank;
    private readonly ISys4NativeFlaggedInputHost input;
    private readonly Sys4NativeInputCallbacks callbacks;
    private readonly Action sleepZero;
    private Task? cancellation;
    private bool active;
    private int nextSlot;
    private uint originalFlags;
    internal bool Active=>active;

    internal Sys4NativeModalMoviePass(ISys4NativeModalMovieBank bank,
        ISys4NativeFlaggedInputHost input,Sys4NativeInputCallbacks callbacks,Action sleepZero)
    {
        this.bank=bank??throw new ArgumentNullException(nameof(bank));
        this.input=input??throw new ArgumentNullException(nameof(input));
        this.callbacks=callbacks??throw new ArgumentNullException(nameof(callbacks));
        this.sleepZero=sleepZero??throw new ArgumentNullException(nameof(sleepZero));
    }

    //No inferred legacy pointer. Caller must supply the reached constructor
    //ownership fact and reject any subsequently populated legacy route.
    internal bool Advance(uint flags,int field635D8,bool legacy56E5CIsKnownEmpty,
        bool capturedMoviePending,out uint completedFlags,out bool serviced)
    {
        completedFlags=flags;serviced=false;
        if(!active)
        {
            if(field635D8!=0||(flags&ModalFlag)==0)return true;
            if(!legacy56E5CIsKnownEmpty)
                throw new NotSupportedException("Native legacy fullscreen modal owner is not recovered.");
            bank.ValidateModalBank();originalFlags=flags;nextSlot=MovieSlots;
            if(capturedMoviePending)
            {
                callbacks.AccumulatePendingMask(input.ReadConsumingActionMask());
                if((callbacks.PendingMask&ClickAction)!=0)
                {
                    callbacks.RemovePendingMask(ClickAction);nextSlot=0;
                }
            }
            active=true;
        }
        else if(flags!=originalFlags||field635D8!=0||!legacy56E5CIsKnownEmpty)
            throw new InvalidOperationException("Native modal owner/flags changed during cancellation.");
        while(nextSlot<MovieSlots)
        {
            if(cancellation!=null)
            {
                if(!cancellation.IsCompleted)return false;
                cancellation.GetAwaiter().GetResult();cancellation=null;nextSlot++;
            }
            else if(bank.HasModalOwner(nextSlot))
            {
                cancellation=bank.CancelModalOwner(nextSlot)??
                    throw new InvalidOperationException("Native modal cancellation returned no task.");
            }
            else nextSlot++;
        }
        //Clear2000 for empty legacy56E5C, then reassert for ANY retained bank
        //slot. Presence9F6EC and flags&5 are distinct and cannot replace scan.
        completedFlags=originalFlags&~ModalFlag;
        for(var slot=0;slot<MovieSlots;slot++)
            if(bank.HasModalOwner(slot))completedFlags|=ModalFlag;
        sleepZero();active=false;serviced=true;return true;
    }
}
}

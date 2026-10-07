#nullable enable
using System;
namespace Kamidori.Scripting
{
//477A00/478160: does not consume460; only literal S_OK is success.
internal static class Sys4NativeDevicePresent
{
    private const int DeviceLost=unchecked((int)0x88760868u);
    internal static bool Execute(Sys4NativeDeviceSceneState scene,Func<int> present,Func<int> recoverLost,Action<int> failure)
    {
        if(scene.Active458==1||scene.Ended460==0)return false;
        for(int attempts=0;attempts<10;attempts++)
        {
            var result=present();if(result==0)return true;
            if(result!=DeviceLost){failure(result);return false;}
            if(recoverLost()!=0)return false;
        }
        return false;
    }
}
}

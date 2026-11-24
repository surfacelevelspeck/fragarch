using System;
using Vintagestory.API.Common;

namespace Fragarch;

public class Fragarch : ModSystem
{
    readonly Type[] bebehaviors = [typeof(BEBehaviorFragRotatablePlaceable)];

    public override void Start(ICoreAPI api)
    {
        base.Start(api);
        string modid = Mod.Info.ModID + ".";
        foreach (Type behavior in bebehaviors) api.RegisterBlockEntityBehaviorClass(modid + behavior.Name.Replace("BEBehavior", ""), behavior);
    }
}
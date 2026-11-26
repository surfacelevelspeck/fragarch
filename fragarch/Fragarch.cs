using System;
using Vintagestory.API.Common;

namespace Fragarch;

public class Fragarch : ModSystem
{
    readonly Type[] behaviors = [typeof(BlockBehaviorShapeTexturesFromAttributes)];
    readonly Type[] bebehaviors = [typeof(BEBehaviorRotatablePlaceable), typeof(BEBehaviorShapeTexturesFromAttributes)];
    private string modid => char.ToUpper(Mod.Info.ModID[0]) + Mod.Info.ModID.Substring(1) + ".";

    public override void Start(ICoreAPI api)
    {
        base.Start(api);

        foreach (Type behavior in behaviors) api.RegisterBlockBehaviorClass(modid + behavior.Name.Replace("Behavior", ""), behavior);
        foreach (Type behavior in bebehaviors) api.RegisterBlockEntityBehaviorClass(modid + behavior.Name.Replace("BEBehavior", ""), behavior);
    }
}
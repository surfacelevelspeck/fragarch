using System.Collections.Generic;
using AttributeRenderingLibrary;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Fragarch
{
    public class BEBehaviorRotatablePlaceable(BlockEntity blockEntity) : Vintagestory.GameContent.BEBehaviorRotatablePlaceable(blockEntity), IRotatablePlaceable
    {
        public new bool DoPartialSelection() { return false; }
    }
}
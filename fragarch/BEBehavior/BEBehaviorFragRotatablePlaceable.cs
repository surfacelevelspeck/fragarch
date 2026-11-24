using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace Fragarch
{
    public class BEBehaviorFragRotatablePlaceable : BEBehaviorRotatablePlaceable, IRotatablePlaceable
    {
        public BEBehaviorFragRotatablePlaceable(BlockEntity blockentity) : base(blockentity) { }

        public bool DoPartialSelection() { return false; }
    }
}
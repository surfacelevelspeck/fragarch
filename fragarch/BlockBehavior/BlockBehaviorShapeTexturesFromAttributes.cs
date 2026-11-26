using System;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace Fragarch
{
    public class BlockBehaviorShapeTexturesFromAttributes(Block block) : AttributeRenderingLibrary.BlockBehaviorShapeTexturesFromAttributes(block)
    {
        public override Cuboidf[] GetCollisionBoxes(IBlockAccessor blockAccessor, BlockPos pos, ref EnumHandling handled)
        {
            
            if (blockAccessor.GetBlockEntity(pos)?.Api?.World is { } world)
                return GetRotatedCuboids(world, pos, base.GetCollisionBoxes(blockAccessor, pos, ref handled));
            return base.GetCollisionBoxes(blockAccessor, pos, ref handled);
        }

        public override Cuboidf[] GetSelectionBoxes(IBlockAccessor blockAccessor, BlockPos pos, ref EnumHandling handled)
        {
            if (blockAccessor.GetBlockEntity(pos)?.Api?.World is { } world)
                return GetRotatedCuboids(world, pos, base.GetSelectionBoxes(blockAccessor, pos, ref handled));
            return base.GetSelectionBoxes(blockAccessor, pos, ref handled);
        }

        public Cuboidf[] GetRotatedCuboids(IWorldAccessor world, BlockPos pos, Cuboidf[] cuboids)
        {
            return [.. cuboids.Select(box => box.RotatedCopy(0f, GetRotation(world, pos).Y * (180f / MathF.PI), 0f, new Vec3d(0.5, 0.0, 0.5)))];
        }

        private void DoSomeTesting(IBlockAccessor blockAccessor, BlockPos pos)
        {
            var block = blockAccessor.GetBlock(pos);
            var particleBreakBox = block?.GetParticleBreakBox(blockAccessor, pos, null);
            var selectionBoxes = block?.GetSelectionBoxes(blockAccessor, pos);
            var collisionBoxes = block?.GetCollisionBoxes(blockAccessor, pos);
        }
    }
}
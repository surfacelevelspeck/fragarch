using AttributeRenderingLibrary;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace Fragarch
{
    public class BEBehaviorShapeTexturesFromAttributes(BlockEntity blockentity) : BlockEntityBehaviorShapeTexturesFromAttributes(blockentity)
    {
        public new BlockBehaviorShapeTexturesFromAttributes? OwnBehavior => Block?.GetBehavior<BlockBehaviorShapeTexturesFromAttributes>();

        protected override void Init()
        {
            if (Api == null || OwnBehavior == null) return;
            if (Api.Side == EnumAppSide.Client) mesh = OwnBehavior?.GetOrCreateMesh(Variants, null, Pos, "");
        }

        public override bool OnTesselation(ITerrainMeshPool mesher, ITesselatorAPI tessThreadTesselator)
        {
            Vec3f? rotationRad = OwnBehavior?.GetRotation(Api.World, Pos);
            MeshData? clonedMesh = mesh?.Clone() ?? RenderExtensions.GetUnknownBlockModelData((Api as ICoreClientAPI)!);

            if (Block.RandomizeRotations)
            {
                int randomSelector = GameMath.MurmurHash3(-Blockentity.Pos.X, (Blockentity.Block.RandomizeAxes == EnumRandomizeAxes.XYZ) ? Blockentity.Pos.Y : 0, Blockentity.Pos.Z);
                float[] matrix = TesselationMetaData.randomRotMatrices[GameMath.Mod(randomSelector, TesselationMetaData.randomRotMatrices.Length)];
                clonedMesh = clonedMesh?.MatrixTransform(matrix);
            }
            else if (rotationRad != null) clonedMesh = clonedMesh?.Rotate(rotationRad.X, rotationRad.Y, rotationRad.Z);

            mesher.AddMeshData(clonedMesh);
            return true; // skip default mesh
        }
    }
}
using AdvancedAlchemyLite.Content.RecipeGroups;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace AdvancedAlchemyLite.Content.Tiles
{
    public class EnchantedAlchemyTableTile : ModTile
    {
        private const int AnimationFrameCount = 8;
        private const int AnimationFrameSpeed = 6;
        private const int FrameHeight = 54;

        public override string Texture => "AdvancedAlchemyLite/Assets/Tiles/EnchantedAlchemyTableTile";

        public override void SetStaticDefaults()
        {
            Main.tileTable[Type] = true;
            Main.tileSolidTop[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;

            AnimationFrameHeight = FrameHeight;

            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.IgnoredByNpcStepUp[Type] = true;

            DustType = DustID.WoodFurniture;
            HitSound = SoundID.Tink;

            AdjTiles = new int[]
            {
                TileID.Bottles
            };

            TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.AlchemyTable, 0));
            TileObjectData.addTile(Type);

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(180, 160, 220), name);
        }

        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            frameCounter++;

            if (frameCounter >= AnimationFrameSpeed)
            {
                frameCounter = 0;
                frame = (frame + 1) % AnimationFrameCount;
            }
        }

        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!closer)
            {
                Main.LocalPlayer.GetModPlayer<EnchantedAlchemyTablePlayer>().NearEnchantedAlchemyTable = true;
            }
        }

        public override void NumDust(int x, int y, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
    }
}
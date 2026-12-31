using AdvancedAlchemyLite.Content.RecipeGroups;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace AdvancedAlchemyLite.Content.Tiles
{
    public class EnchantedAlchemyTableTile : ModTile
    {
        public override string Texture => "AdvancedAlchemyLite/Assets/Tiles/EnchantedAlchemyTableTile";

        public override void SetStaticDefaults()
        {
            Main.tileTable[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;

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
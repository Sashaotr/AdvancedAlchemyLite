using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items.Extractors
{
    public class ImprovedExtractor : ModItem
    {
        public override string Texture => "AdvancedAlchemyLite/Assets/Items/Extractors/ImprovedExtractor";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<ImprovedExtractorTile>());
            Item.width = 34;
            Item.height = 32;
            Item.value = 2000;
        }

        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
        {
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.CraftingObjects;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Extractor>()
                .AddIngredient(ItemID.HellstoneBar, 4)
                .AddIngredient(ItemID.CobaltBar, 8)
                .AddIngredient(ItemID.Obsidian, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
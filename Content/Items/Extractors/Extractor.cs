using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items.Extractors
{
    public class Extractor : ModItem
    {
        public override string Texture => "AdvancedAlchemyLite/Assets/Items/Extractors/Extractor";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<ExtractorTile>());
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
                .AddIngredient(ItemID.PlatinumBar, 10)
                .AddIngredient(ItemID.TungstenBar, 4)
                .AddIngredient(ItemID.Glass, 16)
                .AddIngredient(ItemID.CopperBar, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
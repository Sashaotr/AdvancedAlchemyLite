using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items.Presses
{
    public class FlowerPress : ModItem
    {
        public override string Texture => "AdvancedAlchemyLite/Assets/Items/Presses/FlowerPress";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<FlowerPressTile>());
            Item.width = 28;
            Item.height = 42;
            Item.value = 150;
        }

        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
        {
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.CraftingObjects;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 15)
                .AddIngredient(ItemID.StoneBlock, 10)
                .AddIngredient(ItemID.CopperBar, 2)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}
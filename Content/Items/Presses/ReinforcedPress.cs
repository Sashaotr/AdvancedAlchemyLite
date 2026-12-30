using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items.Presses
{
    public class ReinforcedPress : ModItem
    {
        public override string Texture => "AdvancedAlchemyLite/Assets/Items/Presses/ReinforcedPress";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<ReinforcedPressTile>());
            Item.width = 28;
            Item.height = 42;
            Item.value = 500;
        }

        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
        {
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.CraftingObjects;
        }
        
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FlowerPress>()
                .AddIngredient(ItemID.PlatinumBar, 2)
                .AddIngredient(ItemID.LivingWoodWand)
                .AddIngredient(ItemID.LeafWand)
                .AddTile(TileID.LivingLoom)
                .Register();
        }
    }
}
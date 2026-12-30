using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items.Extracts
{
    public abstract class Extract : ModItem
    {
        public override string Texture => $"AdvancedAlchemyLite/Assets/Items/Extracts/{GetType().Name}";

        public override void SetDefaults()
        {
            Item.width = 10;
            Item.height = 13;
            Item.maxStack = 99;
            Item.value = 200;
            Item.rare = ItemRarityID.Orange;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(SourceMassType, 6)
                .AddIngredient(ItemID.Bottle)
                .AddTile(ModContent.TileType<ExtractorTile>())
                .Register();

            CreateRecipe()
                .AddIngredient(SourceMassType, 4)
                .AddIngredient(ItemID.Bottle)
                .AddTile(ModContent.TileType<ImprovedExtractorTile>())
                .Register();
        }

        public abstract int SourceMassType { get; }
    }
}
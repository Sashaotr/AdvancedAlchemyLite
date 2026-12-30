using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items.Masses
{
    public abstract class FlowerMass : ModItem
    {
        public override string Texture => $"AdvancedAlchemyLite/Assets/Items/Masses/{GetType().Name}";

        public override void SetDefaults()
        {
            Item.width = 6;
            Item.height = 8;
            Item.maxStack = 9999;
            Item.value = 20;
            Item.rare = ItemRarityID.Blue;
        }

        public override void AddRecipes()
        {
            CreateRecipe(3)
                .AddIngredient(PressIngredient, 2)
                .AddTile(ModContent.TileType<FlowerPressTile>())
                .Register();

            CreateRecipe(2)
                .AddIngredient(PressIngredient, 1)
                .AddTile(ModContent.TileType<ReinforcedPressTile>())
                .Register();
        }

        public abstract int PressIngredient { get; }
    }
}
using Terraria;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients
{
    public abstract class PressedIngredient : ProcessedIngredient
    {
        public virtual int FlowerPressInputStack => 1;
        public virtual int FlowerPressOutputStack => 0;

        public virtual int ReinforcedPressInputStack => 1;
        public virtual int ReinforcedPressOutputStack => 0;

        protected override string TextureCategory => "Pressed";

        public override void AddRecipes()
        {
            if (FlowerPressOutputStack > 0)
            {
                CreateRecipe(FlowerPressOutputStack)
                    .AddIngredient(VanillaIngredientType, FlowerPressInputStack)
                    .AddTile(ModContent.TileType<FlowerPressTile>())
                    .Register();
            }

            if (ReinforcedPressOutputStack > 0)
            {
                CreateRecipe(ReinforcedPressOutputStack)
                    .AddIngredient(VanillaIngredientType, ReinforcedPressInputStack)
                    .AddTile(ModContent.TileType<ReinforcedPressTile>())
                    .Register();
            }
        }
    }
}
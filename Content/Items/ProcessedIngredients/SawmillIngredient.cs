using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients
{
    public abstract class SawmillIngredient : ProcessedIngredient
    {
        public virtual int SawmillInputStack => 1;
        public virtual int SawmillOutputStack => 1;

        protected override string TextureCategory => "Sawmill";

        public override void AddRecipes()
        {
            CreateRecipe(SawmillOutputStack)
                .AddIngredient(VanillaIngredientType, SawmillInputStack)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}
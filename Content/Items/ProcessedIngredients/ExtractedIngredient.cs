using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients
{
    public abstract class ExtractedIngredient : ProcessedIngredient
    {
        public virtual int ExtractorInputStack => 1;
        public virtual int ExtractorOutputStack => 0;

        public virtual int ImprovedExtractorInputStack => 1;
        public virtual int ImprovedExtractorOutputStack => 0;

        protected override string TextureCategory => "Extracted";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 26;
            Item.height = 20;
        }

        public override void AddRecipes()
        {
            if (ExtractorOutputStack > 0)
            {
                CreateRecipe(ExtractorOutputStack)
                    .AddIngredient(VanillaIngredientType, ExtractorInputStack)
                    .AddIngredient(ItemID.Bottle)
                    .AddTile(ModContent.TileType<ExtractorTile>())
                    .Register();
            }

            if (ImprovedExtractorOutputStack > 0)
            {
                CreateRecipe(ImprovedExtractorOutputStack)
                    .AddIngredient(VanillaIngredientType, ImprovedExtractorInputStack)
                    .AddIngredient(ItemID.Bottle)
                    .AddTile(ModContent.TileType<ImprovedExtractorTile>())
                    .Register();
            }
        }
    }
}
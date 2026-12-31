using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Extracted
{
    public class GlowingMushroomJuice : ExtractedIngredient
    {
        public override int VanillaIngredientType => ItemID.GlowingMushroom;
        public override int ExtractorOutputStack => 2;
        public override int ImprovedExtractorOutputStack => 3;
    }
}
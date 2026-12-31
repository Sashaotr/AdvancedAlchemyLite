using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Extracted
{
    public class CactusJuice : ExtractedIngredient
    {
        public override int VanillaIngredientType => ItemID.Cactus;
        public override int ExtractorOutputStack => 1;
        public override int ImprovedExtractorOutputStack => 2;
    }
}
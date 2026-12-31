using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Extracted
{
    public class ScarletBlood : ExtractedIngredient
    {
        public override int VanillaIngredientType => ItemID.Hemopiranha;
        public override int ExtractorOutputStack => 1;
        public override int ImprovedExtractorOutputStack => 2;
    }
}
using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Extracted
{
    public class FieryBlood : ExtractedIngredient
    {
        public override int VanillaIngredientType => ItemID.FlarefinKoi;
        public override int ExtractorOutputStack => 1;
        public override int ImprovedExtractorOutputStack => 2;
    }
}
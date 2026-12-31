using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Extracted
{
    public class StarJuice : ExtractedIngredient
    {
        public override int VanillaIngredientType => ItemID.FallenStar;
        public override int ExtractorOutputStack => 1;
        public override int ImprovedExtractorOutputStack => 1;
    }
}
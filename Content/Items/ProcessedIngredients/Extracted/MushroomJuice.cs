using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Extracted
{
    public class MushroomJuice : ExtractedIngredient
    {
        public override int VanillaIngredientType => ItemID.Mushroom;
        public override int ExtractorOutputStack => 2;
        public override int ImprovedExtractorOutputStack => 3;
    }
}
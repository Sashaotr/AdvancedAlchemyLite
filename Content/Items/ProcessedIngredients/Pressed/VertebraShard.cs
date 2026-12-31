using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed
{
    public class VertebraShard : PressedIngredient
    {
        public override int VanillaIngredientType => ItemID.Vertebrae;
        public override int FlowerPressOutputStack => 3;
        public override int ReinforcedPressOutputStack => 5;
    }
}
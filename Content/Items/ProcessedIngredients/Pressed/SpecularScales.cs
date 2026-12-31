using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed
{
    public class SpecularScales : PressedIngredient
    {
        public override int VanillaIngredientType => ItemID.SpecularFish;
        public override int FlowerPressOutputStack => 2;
        public override int ReinforcedPressOutputStack => 3;
    }
}
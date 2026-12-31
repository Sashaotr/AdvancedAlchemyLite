using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed
{
    public class PolypBunch : PressedIngredient
    {
        public override int VanillaIngredientType => ItemID.Coral;
        public override int FlowerPressOutputStack => 3;
        public override int ReinforcedPressOutputStack => 5;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 24;
            Item.height = 24;
        }
    }
}
using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed
{
    public class HarpyFluff : PressedIngredient
    {
        public override int VanillaIngredientType => ItemID.Feather;
        public override int FlowerPressOutputStack => 2;
        public override int ReinforcedPressOutputStack => 3;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 22;
            Item.height = 22;
        }
    }
}
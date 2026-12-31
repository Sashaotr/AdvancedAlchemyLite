using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed
{
    public class BlackPearlPowder : PressedIngredient
    {
        public override int VanillaIngredientType => ItemID.BlackPearl;
        public override int ReinforcedPressOutputStack => 1;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 22;
            Item.height = 22;
        }
    }
}
using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed
{
    public class AntlionTeeth : PressedIngredient
    {
        public override int VanillaIngredientType => ItemID.AntlionMandible;
        public override int FlowerPressOutputStack => 3;
        public override int ReinforcedPressOutputStack => 5;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 22;
            Item.height = 16;
        }
    }
}
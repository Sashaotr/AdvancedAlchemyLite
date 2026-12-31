using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed
{
    public class CrimsonScales : PressedIngredient
    {
        public override int VanillaIngredientType => ItemID.CrimsonTigerfish;
        public override int FlowerPressOutputStack => 1;
        public override int ReinforcedPressOutputStack => 2;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 22;
            Item.height = 22;
        }
    }
}
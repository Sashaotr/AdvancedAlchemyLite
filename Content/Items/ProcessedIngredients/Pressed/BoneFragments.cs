using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed
{
    public class BoneFragments : PressedIngredient
    {
        public override int VanillaIngredientType => ItemID.Bone;
        public override int FlowerPressOutputStack => 3;
        public override int ReinforcedPressOutputStack => 5;
    }
}
using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed
{
    public class ObsidianDust : PressedIngredient
    {
        public override int VanillaIngredientType => ItemID.Obsidian;
        public override int FlowerPressOutputStack => 1;
        public override int ReinforcedPressOutputStack => 2;
    }
}
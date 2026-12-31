using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Sawmill
{
    public class FishWool : SawmillIngredient
    {
        public override int VanillaIngredientType => ItemID.FrostMinnow;
        public override int SawmillOutputStack => 2;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 24;
            Item.height = 26;
        }
    }
}
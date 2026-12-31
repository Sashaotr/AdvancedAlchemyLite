using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Sawmill
{
    public class SharkScraps : SawmillIngredient
    {
        public override int VanillaIngredientType => ItemID.SharkFin;
        public override int SawmillOutputStack => 3;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 22;
            Item.height = 16;
        }
    }
}
using Terraria.ID;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Sawmill
{
    public class FishFeathers : SawmillIngredient
    {
        public override int VanillaIngredientType => ItemID.Damselfish;
        public override int SawmillOutputStack => 2;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 18;
            Item.height = 18;
        }
    }
}
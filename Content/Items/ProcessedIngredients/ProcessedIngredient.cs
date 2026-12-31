using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.Items.ProcessedIngredients
{
    public abstract class ProcessedIngredient : ModItem
    {
        public override string Texture =>
            $"AdvancedAlchemyLite/Assets/Items/ProcessedIngredients/{TextureCategory}/{GetType().Name}";

        protected virtual string TextureCategory => "Pressed";

        public abstract int VanillaIngredientType { get; }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = 9999;
            Item.value = 20;
            Item.rare = ItemRarityID.White;
        }
    }
}
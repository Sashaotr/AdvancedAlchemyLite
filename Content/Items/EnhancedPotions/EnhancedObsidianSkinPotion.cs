using Terraria;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Buffs.EnhancedPotions;
using AdvancedAlchemyLite.Content.Items.Extracts;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items.EnhancedPotions
{
    public class EnhancedObsidianSkinPotion : EnhancedPotion
    {
        public override int BuffType =>
            ModContent.BuffType<EnhancedObsidianSkinBuff>();

        public override int BuffDurationSeconds => 30 * 60;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<FireblossomExtract>(), 3)
                .AddIngredient(ModContent.ItemType<WaterleafExtract>(), 3)
                .AddIngredient(ModContent.ItemType<ObsidianDust>(), 10)
                .AddTile(ModContent.TileType<EnchantedAlchemyTableTile>())
                .Register();
        }
    }
}
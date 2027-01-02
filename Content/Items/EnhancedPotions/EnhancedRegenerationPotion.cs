using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Buffs.EnhancedPotions;
using AdvancedAlchemyLite.Content.Items.Extracts;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Extracted;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items.EnhancedPotions
{
    public class EnhancedRegenerationPotion : EnhancedPotion
    {
        public override int BuffType =>
            ModContent.BuffType<EnhancedRegenerationBuff>();

        public override int BuffDurationSeconds => 20 * 60;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BottledHoney)
                .AddIngredient(ModContent.ItemType<MushroomJuice>(), 4)
                .AddIngredient(ModContent.ItemType<DaybloomExtract>(), 4)
                .AddIngredient(ItemID.Gel, 10)
                .AddTile(ModContent.TileType<EnchantedAlchemyTableTile>())
                .Register();
        }
    }
}
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.Items
{
    public class EnchantedAlchemyTable : ModItem
    {
        public override string Texture => "AdvancedAlchemyLite/Assets/Items/EnchantedAlchemyTable";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<EnchantedAlchemyTableTile>());
            Item.width = 40;
            Item.height = 40;
            Item.value = Item.buyPrice(0, 2);
            Item.rare = ItemRarityID.Blue;
        }

        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
        {
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.CraftingObjects;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.AlchemyTable)
                .AddIngredient(ItemID.GoldBar, 4)
                .AddIngredient(ItemID.LivingFireBlock, 4)
                .AddIngredient(ItemID.ShimmerBlock, 10)
                .AddIngredient(ItemID.SoulofLight, 5)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }
}
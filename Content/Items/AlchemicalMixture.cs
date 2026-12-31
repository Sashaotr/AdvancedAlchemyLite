using AdvancedAlchemyLite.Content.Items.Extracts;
using AdvancedAlchemyLite.Content.Items.Pets;
using AdvancedAlchemyLite.Content.Tiles;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.Items
{
    public class AlchemicalMixture : ModItem
    {
        public override string Texture => "AdvancedAlchemyLite/Assets/Items/AlchemicalMixture";

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<WhiteHeart>();
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 40;
            Item.maxStack = 1;
            Item.value = Item.buyPrice(0, 1);
            Item.rare = ItemRarityID.Red;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BlinkrootExtract>()
                .AddIngredient<DaybloomExtract>()
                .AddIngredient<DeathweedExtract>()
                .AddIngredient<FireblossomExtract>()
                .AddIngredient<MoonglowExtract>()
                .AddIngredient<ShiverthornExtract>()
                .AddIngredient<WaterleafExtract>()
                .AddIngredient(ItemID.LunarOre)
                .AddTile(ModContent.TileType<EnchantedAlchemyTableTile>())
                .Register();
        }
    }
}
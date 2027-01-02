using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.Items.EnhancedPotions
{
    public abstract class EnhancedPotion : ModItem
    {
        public override string Texture =>
            $"AdvancedAlchemyLite/Assets/Items/EnhancedPotions/{GetType().Name}";

        public abstract int BuffType { get; }

        public abstract int BuffDurationSeconds { get; }

        protected virtual int PotionRarity => ItemRarityID.Orange;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 99;
            Item.value = Item.buyPrice(silver: 50);
            Item.rare = PotionRarity;

            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useTime = 17;
            Item.useAnimation = 17;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item3;

            Item.consumable = true;
            Item.potion = true;
            Item.noMelee = true;

            Item.buffType = BuffType;
            Item.buffTime = BuffDurationSeconds * 60;
        }
    }
}

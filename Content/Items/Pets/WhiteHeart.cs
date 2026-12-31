using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Buffs;
using AdvancedAlchemyLite.Content.Projectiles.Pets;

namespace AdvancedAlchemyLite.Content.Items.Pets
{
    public class WhiteHeart : ModItem
    {
        public override string Texture => "AdvancedAlchemyLite/Assets/Items/Pets/WhiteHeart";

        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(
                ModContent.ProjectileType<AlchemicalFoolPetProjectile>(),
                ModContent.BuffType<AlchemicalFoolPetBuff>()
            );

            Item.width = 24;
            Item.height = 22;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(0, 5);
            Item.UseSound = SoundID.Item2;
        }
    }
}
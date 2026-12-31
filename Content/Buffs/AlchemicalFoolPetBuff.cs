using AdvancedAlchemyLite.Content.Projectiles.Pets;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.Buffs
{
    public class AlchemicalFoolPetBuff : ModBuff
    {
        public override string Texture => "AdvancedAlchemyLite/Assets/Buffs/AlchemicalFoolPetBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.vanityPet[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.dead)
            {
                player.DelBuff(buffIndex);
                buffIndex--;
                return;
            }

            player.buffTime[buffIndex] = 18000;

            if (player.whoAmI != Main.myPlayer)
                return;

            int projectileType = ModContent.ProjectileType<AlchemicalFoolPetProjectile>();

            if (player.ownedProjectileCounts[projectileType] <= 0)
            {
                Projectile.NewProjectile(
                    player.GetSource_Buff(buffIndex),
                    player.Center,
                    Vector2.Zero,
                    projectileType,
                    0,
                    0f,
                    player.whoAmI
                );
            }
        }
    }
}
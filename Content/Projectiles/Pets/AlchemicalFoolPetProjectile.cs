using AdvancedAlchemyLite.Content.Buffs;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.Projectiles.Pets
{
    public class AlchemicalFoolPetProjectile : ModProjectile
    {
        public override string Texture => "AdvancedAlchemyLite/Assets/Projectiles/Pets/AlchemicalFoolPetProjectile";

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.aiStyle = -1;
            Projectile.damage = 0;
            Projectile.knockBack = 0f;
            Projectile.netImportant = true;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead || !player.HasBuff<AlchemicalFoolPetBuff>())
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;

            float bobbing = (float)System.Math.Sin(Main.GameUpdateCount * 0.06f) * 5f;

            Vector2 targetPosition = player.MountedCenter + new Vector2(
                -player.direction * 48f,
                -38f + bobbing
            );

            Vector2 distance = targetPosition - Projectile.Center;

            if (distance.LengthSquared() > 900000f)
            {
                Projectile.Center = targetPosition;
                Projectile.velocity = Vector2.Zero;
            }
            else
            {
                Projectile.velocity = (Projectile.velocity * 18f + distance * 0.12f) / 19f;
            }

            Projectile.rotation += 0.075f;
        }
    }
}
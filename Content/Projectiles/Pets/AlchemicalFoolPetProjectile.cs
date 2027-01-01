
using AdvancedAlchemyLite.Content.Buffs;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.Projectiles.Pets
{
    public class AlchemicalFoolPetProjectile : ModProjectile
    {
        private const int AnimationFrames = 6;
        private const int AnimationSpeed = 6;
        private const float FollowDistance = 42f;
        private const float WalkingSpeed = 4.5f;
        private const float RunningSpeed = 6.5f;
        private const float Gravity = 0.35f;
        private const float MaximumFallSpeed = 10f;
        private const float JumpSpeed = 5.5f;
        private const float CatchUpDistance = 600f;

        public override string Texture => "AdvancedAlchemyLite/Assets/Projectiles/Pets/AlchemicalFoolPetProjectile";

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            Main.projFrames[Type] = AnimationFrames;
        }

        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 40;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = false;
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
            Projectile.rotation = 0f;

            int followDirection = player.direction == 0 ? -1 : -player.direction;

            float targetX = player.Center.X + followDirection * FollowDistance;
            float horizontalDistance = targetX - Projectile.Center.X;

            if (Vector2.DistanceSquared(Projectile.Center, player.Center) > CatchUpDistance * CatchUpDistance)
            {
                Projectile.Center = new Vector2(
                    targetX,
                    player.Bottom.Y - Projectile.height * 0.5f
                );

                Projectile.velocity = Vector2.Zero;
            }

            bool grounded = Collision.SolidCollision(
                Projectile.position + new Vector2(0f, 2f),
                Projectile.width,
                Projectile.height
            );

            if (grounded && Projectile.velocity.Y >= 0f)
            {
                Projectile.velocity.Y = 0f;
            }
            else
            {
                Projectile.velocity.Y = Math.Min(
                    Projectile.velocity.Y + Gravity,
                    MaximumFallSpeed
                );
            }

            float playerSpeed = Math.Abs(player.velocity.X);
            float maximumSpeed = playerSpeed > 3f ? RunningSpeed : WalkingSpeed;

            if (Math.Abs(horizontalDistance) > 10f)
            {
                float desiredSpeed = MathHelper.Clamp(
                    Math.Abs(horizontalDistance) * 0.12f,
                    1.5f,
                    maximumSpeed
                );

                float direction = Math.Sign(horizontalDistance);

                Projectile.velocity.X = MathHelper.Lerp(
                    Projectile.velocity.X,
                    direction * desiredSpeed,
                    0.18f
                );

                Projectile.direction = direction > 0f ? 1 : -1;
            }
            else
            {
                Projectile.velocity.X *= 0.75f;

                if (Math.Abs(Projectile.velocity.X) < 0.1f)
                    Projectile.velocity.X = 0f;
            }

            Projectile.spriteDirection = Projectile.direction;

            int movementDirection = Math.Sign(horizontalDistance);

            if (movementDirection == 0)
                movementDirection = Projectile.direction;

            if (grounded && movementDirection != 0)
            {
                Vector2 obstaclePosition = Projectile.position + new Vector2(
                    movementDirection * 5f,
                    0f
                );

                bool obstacleAhead = Collision.SolidCollision(
                    obstaclePosition,
                    Projectile.width,
                    Projectile.height
                );

                bool playerAbove = player.Bottom.Y < Projectile.Bottom.Y - 24f;

                if (obstacleAhead || playerAbove)
                {
                    Projectile.velocity.Y = -JumpSpeed;
                }
            }

            bool moving = grounded && Math.Abs(Projectile.velocity.X) > 0.35f;

            if (moving)
            {
                Projectile.frameCounter++;

                if (Projectile.frameCounter >= AnimationSpeed)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame = (Projectile.frame + 1) % AnimationFrames;
                }
            }
            else
            {
                Projectile.frame = 0;
                Projectile.frameCounter = 0;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = 0f;

            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = 0f;

            return false;
        }
    }
}

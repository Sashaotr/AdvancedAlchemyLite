
using AdvancedAlchemyLite.Content.Buffs;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.Projectiles.Pets
{
    public class AlchemicalFoolPetProjectile : ModProjectile
    {
        private const int AnimationFrames = 6;
        private const int WalkingAnimationSpeed = 6;
        private const int FlyingAnimationSpeed = 5;

        private const float FollowDistance = 42f;
        private const float WalkingSpeed = 4.5f;
        private const float RunningSpeed = 6.5f;
        private const float Gravity = 0.35f;
        private const float MaximumFallSpeed = 10f;
        private const float JumpSpeed = 5.5f;
        private const float CatchUpDistance = 600f;

        private const float FlightStartHeight = 150f;
        private const float FlightEndHeight = 55f;
        private const float FlightSpeed = 8f;

        private const int EngineDustCount = 3;
        private const float EngineDustSpeed = 2.8f;

        private static readonly Color EngineDustColor = new Color(205, 105, 85);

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

            int followDirection = player.direction == 0 ? -1 : -player.direction;

            float targetX = player.Center.X + followDirection * FollowDistance;
            float horizontalDistance = targetX - Projectile.Center.X;
            float verticalDistance = Projectile.Center.Y - player.Center.Y;

            bool flying = Projectile.ai[0] == 1f;

            if (!flying && verticalDistance > FlightStartHeight)
            {
                flying = true;
                Projectile.ai[0] = 1f;
                Projectile.tileCollide = false;
            }
            else if (flying && verticalDistance < FlightEndHeight)
            {
                flying = false;
                Projectile.ai[0] = 0f;
                Projectile.tileCollide = true;
                Projectile.localAI[0] = 0f;
            }

            if (Vector2.DistanceSquared(Projectile.Center, player.Center) > CatchUpDistance * CatchUpDistance && !flying)
            {
                Projectile.Center = new Vector2(
                    targetX,
                    player.Bottom.Y - Projectile.height * 0.5f
                );

                Projectile.velocity = Vector2.Zero;
            }

            if (flying)
            {
                UpdateFlight(player, targetX);
                UpdateFlightAnimation();
                SpawnEngineDust();
                return;
            }

            Projectile.rotation = 0f;
            UpdateWalking(player, horizontalDistance, followDirection);
        }

        private void UpdateWalking(Player player, float horizontalDistance, int followDirection)
        {
            Projectile.tileCollide = true;

            bool grounded = Projectile.velocity.Y >= 0f &&
                Collision.SolidCollision(
                    new Vector2(
                        Projectile.position.X,
                        Projectile.position.Y + Projectile.height
                    ),
                    Projectile.width,
                    2
                );

            if (grounded)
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
                movementDirection = followDirection;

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

                if (Projectile.frameCounter >= WalkingAnimationSpeed)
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

        private void UpdateFlight(Player player, float targetX)
        {
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            float bobbing = (float)Math.Sin(Main.GameUpdateCount * 0.12f) * 4f;

            Vector2 targetPosition = new Vector2(
                targetX,
                player.Center.Y + 25f + bobbing
            );

            Vector2 distance = targetPosition - Projectile.Center;
            Vector2 directionToPlayer = player.Center - Projectile.Center;

            float distanceLength = distance.Length();

            if (distanceLength > 1f)
            {
                Vector2 direction = distance / distanceLength;

                float desiredSpeed = MathHelper.Clamp(
                    distanceLength * 0.08f,
                    2f,
                    FlightSpeed
                );

                Vector2 desiredVelocity = direction * desiredSpeed;

                Projectile.velocity = Vector2.Lerp(
                    Projectile.velocity,
                    desiredVelocity,
                    0.12f
                );
            }
            else
            {
                Projectile.velocity *= 0.9f;
            }

            if (directionToPlayer.LengthSquared() > 0.001f)
            {
                float targetRotation = directionToPlayer.ToRotation() + MathHelper.PiOver2;

                Projectile.rotation += MathHelper.WrapAngle(
                    targetRotation - Projectile.rotation
                ) * 0.18f;
            }

            Projectile.direction = targetX >= Projectile.Center.X ? 1 : -1;
            Projectile.spriteDirection = Projectile.direction;
        }

        private void UpdateFlightAnimation()
        {
            Projectile.frameCounter++;

            if (Projectile.frameCounter >= FlyingAnimationSpeed)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % AnimationFrames;
            }
        }

        private void SpawnEngineDust()
        {
            Vector2 exhaustDirection = new Vector2(
                -MathF.Sin(Projectile.rotation),
                MathF.Cos(Projectile.rotation)
            );

            Vector2 exhaustPosition = Projectile.Center +
                exhaustDirection * (Projectile.height * 0.5f - 3f);

            for (int i = 0; i < EngineDustCount; i++)
            {
                Vector2 spawnPosition = exhaustPosition + new Vector2(
                    Main.rand.NextFloat(-5f, 5f),
                    Main.rand.NextFloat(-4f, 4f)
                );

                Vector2 dustVelocity = exhaustDirection * Main.rand.NextFloat(
                    EngineDustSpeed * 0.7f,
                    EngineDustSpeed * 1.3f
                );

                dustVelocity += Projectile.velocity * 0.12f;
                dustVelocity += new Vector2(
                    Main.rand.NextFloat(-0.8f, 0.8f),
                    Main.rand.NextFloat(-0.5f, 0.5f)
                );

                int dustIndex = Dust.NewDust(
                    spawnPosition,
                    5,
                    5,
                    DustID.Dirt,
                    dustVelocity.X,
                    dustVelocity.Y,
                    20,
                    EngineDustColor,
                    Main.rand.NextFloat(0.9f, 1.35f)
                );

                Main.dust[dustIndex].color = EngineDustColor;
                Main.dust[dustIndex].noGravity = false;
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
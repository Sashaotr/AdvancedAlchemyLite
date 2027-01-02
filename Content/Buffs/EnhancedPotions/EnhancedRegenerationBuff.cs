using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.Buffs.EnhancedPotions
{
    public class EnhancedRegenerationBuff : ModBuff
    {
        public override string Texture =>
            "AdvancedAlchemyLite/Assets/Buffs/EnhancedPotions/EnhancedRegenerationBuff";

        public override void Update(Player player, ref int buffIndex)
        {
            player.ClearBuff(BuffID.Regeneration);
        }
    }

    public class EnhancedRegenerationPlayer : ModPlayer
    {
        private int regenerationTimer;

        public override void PostUpdate()
        {
            if (!Player.HasBuff<EnhancedRegenerationBuff>())
            {
                regenerationTimer = 0;
                return;
            }

            regenerationTimer++;

            if (regenerationTimer >= 12)
            {
                regenerationTimer = 0;
                Player.Heal(1);
            }
        }

        public override void UpdateDead()
        {
            regenerationTimer = 0;
        }
    }
}
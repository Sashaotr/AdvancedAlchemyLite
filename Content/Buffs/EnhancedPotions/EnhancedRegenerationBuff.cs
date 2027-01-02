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
        public override void UpdateLifeRegen()
        {
            if (Player.HasBuff<EnhancedRegenerationBuff>())
            {
                Player.lifeRegen = System.Math.Max(Player.lifeRegen, 0) + 10;
            }
        }
    }
}
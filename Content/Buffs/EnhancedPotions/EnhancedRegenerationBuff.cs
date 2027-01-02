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
            for (int i = player.buffCount - 1; i >= 0; i--)
            {
                if (player.buffType[i] != BuffID.Regeneration)
                    continue;

                player.DelBuff(i);

                if (i < buffIndex)
                    buffIndex--;
            }

            player.lifeRegen += 10;
        }
    }
}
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
            player.lifeRegen += 10;
        }
    }
}
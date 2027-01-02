using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.Buffs.EnhancedPotions
{
    public class EnhancedObsidianSkinBuff : ModBuff
    {
        public override string Texture =>
            "AdvancedAlchemyLite/Assets/Buffs/EnhancedPotions/EnhancedObsidianSkinBuff";

        public override void Update(Player player, ref int buffIndex)
        {
            player.lavaImmune = true;
            player.fireWalk = true;

            player.buffImmune[BuffID.OnFire] = true;
            player.buffImmune[BuffID.OnFire3] = true;

            player.ClearBuff(BuffID.OnFire);
            player.ClearBuff(BuffID.OnFire3);
        }
    }
}
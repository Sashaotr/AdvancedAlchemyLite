using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Items.Masses;

namespace AdvancedAlchemyLite.Content.Items.Extracts
{
    public class DeathweedExtract : Extract
    {
        public override int SourceMassType => ModContent.ItemType<DeathweedMass>();
    }
}
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Items.Masses;

namespace AdvancedAlchemyLite.Content.Items.Extracts
{
    public class WaterleafExtract : Extract
    {
        public override int SourceMassType => ModContent.ItemType<WaterleafMass>();
    }
}
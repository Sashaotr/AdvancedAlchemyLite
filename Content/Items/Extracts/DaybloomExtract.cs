using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Items.Masses;

namespace AdvancedAlchemyLite.Content.Items.Extracts
{
    public class DaybloomExtract : Extract
    {
        public override int SourceMassType => ModContent.ItemType<DaybloomMass>();
    }
}
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Items.Masses;

namespace AdvancedAlchemyLite.Content.Items.Extracts
{
    public class FireblossomExtract : Extract
    {
        public override int SourceMassType => ModContent.ItemType<FireblossomMass>();
    }
}
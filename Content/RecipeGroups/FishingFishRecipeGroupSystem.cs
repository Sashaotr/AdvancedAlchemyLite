using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.RecipeGroups
{
    public class FishingFishRecipeGroupSystem : ModSystem
    {
        public static RecipeGroup FishingFishGroup;

        public override void AddRecipeGroups()
        {
            FishingFishGroup = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} {Language.GetTextValue("Mods.AdvancedAlchemyLite.RecipeGroups.FishingFish")}",
                ItemID.AtlanticCod,
                ItemID.Bass,
                ItemID.Flounder,
                ItemID.NeonTetra,
                ItemID.RedSnapper,
                ItemID.Salmon,
                ItemID.Trout,
                ItemID.Tuna
            );

            RecipeGroup.RegisterGroup(
                "AdvancedAlchemyLite:FishingFish",
                FishingFishGroup
            );
        }

        public override void Unload()
        {
            FishingFishGroup = null;
        }
    }
}
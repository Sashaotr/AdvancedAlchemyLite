using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Pressed;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Extracted;
using AdvancedAlchemyLite.Content.Items.ProcessedIngredients.Sawmill;

namespace AdvancedAlchemyLite.Content.RecipeGroups
{
    public class PotionIngredientRecipeSystem : ModSystem
    {
        private static readonly Dictionary<int, RecipeGroup> IngredientGroups = new();

        private static RecipeGroup ArcheryLensGroup;

        private static readonly HashSet<int> PotionResults = new()
        {
            ItemID.LovePotion,
            ItemID.LuckPotion,
            ItemID.LuckPotionGreater,
            ItemID.LuckPotionLesser,
            ItemID.ManaPotion,
            ItemID.MiningPotion,
            ItemID.PotionOfReturn,
            ItemID.GreaterHealingPotion,
            ItemID.GreaterManaPotion,
            ItemID.HealingPotion,
            ItemID.RedPotion,
            ItemID.RestorationPotion,
            ItemID.AmmoReservationPotion,
            ItemID.ArcheryPotion,
            ItemID.BattlePotion,
            ItemID.BiomeSightPotion,
            ItemID.BuilderPotion,
            ItemID.CalmingPotion,
            ItemID.CratePotion,
            ItemID.FeatherfallPotion,
            ItemID.FishingPotion,
            ItemID.FlipperPotion,
            ItemID.GillsPotion,
            ItemID.GravitationPotion,
            ItemID.HeartreachPotion,
            ItemID.HunterPotion,
            ItemID.InfernoPotion,
            ItemID.InvisibilityPotion,
            ItemID.IronskinPotion,
            ItemID.LifeforcePotion,
            ItemID.LesserHealingPotion,
            ItemID.LesserManaPotion,
            ItemID.LesserRestorationPotion,
            ItemID.MagicPowerPotion,
            ItemID.ManaRegenerationPotion,
            ItemID.SonarPotion,
            ItemID.StinkPotion,
            ItemID.SuperHealingPotion,
            ItemID.SuperManaPotion,
            ItemID.NightOwlPotion,
            ItemID.SummoningPotion,
            ItemID.SwiftnessPotion,
            ItemID.WarmthPotion,
            ItemID.WaterWalkingPotion,
            ItemID.GenderChangePotion,
            ItemID.RecallPotion,
            ItemID.TeleportationPotion,
            ItemID.WormholePotion,
            ItemID.ThornsPotion,
            ItemID.TitanPotion,
            ItemID.EndurancePotion,
            ItemID.RagePotion,
            ItemID.WrathPotion,
            ItemID.ObsidianSkinPotion,
            ItemID.RegenerationPotion,
            ItemID.ShinePotion,
            ItemID.SpelunkerPotion,
            ItemID.TrapsightPotion
        };

        public override void AddRecipeGroups()
        {
            RegisterIngredientGroup(ItemID.PinkPearl, ModContent.ItemType<PinkPearlPowder>());
            RegisterIngredientGroup(ItemID.Vertebrae, ModContent.ItemType<VertebraShard>());
            RegisterIngredientGroup(ItemID.RottenChunk, ModContent.ItemType<RottenFlesh>());
            RegisterIngredientGroup(ItemID.ArmoredCavefish, ModContent.ItemType<ArmoredScales>());
            RegisterIngredientGroup(ItemID.Feather, ModContent.ItemType<HarpyFluff>());
            RegisterIngredientGroup(ItemID.AntlionMandible, ModContent.ItemType<AntlionTeeth>());
            RegisterIngredientGroup(ItemID.Coral, ModContent.ItemType<PolypBunch>());
            RegisterIngredientGroup(ItemID.Prismite, ModContent.ItemType<PrismiteScales>());
            RegisterIngredientGroup(ItemID.Obsidifish, ModContent.ItemType<ObsidianScales>());
            RegisterIngredientGroup(ItemID.Obsidian, ModContent.ItemType<ObsidianDust>());
            RegisterIngredientGroup(ItemID.CrimsonTigerfish, ModContent.ItemType<CrimsonScales>());
            RegisterIngredientGroup(ItemID.Bone, ModContent.ItemType<BoneFragments>());
            RegisterIngredientGroup(ItemID.BlackPearl, ModContent.ItemType<BlackPearlPowder>());
            RegisterIngredientGroup(ItemID.SpecularFish, ModContent.ItemType<SpecularScales>());
            RegisterIngredientGroup(ItemID.WhitePearl, ModContent.ItemType<WhitePearlPowder>());

            RegisterIngredientGroup(ItemID.FallenStar, ModContent.ItemType<StarJuice>());
            RegisterIngredientGroup(ItemID.Ebonkoi, ModContent.ItemType<BlackBile>());
            RegisterIngredientGroup(ItemID.FlarefinKoi, ModContent.ItemType<FieryBlood>());
            RegisterIngredientGroup(ItemID.VariegatedLardfish, ModContent.ItemType<FishOil>());
            RegisterIngredientGroup(ItemID.GlowingMushroom, ModContent.ItemType<GlowingMushroomJuice>());
            RegisterIngredientGroup(ItemID.Mushroom, ModContent.ItemType<MushroomJuice>());
            RegisterIngredientGroup(ItemID.Cactus, ModContent.ItemType<CactusJuice>());
            RegisterIngredientGroup(ItemID.ChaosFish, ModContent.ItemType<ChaosExtract>());
            RegisterIngredientGroup(ItemID.Hemopiranha, ModContent.ItemType<ScarletBlood>());
            RegisterIngredientGroup(ItemID.Sunflower, ModContent.ItemType<SunflowerOil>());

            RegisterIngredientGroup(ItemID.SharkFin, ModContent.ItemType<SharkScraps>());
            RegisterIngredientGroup(ItemID.Damselfish, ModContent.ItemType<FishFeathers>());
            RegisterIngredientGroup(ItemID.FrostMinnow, ModContent.ItemType<FishWool>());

            ArcheryLensGroup = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.Lens)}",
                ItemID.Lens,
                ItemID.BlackLens
            );

            RecipeGroup.RegisterGroup("AdvancedAlchemyLite:ArcheryLens", ArcheryLensGroup);
        }

        public override void AddRecipes()
        {
            Recipe.Create(ItemID.BlackLens)
                .AddIngredient(ItemID.Lens)
                .AddIngredient(ItemID.EssenceOfNight)
                .AddTile(TileID.DemonAltar)
                .Register();
        }

        public override void PostAddRecipes()
        {
            for (int i = 0; i < Recipe.numRecipes; i++)
            {
                Recipe recipe = Main.recipe[i];

                if (!PotionResults.Contains(recipe.createItem.type))
                    continue;

                foreach (KeyValuePair<int, RecipeGroup> entry in IngredientGroups)
                {
                    ReplaceIngredientWithGroup(recipe, entry.Key, entry.Value);
                }

                if (recipe.createItem.type == ItemID.ArcheryPotion)
                {
                    ReplaceIngredientWithGroup(recipe, ItemID.Lens, ArcheryLensGroup);
                }
            }
        }

        public override void Unload()
        {
            IngredientGroups.Clear();
            ArcheryLensGroup = null;
        }

        private static void RegisterIngredientGroup(int vanillaIngredientId, int processedIngredientId)
        {
            var group = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(vanillaIngredientId)}",
                vanillaIngredientId,
                processedIngredientId
            );

            string groupName = $"AdvancedAlchemyLite:ProcessedIngredient{ItemID.Search.GetName(vanillaIngredientId)}";

            RecipeGroup.RegisterGroup(groupName, group);
            IngredientGroups[vanillaIngredientId] = group;
        }

        private static void ReplaceIngredientWithGroup(Recipe recipe, int vanillaIngredientId, RecipeGroup group)
        {
            if (!recipe.TryGetIngredient(vanillaIngredientId, out Item ingredient))
                return;

            int stack = ingredient.stack;
            recipe.RemoveIngredient(vanillaIngredientId);
            recipe.AddRecipeGroup(group, stack);
        }
    }
}
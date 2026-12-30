using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Items.Masses;

namespace AdvancedAlchemyLite.Content.RecipeGroups
{
    public class FlowerMassRecipeSystem : ModSystem
    {
        public static RecipeGroup DaybloomGroup;
        public static RecipeGroup MoonglowGroup;
        public static RecipeGroup BlinkrootGroup;
        public static RecipeGroup DeathweedGroup;
        public static RecipeGroup WaterleafGroup;
        public static RecipeGroup FireblossomGroup;
        public static RecipeGroup ShiverthornGroup;

        private static readonly HashSet<int> PotionResults = new HashSet<int>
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

        public override void Unload()
        {
            DaybloomGroup = null;
            MoonglowGroup = null;
            BlinkrootGroup = null;
            DeathweedGroup = null;
            WaterleafGroup = null;
            FireblossomGroup = null;
            ShiverthornGroup = null;
        }

        public override void AddRecipeGroups()
        {
            DaybloomGroup = CreateGroup(ItemID.Daybloom, ModContent.ItemType<DaybloomMass>());
            MoonglowGroup = CreateGroup(ItemID.Moonglow, ModContent.ItemType<MoonglowMass>());
            BlinkrootGroup = CreateGroup(ItemID.Blinkroot, ModContent.ItemType<BlinkrootMass>());
            DeathweedGroup = CreateGroup(ItemID.Deathweed, ModContent.ItemType<DeathweedMass>());
            WaterleafGroup = CreateGroup(ItemID.Waterleaf, ModContent.ItemType<WaterleafMass>());
            FireblossomGroup = CreateGroup(ItemID.Fireblossom, ModContent.ItemType<FireblossomMass>());
            ShiverthornGroup = CreateGroup(ItemID.Shiverthorn, ModContent.ItemType<ShiverthornMass>());
        }

        private static RecipeGroup CreateGroup(int flowerId, int massId)
        {
            var group = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(flowerId)}",
                flowerId,
                massId
            );

            RecipeGroup.RegisterGroup(
                $"AdvancedAlchemyLite:{ItemID.Search.GetName(flowerId)}",
                group
            );

            return group;
        }

        public override void PostAddRecipes()
        {
            for (int i = 0; i < Recipe.numRecipes; i++)
            {
                Recipe recipe = Main.recipe[i];

                if (!PotionResults.Contains(recipe.createItem.type))
                    continue;

                ReplaceFlowerWithGroup(recipe, ItemID.Daybloom, DaybloomGroup);
                ReplaceFlowerWithGroup(recipe, ItemID.Moonglow, MoonglowGroup);
                ReplaceFlowerWithGroup(recipe, ItemID.Blinkroot, BlinkrootGroup);
                ReplaceFlowerWithGroup(recipe, ItemID.Deathweed, DeathweedGroup);
                ReplaceFlowerWithGroup(recipe, ItemID.Waterleaf, WaterleafGroup);
                ReplaceFlowerWithGroup(recipe, ItemID.Fireblossom, FireblossomGroup);
                ReplaceFlowerWithGroup(recipe, ItemID.Shiverthorn, ShiverthornGroup);
            }
        }

        private static void ReplaceFlowerWithGroup(Recipe recipe, int flowerId, RecipeGroup group)
        {
            if (!recipe.TryGetIngredient(flowerId, out Item ingredient))
                return;

            int stack = ingredient.stack;
            recipe.RemoveIngredient(flowerId);
            recipe.AddRecipeGroup(group, stack);
        }
    }
}
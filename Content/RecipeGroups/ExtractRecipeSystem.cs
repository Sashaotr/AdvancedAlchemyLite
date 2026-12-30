using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Items.Masses;
using AdvancedAlchemyLite.Content.Items.Extracts;

namespace AdvancedAlchemyLite.Content.RecipeGroups
{
	public class ExtractRecipeSystem : ModSystem
	{
		public static RecipeGroup BlinkrootGroup;
		public static RecipeGroup DaybloomGroup;
		public static RecipeGroup DeathweedGroup;
		public static RecipeGroup FireblossomGroup;
		public static RecipeGroup MoonglowGroup;
		public static RecipeGroup ShiverthornGroup;
		public static RecipeGroup WaterleafGroup;

		public override void Unload()
		{
			BlinkrootGroup = null;
			DaybloomGroup = null;
			DeathweedGroup = null;
			FireblossomGroup = null;
			MoonglowGroup = null;
			ShiverthornGroup = null;
			WaterleafGroup = null;
		}

		public override void AddRecipeGroups()
		{
			BlinkrootGroup = CreateGroup<BlinkrootMass, BlinkrootExtract>("Blinkroot");
			DaybloomGroup = CreateGroup<DaybloomMass, DaybloomExtract>("Daybloom");
			DeathweedGroup = CreateGroup<DeathweedMass, DeathweedExtract>("Deathweed");
			FireblossomGroup = CreateGroup<FireblossomMass, FireblossomExtract>("Fireblossom");
			MoonglowGroup = CreateGroup<MoonglowMass, MoonglowExtract>("Moonglow");
			ShiverthornGroup = CreateGroup<ShiverthornMass, ShiverthornExtract>("Shiverthorn");
			WaterleafGroup = CreateGroup<WaterleafMass, WaterleafExtract>("Waterleaf");
		}

		private static RecipeGroup CreateGroup<TMass, TExtract>(string name)
			where TMass : ModItem
			where TExtract : ModItem
		{
			var group = new RecipeGroup(
				() => $"{Language.GetTextValue("LegacyMisc.37")} {name}",
				ModContent.ItemType<TMass>(),
				ModContent.ItemType<TExtract>()
			);

			RecipeGroup.RegisterGroup(
				$"AdvancedAlchemyLite:{name}Extract",
				group
			);

			return group;
		}
	}
}
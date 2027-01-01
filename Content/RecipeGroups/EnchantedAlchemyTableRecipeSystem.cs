using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemyLite.Content.Tiles;

namespace AdvancedAlchemyLite.Content.RecipeGroups
{
    public class EnchantedAlchemyTablePlayer : ModPlayer
    {
        public bool NearEnchantedAlchemyTable { get; set; }

        public override void ResetEffects()
        {
            NearEnchantedAlchemyTable = false;
        }
    }

    public class EnchantedAlchemyTableRecipeSystem : ModSystem
    {
        public override void PostAddRecipes()
        {
            int enchantedTableType = ModContent.TileType<EnchantedAlchemyTableTile>();

            for (int i = 0; i < Recipe.numRecipes; i++)
            {
                Recipe recipe = Main.recipe[i];

                if (!recipe.HasTile(TileID.Bottles) && !recipe.HasTile(enchantedTableType))
                    continue;

                recipe.AddConsumeItemCallback(ConsumeIngredients);
            }
        }

        private static void ConsumeIngredients(Recipe recipe, int type, ref int amount)
        {
            Player player = Main.LocalPlayer;

            if (amount <= 0)
                return;

            int consumedAmount = 0;

            if (player.GetModPlayer<EnchantedAlchemyTablePlayer>().NearEnchantedAlchemyTable)
            {
                for (int i = 0; i < amount; i++)
                {
                    if (!Main.rand.NextBool(2))
                        consumedAmount++;
                }

                amount = consumedAmount;
                return;
            }

            if (player.alchemyTable)
            {
                for (int i = 0; i < amount; i++)
                {
                    if (!Main.rand.NextBool(3))
                        consumedAmount++;
                }

                amount = consumedAmount;
            }
        }
    }
}
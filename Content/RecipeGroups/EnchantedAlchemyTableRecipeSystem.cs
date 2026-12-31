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
            EnchantedAlchemyTablePlayer player = Main.LocalPlayer.GetModPlayer<EnchantedAlchemyTablePlayer>();

            if (!player.NearEnchantedAlchemyTable || amount <= 0)
                return;

            int originalAmount = amount;
            int consumedAmount = 0;

            if (Main.LocalPlayer.alchemyTable)
            {
                for (int i = 0; i < originalAmount; i++)
                {
                    if (Main.rand.Next(10) != 0)
                    {
                        consumedAmount++;
                    }
                }
            }
            else
            {
                for (int i = 0; i < originalAmount; i++)
                {
                    if (Main.rand.Next(5) >= 2)
                    {
                        consumedAmount++;
                    }
                }
            }

            amount = consumedAmount;
        }
    }
}
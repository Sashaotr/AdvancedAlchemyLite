using System;
using System.IO;
using System.Text;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AdvancedAlchemyLite.Content.RecipeGroups
{
    public class EnchantedAlchemyTableLogger : ModSystem
    {
        private static string LogDirectory =>
            Path.Combine(Main.SavePath, "Logs");

        private static string LogFilePath =>
            Path.Combine(LogDirectory, "AdvancedAlchemyLite_EnchantedAlchemyTable.log");

        public override void OnWorldLoad()
        {
            Mod.Logger.Info("Initializing enchanted alchemy table diagnostic log.");

            try
            {
                Directory.CreateDirectory(LogDirectory);

                if (!File.Exists(LogFilePath))
                {
                    File.WriteAllText(
                        LogFilePath,
                        "Advanced Alchemy Lite - Enchanted Alchemy Table Log" + Environment.NewLine,
                        Encoding.UTF8
                    );
                }

                Append($"SESSION START | {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} | World: {Main.worldName}");

                Mod.Logger.Info($"Enchanted alchemy table log created successfully: {LogFilePath}");
            }
            catch (Exception exception)
            {
                Mod.Logger.Error(
                    $"Failed to initialize enchanted alchemy table log. Target path: {LogFilePath}",
                    exception
                );
            }
        }

        public void LogIngredientConsumption(
            Recipe recipe,
            int ingredientType,
            int originalAmount,
            int consumedAmount,
            Player player,
            bool nearEnchantedTable
        )
        {
            try
            {
                string outputName = Lang.GetItemNameValue(recipe.createItem.type);
                string ingredientName = Lang.GetItemNameValue(ingredientType);

                Append(
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}" +
                    $" | RECIPE: {outputName} (Type: {recipe.createItem.type})" +
                    $" | INGREDIENT: {ingredientName} (Type: {ingredientType})" +
                    $" | AMOUNT BEFORE: {originalAmount}" +
                    $" | AMOUNT AFTER: {consumedAmount}" +
                    $" | SAVED: {originalAmount - consumedAmount}" +
                    $" | NearEnchantedAlchemyTable: {nearEnchantedTable}" +
                    $" | AlchemyTable: {player.alchemyTable}" +
                    $" | AdjTileBottles: {player.adjTile[TileID.Bottles]}" +
                    $" | World: {Main.worldName}"
                );
            }
            catch (Exception exception)
            {
                Mod.Logger.Error("Failed to write enchanted alchemy table log entry.", exception);
            }
        }

        private static void Append(string message)
        {
            File.AppendAllText(
                LogFilePath,
                message + Environment.NewLine,
                Encoding.UTF8
            );
        }
    }
}
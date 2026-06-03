using Terraria.ModLoader;
using Terraria.ID;
using Herts.Tilles.Paintings;

namespace Herts.Items
{
    internal class HetmanInSunsetPainting : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 32;  // Розміри іконки в інвентарі
            Item.height = 24;
            Item.maxStack = 1;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.rare = ItemRarityID.White;

            // Зв'язуємо предмет із створеним вище тайлом на стіні
            Item.createTile = ModContent.TileType<Tilles.Paintings.HetmanInSunsetPaintingTile>();
        }

    }
}
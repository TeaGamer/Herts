using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Herts.Tilles.Paintings
{
    internal class HetmanInSunsetPaintingTile : ModTile
    {

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;

            // Копіюємо базовий шаблон для настінних об'єктів (3х3)
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);

            // Підганяємо розміри під нашу картину 3x2
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 }; // Висота кожного з двох рядків

            TileObjectData.addTile(Type);

            // Додаємо відображення на міні-мапі (коричневий колір рамки + слово "Painting")
            AddMapEntry(new Color(120, 85, 60), Language.GetText("MapObject.Painting"));

            DustType = DustID.WoodFurniture; // Ефект дерев'яних трісок при демонтажі
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            // Drops the item when the painting is broken
            Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 48, 48, ModContent.ItemType<Items.HetmanInSunsetPainting>());
        }

    }
}

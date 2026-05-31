using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Herts.Items;

namespace Herts.Armor
{
    [AutoloadEquip(EquipType.Head)]
    internal class SerdyukKuchma : ModItem
    {
        public static readonly int AdditiveGenericDamageBonus = 20;
        public override void SetDefaults()
        {
            Item.width = 18; // Width of the item
            Item.height = 18; // Height of the item
            Item.value = Item.sellPrice(gold: 1); // How many coins the item is worth
            Item.rare = ItemRarityID.Green; // The rarity of the item
            Item.defense = 12; // The amount of defense the item will give when equipped
        }
        public override void UpdateEquip(Player player)
        {
            
            player.GetDamage(DamageClass.Ranged) += AdditiveGenericDamageBonus / 100f; 
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Jaw_of_zlyden>(10)
                .AddIngredient(ItemID.Silk, 10)
                .AddTile(TileID.Loom)
                .Register();
        }
    }
}

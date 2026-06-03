using Herts.Projectiles.MageProj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Herts.Weapons.Mage
{
    internal class PlatinumBartka : ModItem
    {
        public override void SetDefaults()
        {


            Item.width = 32;
            Item.height = 32;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.autoReuse = true;
            Item.scale = 1;
            Item.mana = 5;

            Item.DamageType = DamageClass.Magic;
            Item.damage = 10;
            Item.knockBack = 6;
            Item.crit = 25;
            Item.noMelee = false;

            Item.value = Item.buyPrice(silver: 50);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;

            Item.shoot = ModContent.ProjectileType<BartkaProjecttile>();
            Item.shootSpeed = 10;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Wood, 5);
            recipe.AddIngredient(ItemID.PlatinumBar, 20);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

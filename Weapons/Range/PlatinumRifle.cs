using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Herts.Weapons.Range
{
    internal class PlatinumRifle : ModItem
    {
        public override void SetDefaults()
        {
            
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.Green;
            
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = SoundID.DD2_BallistaTowerShot;
            
            Item.DamageType = DamageClass.Ranged;
            Item.damage = 14;
            Item.knockBack = 6f;
            Item.noMelee = true;
            
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 12f;
            Item.useAmmo = AmmoID.Bullet;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-10f, -2f);
        }
        public override bool? CanAutoReuseItem(Player player)
        {
            return false;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.PlatinumBar, 15);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

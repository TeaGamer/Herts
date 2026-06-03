using Herts.Projectiles.MageProj;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Herts.Weapons.Mage
{
    internal class IronBartka : ModItem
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

            Item.shoot = ModContent.ProjectileType<BartkaShot>();
            Item.shootSpeed = 10;
        }
        public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockBack)
        {
            Vector2 direction = Main.MouseWorld - player.Center;
            if (direction != Vector2.Zero)
            {
                direction.Normalize();
                direction *= Item.shootSpeed;
            }
            Projectile.NewProjectile(source, player.Center, direction, type, damage, knockBack, player.whoAmI);
            return false;
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        { 
            // 60 frames = 1 second 
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Wood, 5);
            recipe.AddIngredient(ItemID.IronBar, 20);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
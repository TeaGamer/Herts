using Herts.Projectiles.MelleProj;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Herts.Weapons.Melle
{
    internal class IchorSword : ModItem
    {

        public override void SetDefaults()
        {


            Item.width = 32;
            Item.height = 32;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.autoReuse = true;
            Item.scale = 2;

            Item.DamageType = DamageClass.Melee;
            Item.damage = 25;
            Item.knockBack = 6;
            Item.crit = 25;

            Item.value = Item.buyPrice(silver: 50);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;

            Item.shoot = ModContent.ProjectileType<IchorSwordShot>();
            Item.shootSpeed = 10;
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Ichor, 300); // 60 frames = 1 second 
        }
        
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Wood, 1);
            recipe.AddIngredient(ItemID.Ichor, 20);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
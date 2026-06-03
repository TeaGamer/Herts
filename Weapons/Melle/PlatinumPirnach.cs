using Herts.Projectiles.MelleProj;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Herts.Weapons.Melle
{
    internal class PlatinumPirnach : ModItem
    {

        public override void SetDefaults()
        {


            Item.width = 32;
            Item.height = 32;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.autoReuse = true;
            Item.scale = 2;

            Item.DamageType = DamageClass.Melee;
            Item.damage = 25;
            Item.knockBack = 10;
            Item.crit = 25;

            Item.value = Item.buyPrice(silver: 50);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            Dust.NewDust(target.position, target.width, target.height, DustID.SilverFlame, 0f, 0f, 0, default(Color), 1.5f);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Wood, 10);
            recipe.AddIngredient(ItemID.PlatinumBar, 20);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
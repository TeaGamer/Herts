using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Herts.Projectiles.MelleProj
{
    public class IchorSwordShot : ModProjectile
    {

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.damage = 10;
            Projectile.penetrate = 5;
            Projectile.timeLeft = 120;
            Projectile.light = 0.5f;
            Projectile.ignoreWater = false; // true slow douwn in water, false doesn't
            Projectile.tileCollide = true;
        }

        public override void AI()
        {
            if (Projectile.velocity != Vector2.Zero)
            {
                // Rotate clockwise 90 degrees to correct sprite orientation
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : 1;
            }

            int dust = Dust.NewDust(Projectile.Center, 1, 1, DustID.Ichor, 0f, 0f, 0, default(Color), 0f);
            Main.dust[dust].scale = (float)Main.rand.Next(10 , 15) * 0.035f ;
          
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Ichor, 120);
        }
    }
}

using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Herts.Dusts;

namespace Herts.Projectiles.MageProj
{
    public class BartkaShot : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
        }
        public override void SetDefaults()
        {
            Projectile.width = 64;
            Projectile.height = 64;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.damage = 10;
            Projectile.penetrate = 5;
            Projectile.timeLeft = 120;
            Projectile.light = 0.5f;
            Projectile.ignoreWater = false; // true slow douwn in water, false doesn't
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                // Or more compactly Projectile.frame = ++Projectile.frame % Main.projFrames[Type];
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }

            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : 1;
            }

            int dustSize = 24;
            Vector2 dustOffset = -Projectile.velocity.SafeNormalize(Vector2.Zero) * 40f;
            int dust = Dust.NewDust(Projectile.Center + dustOffset - new Vector2(dustSize / 2f, dustSize / 2f), dustSize, dustSize, ModContent.DustType<LightingParticle>(), 1f, 1f, 0, default(Color), 0f);
            Main.dust[dust].scale = (float)Main.rand.Next(20, 25) * 0.035f;
            Main.dust[dust].noGravity = false;

        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Electrified, 120);
        }
    }
}
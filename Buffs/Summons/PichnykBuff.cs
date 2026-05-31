using Herts.Projectiles.Minions;
using Terraria;
using Terraria.ModLoader;

namespace Herts.Buffs.Summons
{
    internal class PichnykBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<PichnykProjectile>()] > 0)
            {
                player.buffTime[buffIndex] = 18000;
                player.GetModPlayer<CalPlayer.UkrPlayer>().pichnyk = true;
            }
            else
            {
                player.GetModPlayer<CalPlayer.UkrPlayer>().pichnyk = false;
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
}

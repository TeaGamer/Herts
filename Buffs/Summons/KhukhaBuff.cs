using Herts.Projectiles.Minions;
using Terraria;
using Terraria.ModLoader;

namespace Herts.Buffs.Summons
{
    public class KhukhaBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<KhukhaProjectile>()] > 0)
            {
                player.buffTime[buffIndex] = 18000;
                player.GetModPlayer<CalPlayer.UkrPlayer>().khukha = true;
            }
            else
            {
                player.GetModPlayer<CalPlayer.UkrPlayer>().khukha = false;
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
}

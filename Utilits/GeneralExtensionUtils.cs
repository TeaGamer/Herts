using Terraria;
using Herts.CalPlayer;
using Terraria.ModLoader;

namespace HertsMod
{
    public static class GeneralExtensionUtils
    {
        public static UkrPlayer Herts(this Player player) => player.GetModPlayer<UkrPlayer>();
    }
}
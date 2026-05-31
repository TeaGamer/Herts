using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Creative;
using Terraria.GameContent.NetModules;
using Terraria.GameInput;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Net;
using Terraria.WorldBuilding;
using static Terraria.Main;
using static Terraria.ModLoader.ModContent;
using Herts.Projectiles.Minions;

namespace Herts.CalPlayer
{
    public partial class UkrPlayer : ModPlayer
    {
        #region Minions

        public bool khukha = false;

        public bool pichnyk = false;

        #endregion
        #region MinionsReset
        public override void ResetEffects()
        {
            khukha = false;

            pichnyk = false;
        }
        #endregion
    }

}
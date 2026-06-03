using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Herts.Items;

namespace Herts.NPCs.VanillaNPCOverrides.Bosses
{
    internal class QueenBee : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == NPCID.QueenBee)
            {
                ItemDropRule.Common(ModContent.ItemType<HetmanInSunsetPainting>(), chanceDenominator: 50, minimumDropped: 1, maximumDropped: 1);
                int chanceDenominator = 50; // 1 з 50 = 2% шанс

                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HetmanInSunsetPainting>(), chanceDenominator, 1, 1));
            }
        }
    }
}

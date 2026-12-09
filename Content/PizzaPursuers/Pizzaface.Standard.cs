using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace PizzaPanic.Content.PizzaPursuers;

public partial class Pizzaface : ModNPC
{
    public override void SetStaticDefaults()
    {
        NPCID.Sets.TrailingMode[NPC.type] = 4;
        NPCID.Sets.TrailCacheLength[NPC.type] = 3;
        Main.npcFrameCount[NPC.type] = 29;
        NPCID.Sets.BossBestiaryPriority.Add(NPC.type);
        NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, new NPCID.Sets.NPCBestiaryDrawModifiers()
        {
            Position = Vector2.UnitY * 40,
            PortraitScale = 0.9f,

        });

    }

    public override void SetDefaults()
    {
        NPC.width = 30;
        NPC.scale = 1f;
        NPC.height = 50;
        NPC.knockBackResist = 0f;
        NPC.Opacity = 1;
        NPC.lifeMax = 100000;
        NPC.aiStyle = -1;
        NPC.noTileCollide = true;
        NPC.dontTakeDamage = true;
        NPC.noGravity = true;
        NPC.BossBar = Main.BigBossProgressBar.NeverValid;

        if (NPC.IsABestiaryIconDummy)
        {
            NPC.lifeMax = 999999;
            NPC.damage = 999999;
            NPC.defense = 99999;
        }

        base.SetDefaults();
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        ContentSamples.NpcBestiaryRarityStars[ModContent.NPCType<Pizzaface>()] = 5;
        BestiaryUICollectionInfo info;
        if (NPC.active)
        {
            info.UnlockState = BestiaryEntryUnlockState.CanShowDropsWithDropRates_4;
        }
        bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
        {
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
            new FlavorTextBestiaryInfoElement($"Mods.{Mod.Name}.Bestiary.{Name}")
        });
    }

    public override bool CheckActive() => false;

    public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
    {
        boundingBox = new((int)NPC.Center.X - (140 / 2), (int)NPC.Center.Y - (130 / 2) - 16, 140, 130);
    }

    public override void BossHeadSlot(ref int index)
    {
        if (State == (int)StateEnum.DeathAnimation)
            index = -1;
    }
}

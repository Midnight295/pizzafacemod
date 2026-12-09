using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace PizzaPanic.Content.PizzaPursuers;

[AutoloadBossHead]
public partial class Pizzaface : ModNPC
{
    bool haslaughsoundbeenplayed;

    public ref float State => ref NPC.ai[0];

    public ref float Timer => ref NPC.ai[1];
    public ref float EffectTimer => ref NPC.ai[2];
    public enum StateEnum
    {   
        DeathAnimation = -2,
        SpawnAnimation = -1,
        Default,
        Haywire,
        Idle,

        NoTarget = 4
    }

    public override void OnSpawn(IEntitySource source)
    {
        //Main.BestiaryTracker.Kills.RegisterKill(NPC);
        State = (int)StateEnum.SpawnAnimation;
        base.OnSpawn(source);
    }

    public bool playedMovementSound = false;

    public static readonly SoundStyle MovementSound = new("PizzaPanic/Assets/Sounds/PizzafaceMoving");
    public static readonly SoundStyle HaywireMovementSound = new("PizzaPanic/Assets/Sounds/PizzafaceHaywire");
    public static readonly SoundStyle Explosion = new("PizzaPanic/Assets/Sounds/PizzafaceExplosion");
    public static readonly SoundStyle PizzafaceKill = new("PizzaPanic/Assets/Sounds/PizzafaceKill");

    public static readonly SoundStyle PizzafaceLaugh = new("PizzaPanic/Assets/Sounds/PizzafaceLaugh");

    /// <summary>
    /// Pizzaface's move speed.
    /// </summary>
    public static float StandardMovespeed => 5;

    /// <summary>
    /// Pizzaface's haywire move speed.
    /// </summary>
    public static float HaywireMovespeed => StandardMovespeed / 2f;
    public override void AI()
    {
        NPC.TargetClosest(false);
        Player player = Main.player[NPC.target];
        player.TryGetModPlayer<PizzafacePlayer>(out var p);

        State = (int)StateEnum.Default;

        if (player.dead || !player.active)
            State = (int)StateEnum.NoTarget;

        if (p.killedBoss)
            State = (int)StateEnum.DeathAnimation;

        switch ((StateEnum)State)
        {
            case StateEnum.DeathAnimation:
                {
                    NPC.damage = 0;
                    Timer++;

                    EffectTimer++;
                    if (EffectTimer > 25)
                        EffectTimer = 0;

                    if (Timer < 180)
                    {
                        NPC.velocity *= Vector2.Zero;
                        NPC.Center += Main.rand.NextVector2Circular(2, 2);
                        if (EffectTimer == 25)
                        {
                            SoundEngine.PlaySound(Explosion with { PauseBehavior = PauseBehavior.PauseWithGame },  NPC.Center);
                            if (!Main.dedServ)
                                Projectile.NewProjectile(NPC.GetSource_None(), NPC.Center + Main.rand.NextVector2Circular(50, 50), Vector2.Zero, ModContent.ProjectileType<Explosion>(), 0, 0, -1);
                        }
                    }
                    else if (Timer == 180)
                    {
                        SoundEngine.PlaySound(PizzafaceKill with { PauseBehavior = PauseBehavior.PauseWithGame }, NPC.Center);
                        NPC.velocity.Y = -13;
                    }
                    else
                    {
                        NPC.velocity.Y += 0.08f;
                        NPC.noGravity = false;

                        if (++EffectTimer == 25)
                        {
                            if (!Main.dedServ)
                                Projectile.NewProjectile(NPC.GetSource_None(), NPC.Center + Main.rand.NextVector2Circular(50, 50), Vector2.Zero, ModContent.ProjectileType<CloudPuff>(), 0, 0, Main.myPlayer);
                            EffectTimer = 0;
                        }

                        if (++NPC.localAI[3] >= 180)
                        {
                            NPC.active = false;
                        }
                    }
                } break;
            case StateEnum.SpawnAnimation:
                {
                    NPC.velocity *= Vector2.Zero;
                    NPC.damage = 0;

                    if (frameX == 1 && !haslaughsoundbeenplayed)
                    {
                        SoundEngine.PlaySound(PizzafaceLaugh with { Volume = 0.7f, PauseBehavior = PauseBehavior.PauseWithGame }, NPC.Center);
                        haslaughsoundbeenplayed = true;
                    }
                } break;

            case StateEnum.Default:
                {
                    NPC.damage = 1;

                    NPC.velocity = NPC.DirectionTo(player.Center) * StandardMovespeed;

                    if (!playedMovementSound)
                    {
                        playedMovementSound = true;
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(MovementSound with { IsLooped = true, PauseBehavior = PauseBehavior.PauseWithGame }, NPC.Center, delegate (ActiveSound s)
                            {
                                s.Position = NPC.Center;
                                if (Main.gameMenu || !NPC.active || State != (int)StateEnum.Default)
                                {
                                    playedMovementSound = false;
                                    return false;
                                }
                                return true;
                            });
                        }
                    }
                } break;

            case StateEnum.Haywire:
                {
                    NPC.velocity = NPC.DirectionTo(Main.LocalPlayer.Center) * HaywireMovespeed;

                    if (!playedMovementSound)
                    {
                        playedMovementSound = true;
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(HaywireMovementSound with { Volume = 0.15f, IsLooped = true, PauseBehavior = PauseBehavior.PauseWithGame }, NPC.Center, delegate (ActiveSound s)
                            {
                                s.Position = NPC.Center;
                                if (Main.gameMenu || !NPC.active || State != (int)StateEnum.Haywire)
                                {
                                    playedMovementSound = false;
                                    return false;
                                }
                                return true;
                            });
                        }
                    }
                    if (++EffectTimer >= 9)
                    {   
                        if (!Main.dedServ)
                            Projectile.NewProjectile(NPC.GetSource_None(), NPC.Center + Main.rand.NextVector2Circular(80, 80), new Vector2(0, NPC.velocity.Y), ModContent.ProjectileType<Heatpuff>(), 0, 0, Main.myPlayer, NPC.velocity.X);
                        EffectTimer = 0;
                    }
                } break;

            case StateEnum.Idle:
                {   
                    NPC.damage = 0;
                    NPC.velocity *= 0;
                } break;

            case StateEnum.NoTarget:
                {
                    NPC.velocity *= 0;
                    NPC.alpha += 2;

                    if (NPC.alpha > 255)
                    {
                        NPC.active = false;
                    }
                } break;
        }
    }
}

public class PizzafacePlayer : ModPlayer
{
    public bool killedBoss;

    public override void PostUpdate()
    {
        if (!NPC.AnyNPCs(ModContent.NPCType<Pizzaface>()))
            killedBoss = false;
    }
}

public class PizzafaceGlobalNPC : GlobalNPC
{
    public override void OnKill(NPC npc)
    {
        Main.LocalPlayer.TryGetModPlayer<PizzafacePlayer>(out var p);
        if (true) //dont delete pizzaface if pursuit
        {
            if (npc != null && npc.active && npc.boss)
            {   
                if (NPC.AnyNPCs(ModContent.NPCType<Pizzaface>()))
                    p.killedBoss = true;
            }
        }
    }
}
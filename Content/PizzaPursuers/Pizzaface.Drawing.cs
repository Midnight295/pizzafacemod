using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace PizzaPanic.Content.PizzaPursuers;

public partial class Pizzaface : ModNPC
{
    public int frameX, frameY;
    public override void FindFrame(int frameHeight)
    {
        //intro sequence

        switch ((StateEnum)State)
        {
            case StateEnum.DeathAnimation:
                {
                    if (frameX != 5)
                    {
                        frameX = 5;
                        frameY = 0;
                    }

                    if (++NPC.frameCounter >= 4)
                    {
                        NPC.frameCounter = 0;
                        if (frameY++ >= 7)
                            frameY = 0;
                    }
                } break;

            case StateEnum.SpawnAnimation:
                {
                    if (frameX == 1 && frameY >= 20)
                    {
                        State = (int)StateEnum.Default;
                    }

                    if (++NPC.frameCounter >= 4)
                    {
                        NPC.frameCounter = 0;
                        frameY++;
                        if (frameY >= 7 && frameX == 0)
                        {
                            frameY = 0;
                            frameX = 1;
                        }
                    }
                }
                break;

            case StateEnum.Default:
                {
                    if (frameX != 2)
                    {
                        frameX = 2;
                        frameY = 0;
                    }

                    if (++NPC.frameCounter >= 4)
                    {
                        NPC.frameCounter = 0;
                        if (frameY++ >= 15)
                            frameY = 0;
                    }

                } break;

            case StateEnum.Haywire:
                {
                    if (frameX != 3)
                    {
                        frameX = 3;
                        frameY = 0;
                    }

                    if (++NPC.frameCounter >= 4)
                    {
                        NPC.frameCounter = 0;
                        if (frameY++ >= 7)
                            frameY = 0;
                    }
                } break;

            case StateEnum.Idle:
                {
                    if (frameX != 4)
                    {
                        frameX = 4;
                        frameY = 0;
                    }

                    if (++NPC.frameCounter >= 4)
                    {
                        NPC.frameCounter = 0;
                        if (frameY++ >= 8)
                            frameY = 0;
                    }
                } break;
        }
    }

    public override bool PreDraw(SpriteBatch sb, Vector2 screenPos, Color drawColor)
    {
        Texture2D texture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
        Rectangle rectangle = new(210 * frameX, 178 * frameY, 210, 178);
        Vector2 origin = rectangle.Size() / 2f;

        float opacity = 0.5f;//MathHelper.Lerp(1, 0, ++afterimagetimer * 0.01f);

        if (opacity <= 0)
            opacity = 1;
        
        if (State >= (int)StateEnum.Default)
        {
            for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                if (State != (int)StateEnum.DeathAnimation)
                {
                    Color afterimageColor = Color.DarkRed;
                    afterimageColor *= (float)(NPCID.Sets.TrailCacheLength[NPC.type] - i) / NPCID.Sets.TrailCacheLength[NPC.type];
                    Vector2 afterimagePos = NPC.oldPos[i] + NPC.Size / 2 - screenPos - new Vector2(0, 16);
                    float afterimageRotation = NPC.oldRot[i];
                    Main.EntitySpriteDraw(texture, afterimagePos, rectangle, afterimageColor * opacity, afterimageRotation, origin, NPC.scale, SpriteEffects.None, 0);
                }

            }
        }

        Vector2 position = NPC.Center - screenPos - new Vector2(0, 16);

        DrawData data = new(texture, position, rectangle, Color.White, NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0);
        Main.EntitySpriteDraw(data);
        return false;
    }
}

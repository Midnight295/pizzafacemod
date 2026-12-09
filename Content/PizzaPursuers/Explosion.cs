using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace PizzaPanic.Content.PizzaPursuers;

public class Explosion : ModProjectile
{
    public override void SetStaticDefaults()
    {
        Main.projFrames[Projectile.type] = 17;
    }
    public override void SetDefaults()
    {
        Projectile.width = 50;
        Projectile.height = 50;
        Projectile.hostile = false;
        Projectile.damage = 0;
        Projectile.friendly = false;
        Projectile.scale = 0.8f;
    }

    public override void AI()
    {
        if (++Projectile.frameCounter >= 2)
        {
            Projectile.frameCounter = 0;
            if (++Projectile.frame > Main.projFrames[Projectile.type])
                Projectile.Kill();
        }
        Projectile.velocity *= 0;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Texture2D texture = TextureAssets.Projectile[Type].Value;
        Vector2 position = Projectile.Center - Main.screenPosition;

        Rectangle rect = new(0, 250 * Projectile.frame, 250, 250);
        Vector2 origin = rect.Size() / 2f;

        DrawData explosion = new(texture, position, rect, Color.White, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
        Main.EntitySpriteDraw(explosion);

        return false;
    }
}

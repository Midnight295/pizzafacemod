using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace PizzaPanic.Content.PizzaPursuers;

public class Heatpuff : ModProjectile
{
    public override void SetStaticDefaults()
    {
        Main.projFrames[Projectile.type] = 12;
    }
    public override void SetDefaults()
    {
        Projectile.width = 50;
        Projectile.height = 50;
        Projectile.hostile = false;
        Projectile.damage = 0;
        Projectile.friendly = false;
        Projectile.scale = Main.rand.NextFloat(0.8f, 1.2f);
        Projectile.tileCollide = false;
    }

    public override void AI()
    {
        if (++Projectile.frameCounter >= 5)
        {
            Projectile.frameCounter = 0;
            if (++Projectile.frame > Main.projFrames[Projectile.type])
                Projectile.Kill();
        }
        Projectile.velocity += new Vector2(0, -0.25f);
        Projectile.position.X += Projectile.ai[0];
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace PizzaPanic.Content.PizzaPursuers;

public class CloudPuff : ModProjectile
{
    public override void SetStaticDefaults()
    {
        Main.projFrames[Projectile.type] = 14;
    }
    public override void SetDefaults()
    {
        Projectile.width = 50;
        Projectile.height = 50;
        Projectile.hostile = false;
        Projectile.damage = 0;
        Projectile.friendly = false;
    }

    public override void AI()
    {
        if (++Projectile.frameCounter >= 5)
        {
            Projectile.frameCounter = 0;
            if (++Projectile.frame > Main.projFrames[Projectile.type])
                Projectile.Kill();
        }
        Projectile.velocity *= 0;
    }
}

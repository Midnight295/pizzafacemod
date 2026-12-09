using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader.Config;

namespace PizzaPanic.Core.Configs;

public class ClientConfig : ModConfig
{
    public static ClientConfig Instance;
    public override void OnLoaded() => Instance = this;
    public override ConfigScope Mode => ConfigScope.ClientSide;
    public const string ModName = "PizzaPanic";

    [Header("PizzaPanic")]
    [DefaultValue(false)]
    public bool Lap2Skip;

    [Header("Music")]
    [DefaultValue(0)]
    [DrawTicks]        
    public CharacterNames LapThemes;

    //[Header("PizzaPursuit")]
    //[DefaultValue(false)]
    //public bool Pursuit;
}

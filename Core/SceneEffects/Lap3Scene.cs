using PizzaPanic.Content.PizzaPursuers;
using PizzaPanic.Core.Configs;
using Terraria;
using Terraria.ModLoader;

namespace PizzaPanic.Core.SceneEffects;

public class Lap3Scene : ModSceneEffect
{
    public string LapThemeStyle;

    public void ConfigNames()
    {
        if (ClientConfig.Instance.LapThemes == CharacterNames.Peppino)
        {
            LapThemeStyle = "Peppino";
        }

        if (ClientConfig.Instance.LapThemes == CharacterNames.Noise)
        {
            LapThemeStyle = "Noise";
        }

        if (ClientConfig.Instance.LapThemes == CharacterNames.Pizzelle)
        {
            LapThemeStyle = "Pizzelle";
        }
    }
    public override int Music => MusicLoader.GetMusicSlot("PizzaPanic/Assets/Music/Lap3" + LapThemeStyle);
    public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
    public override bool IsSceneEffectActive(Player player)
    {
        ConfigNames();
        if (ClientConfig.Instance.LapThemes != CharacterNames.Off && NPC.AnyNPCs(ModContent.NPCType<Pizzaface>()))
        {
            return true;
        }

        return false;
    }
}

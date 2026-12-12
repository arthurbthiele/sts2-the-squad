using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;

namespace TheSquad;

// The character select panel shows the first starting relic and its description. There's no room to describe six.
[HarmonyPatch(typeof(NCharacterSelectScreen), nameof(NCharacterSelectScreen.SelectCharacter))]
public static class ShowAllStartingRelicsPatch
{
    private const string RELICS_TITLE = "Everyone's starting relics";

    public static void Postfix(
        NCharacterSelectButton charSelectButton,
        RichTextLabel ____relicTitle,
        RichTextLabel ____relicDescription,
        TextureRect ____relicIcon,
        TextureRect ____relicIconOutline)
    {
        if (charSelectButton.IsLocked || charSelectButton.Character is not Squad) return;

        ____relicTitle.Text = RELICS_TITLE;
        ____relicDescription.Text = string.Empty;
        ____relicIcon.Texture = SplicedTexture.Get("startingRelic", (character) => character.StartingRelics[0].Icon);
        ____relicIconOutline.Texture = SplicedTexture.Get(
            "startingRelicOutline",
            (character) => character.StartingRelics[0].IconOutline);
    }
}

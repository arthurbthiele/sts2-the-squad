using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace TheSquad;

[ModInitializer(nameof(Initialize))]
public static class Plugin
{
    private const string HARMONY_ID = "TheSquad";

    // Patched one class at a time because Harmony's PatchAll gives up at the first class that no longer fits the
    // game, which after a game update would silently take every later patch down with it.
    public static void Initialize()
    {
        var harmony = new Harmony(HARMONY_ID);
        var patchClasses = AccessTools.GetTypesFromAssembly(typeof(Plugin).Assembly)
            .Where((type) => type.HasHarmonyAttribute());

        foreach (var patchClass in patchClasses)
        {
            try
            {
                harmony.CreateClassProcessor(patchClass).Patch();
            }
            catch (Exception exception)
            {
                Log.Error($"[TheSquad] Couldn't apply {patchClass.Name}, so part of the mod won't work: {exception}");
            }
        }
    }
}

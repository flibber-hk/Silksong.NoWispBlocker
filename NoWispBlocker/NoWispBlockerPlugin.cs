using BepInEx;
using HarmonyLib;
using MonoMod.RuntimeDetour;
using System;

namespace NoWispBlocker;

// TODO - adjust the plugin guid as needed
[BepInAutoPlugin(id: "io.github.flibber-hk.nowispblocker")]
public partial class NoWispBlockerPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        new Hook(
            AccessTools.Method(typeof(ActivateIfPlayerdataFalse), nameof(ActivateIfPlayerdataFalse.Start)),
            (Action<ActivateIfPlayerdataFalse> orig, ActivateIfPlayerdataFalse self) =>
            {
                if (self.gameObject.scene.name == "Greymoor_06" && self.boolName == nameof(PlayerData.hasDoubleJump))
                {
                    self.gameObject.SetActive(false);
                    if (self.objectToActivate)
                    {
                        self.objectToActivate.SetActive(false);
                    }
                }
                else
                {
                    orig(self);
                }
            });
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
}

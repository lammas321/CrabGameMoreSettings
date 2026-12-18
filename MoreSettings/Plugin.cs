using BepInEx;
using BepInEx.IL2CPP;
using CrabDevKit.Utilities;
using HarmonyLib;
using System;
using System.Globalization;
using UnityEngine;

namespace MoreSettings;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("lammas123.CrabDevKit", ">=1.5.0")]
public sealed class MoreSettings : BasePlugin
{
    internal static MoreSettings Instance { get; private set; }

    internal MoreSettingsSave save;


    public override void Load()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        Instance = this;

        //ClassInjector.RegisterTypeInIl2Cpp<Rainbow>();

        CrabUi.SettingsCreated += SettingsRows.Add;
        CrabUi.PlayerWindowCreated += PlayerListControls.AddToWindow;
        CrabUi.PlayerRowCreated += PlayerListControls.AddToRow;

        Harmony harmony = new(MyPluginInfo.PLUGIN_NAME);
        harmony.PatchAll(typeof(Patches));

        Log.LogInfo($"Initialized [{MyPluginInfo.PLUGIN_NAME} {BuildInfo.VERSION}]");
    }
}

[Serializable]
public sealed class MoreSettingsSave
{
    public bool recentlyPlayed = false;
    public int alternativeJump = (int)KeyCode.Space;
    public bool holdJump = false;
    public bool holdSprint = true;
    public int alternativeCrouch = (int)KeyCode.C;
    public bool holdInteract = false;
    public bool holdAttack = false;
    public string microphone = string.Empty;
}

/*public sealed class Rainbow : MonoBehaviour
{
    public float duration = 1f;
    private Renderer renderer;

    public void Start()
    {
        renderer = GetComponent<Renderer>();
    }

    public void Update()
    {
        float hue = Mathf.Repeat(Time.time / duration, 1f);
        Color rainbowColor = Color.HSVToRGB(hue, 1f, 1f);

        if (renderer != null)
            renderer.material.color = rainbowColor;
    }
}*/
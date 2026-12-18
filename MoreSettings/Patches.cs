using BepInEx.IL2CPP.Utils;
using HarmonyLib;
using SteamworksNative;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;
using static MoreSettings.MoreSettings;

namespace MoreSettings;

internal static class Patches
{
    //   Anti Bepinex detection (Thanks o7Moon: https://github.com/o7Moon/CrabGame.AntiAntiBepinex)
    [HarmonyPatch(typeof(EffectManager), nameof(EffectManager.Method_Private_Void_GameObject_Boolean_Vector3_Quaternion_0))] // Ensures effectSeed is never set to 4200069 (if it is, modding has been detected)
    [HarmonyPatch(typeof(LobbyManager), nameof(LobbyManager.Method_Private_Void_0))] // Ensures connectedToSteam stays false (true means modding has been detected)
    // [HarmonyPatch(typeof(Deobf_MenuSnowSpeedModdingDetector), nameof(Deobf_MenuSnowSpeedModdingDetector.Method_Private_Void_0))] // Would ensure snowSpeed is never set to Vector3.zero (though it is immediately set back to Vector3.one due to an accident on Dani's part lol)
    [HarmonyPrefix]
    internal static bool PreBepinexDetection()
        => false;


    // Toggle sprint, alt crouch key, alt jump key, and hold to jump
    internal static bool sprintToggled = true;
    [HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.SetInput))]
    [HarmonyPrefix]
    internal static void PrePlayerMovementSetInput(ref bool param_2, ref bool param_3, ref bool param_4)
    {
        if (!Instance.save.holdSprint)
        {
            if (Input.GetKeyDown((KeyCode)InputManager.sprint))
                sprintToggled = !sprintToggled;
            param_4 = sprintToggled;
        }

        if (PersistentPlayerData.frozen || PersistentPlayerData.hnsFrozen)
            return;
        
        if (CurrentSettings.holdCrouch)
            param_2 = param_2 || PlayerInput.CheckInput(Instance.save.alternativeCrouch);
        else if (PlayerInput.CheckInputDown(Instance.save.alternativeCrouch))
        {
            PlayerInput.Instance.crouching = !PlayerInput.Instance.crouching;
            param_2 = PlayerInput.Instance.crouching;
        }
        
        if (Instance.save.holdJump)
            param_3 = PlayerInput.CheckInput(InputManager.jump) || PlayerInput.CheckInput(Instance.save.alternativeJump);
        else
            param_3 = param_3 || PlayerInput.CheckInputDown(Instance.save.alternativeJump);
    }

    // Hold to use items
    internal static bool checkingInteract = false;
    internal static bool checkingLeftClick = false;
    [HarmonyPatch(typeof(PlayerInput), nameof(PlayerInput.NotFrozenInput))]
    [HarmonyPrefix]
    internal static void PrePlayerInputNotFrozenInput(PlayerInput __instance)
    {
        if (!__instance.playerMovement)
            return;

        checkingInteract = true;
        checkingLeftClick = true;
    }


    internal static float lastAttack = 0f;
    [HarmonyPatch(typeof(Input), nameof(Input.GetKeyDown), [typeof(KeyCode)])]
    [HarmonyPrefix]
    internal static bool PreInputGetKeyDown(ref bool __result, KeyCode key)
    {
        if (checkingInteract && key == (KeyCode)InputManager.interact)
        {
            checkingInteract = false;
            if (Instance.save.holdInteract)
            {
                __result = Input.GetKey((KeyCode)InputManager.interact);
                return false;
            }
            return true;
        }

        if (checkingLeftClick && key == (KeyCode)InputManager.leftClick)
        {
            checkingLeftClick = false;
            if (Instance.save.holdAttack)
            {
                if (PlayerInput.Instance.playerInventory.currentItem != null)
                {
                    if (!PlayerInput.Instance.playerInventory.currentItem.GetComponent<ItemPrefab>().field_Protected_Boolean_0)
                        return true;

                    if (Input.GetKeyDown(key))
                    {
                        lastAttack = Time.time;
                        return true;
                    }

                    if (Time.time - lastAttack < 0.2f)
                        return true;
                }

                __result = Input.GetKey((KeyCode)InputManager.leftClick);
                if (PlayerInput.Instance.playerInventory.currentItem != null && __result)
                    lastAttack = Time.time;

                return false;
            }
            return true;
        }

        return true;
    }


    // Makes all items 'automatic' so that holding down PlayerKeybinds.leftClick works
    [HarmonyPatch(typeof(ItemManager), nameof(ItemManager.Awake))]
    [HarmonyPostfix]
    internal static void PostItemManagerAwake()
    {
        foreach (ItemData itemData in ItemManager.idToItem.Values)
            if (itemData.gunComponent != null)
                itemData.gunComponent.automatic = true;
    }


    [HarmonyPatch(typeof(DissonanceManager), nameof(DissonanceManager.Start))]
    [HarmonyPostfix]
    internal static void PostDissonanceManagerStart(DissonanceManager __instance)
    {
        if (__instance != DissonanceManager.Instance)
            return;

        DissonanceManager.Instance.comms.prop_String_1 = Instance.save.microphone;
    }

    // Manage the save for MoreSettings
    [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.Load))]
    [HarmonyPrefix]
    internal static void PreSaveManagerLoad()
    {
        if (PlayerPrefs.HasKey("moreSettingsSave"))
        {
            XmlSerializer xmlSerializer = new(typeof(MoreSettingsSave));
            StringReader stringReader = new(PlayerPrefs.GetString("moreSettingsSave"));
            Instance.save = (MoreSettingsSave)xmlSerializer.Deserialize(stringReader);
        }

        Instance.save ??= new();
    }
    [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.NewSave))]
    [HarmonyPrefix]
    internal static void PreSaveManagerNewSave()
        => Instance.save = new();
    [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.Save))]
    [HarmonyPrefix]
    internal static void PreSaveManagerSave()
    {
        XmlSerializer xmlSerializer = new(typeof(MoreSettingsSave));
        StringWriter stringWriter = new();
        xmlSerializer.Serialize(stringWriter, Instance.save);
        PlayerPrefs.SetString("moreSettingsSave", stringWriter.ToString());
    }


    // Who's talking? Player list
    [HarmonyPatch(typeof(PlayerList), nameof(PlayerList.Awake))]
    [HarmonyPostfix]
    internal static void PostPlayerListAwake(PlayerList __instance)
    {
        __instance.StartCoroutine(PlayerListControls.CoroShowWhoIsTalking());
    }



    [HarmonyPatch(typeof(SteamManager), nameof(SteamManager.Method_Private_Void_LobbyEnter_t_PDM_1))]
    [HarmonyPostfix]
    internal static void PostSteamManagerLobbyEnter(LobbyEnter_t param_1)
    {
        if (!Instance.save.recentlyPlayed)
            return;

        CSteamID currentLobby = SteamManager.Instance.currentLobby;
        if (param_1.m_ulSteamIDLobby != currentLobby.m_SteamID)
            return;

        int members = SteamMatchmaking.GetNumLobbyMembers(currentLobby);
        for (int i = 0; i < members; i++)
        {
            CSteamID steamId = SteamMatchmaking.GetLobbyMemberByIndex(currentLobby, i);
            SteamFriends.SetPlayedWith(steamId);
        }
    }

    [HarmonyPatch(typeof(SteamManager), nameof(SteamManager.Method_Private_Void_LobbyChatUpdate_t_PDM_3))]
    [HarmonyPostfix]
    internal static void PostSteamManagerPlayerJoinOrLeave(LobbyChatUpdate_t param_1)
    {
        if (!Instance.save.recentlyPlayed)
            return;

        CSteamID currentLobby = SteamManager.Instance.currentLobby;
        if (param_1.m_ulSteamIDLobby != currentLobby.m_SteamID)
            return;

        CSteamID steamId = new(param_1.m_ulSteamIDUserChanged);
        SteamFriends.SetPlayedWith(steamId);
    }

    [HarmonyPatch(typeof(SteamMatchmaking), nameof(SteamMatchmaking.LeaveLobby))]
    [HarmonyPrefix]
    internal static void PreSteamMatchmakingLeaveLobby(CSteamID steamIDLobby)
    {
        if (!Instance.save.recentlyPlayed)
            return;

        CSteamID currentLobby = SteamManager.Instance.currentLobby;
        if (steamIDLobby != currentLobby)
            return;

        int members = SteamMatchmaking.GetNumLobbyMembers(currentLobby);
        for (int i = 0; i < members; i++)
        {
            CSteamID steamId = SteamMatchmaking.GetLobbyMemberByIndex(currentLobby, i);
            SteamFriends.SetPlayedWith(steamId);
        }
    }
}
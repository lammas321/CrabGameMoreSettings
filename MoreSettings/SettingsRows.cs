using CrabDevKit.Utilities;
using SteamworksNative;
using UnityEngine;
using static MoreSettings.MoreSettings;

namespace MoreSettings;

internal static class SettingsRows
{
    internal static void Add(CrabMenu settings)
    {
        AddGameplayRows(settings.GetCategory("Gameplay"));
        AddControlsRows(settings.GetCategory("Controls"));
        AddMicrophoneRow(settings.GetCategory("Audio"));
    }


    private static void AddGameplayRows(CrabCategory gameplay)
    {
        gameplay.AddToggle("Enable Recently Played With", Instance.save.recentlyPlayed, at: Place.After("Streamer Mode")).Changed += value =>
        {
            Instance.save.recentlyPlayed = value;
            SaveManager.Instance.Save();

            if (value)
                SetPlayedWithCurrentLobby();
        };
    }

    private static void AddControlsRows(CrabCategory controls)
    {
        controls.AddKeybind("Jump (Alternative)", (KeyCode)Instance.save.alternativeJump, at: Place.After("Jump")).Changed += value =>
        {
            Instance.save.alternativeJump = (int)value;
            SaveManager.Instance.Save();
        };

        controls.AddToggle("Hold to jump", Instance.save.holdJump, at: Place.After("Jump (Alternative)")).Changed += value =>
        {
            Instance.save.holdJump = value;
            SaveManager.Instance.Save();
        };

        controls.AddToggle("Hold to sprint", Instance.save.holdSprint, at: Place.After("Sprint")).Changed += value =>
        {
            Instance.save.holdSprint = value;
            SaveManager.Instance.Save();
        };

        controls.AddKeybind("Crouch / Slide (Alternative)", (KeyCode)Instance.save.alternativeCrouch, at: Place.After("Crouch / Slide")).Changed += value =>
        {
            Instance.save.alternativeCrouch = (int)value;
            SaveManager.Instance.Save();
        };

        controls.AddToggle("Hold to interact", Instance.save.holdInteract, at: Place.After("Interact")).Changed += value =>
        {
            Instance.save.holdInteract = value;
            SaveManager.Instance.Save();
        };

        controls.AddToggle("Hold to attack", Instance.save.holdAttack, at: Place.After("Right Click / Build")).Changed += value =>
        {
            Instance.save.holdAttack = value;
            SaveManager.Instance.Save();
        };
    }

    private static void AddMicrophoneRow(CrabCategory audio)
    {
        audio.GetSetting("Input Device").GameObject.SetActive(false);

        MicDropDown unusedDropdown = audio.GetSetting("Microphone").GameObject.GetComponent<MicDropDown>();
        string[] microphones = [.. unusedDropdown.field_Private_List_1_String_0.ToArray()];
        if (microphones.Length == 0)
            return;

        int selectedMicrophone = System.Array.IndexOf(microphones, Instance.save.microphone);
        audio.AddDropdown("Microphone", microphones, selectedMicrophone, hasApplyButton: true).Applied += index =>
        {
            Instance.save.microphone = microphones[index];
            DissonanceManager.Instance.comms.prop_String_1 = microphones[index];
            SaveManager.Instance.Save();
        };
    }


    private static void SetPlayedWithCurrentLobby()
    {
        CSteamID currentLobby = SteamManager.Instance.currentLobby;
        if (currentLobby == CSteamID.Nil)
            return;

        int members = SteamMatchmaking.GetNumLobbyMembers(currentLobby);
        for (int index = 0; index < members; index++)
            SteamFriends.SetPlayedWith(SteamMatchmaking.GetLobbyMemberByIndex(currentLobby, index));
    }
}
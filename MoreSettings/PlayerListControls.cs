using CrabDevKit.Utilities;
using SteamworksNative;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VoicePlayback = InterfacePrivateAbstractBoSiBoVoVeBoVoQuObVoUnique;
using VoicePlayerState = ObjectPublicAbstractObStAc12ObAc1BoStUnique;

namespace MoreSettings;

internal static class PlayerListControls
{
    private const float TalkingCheckInterval = 0.1f;
    private const float MaximumVolume = 300f;

    private static readonly Color ProfileButtonColor = new(0.25f, 0.25f, 0.75f);

    private static readonly Dictionary<CrabPlayerRow, CrabPlayerIcon> _talkingIcons = [];


    internal static void AddToWindow(CrabPlayerWindow window)
    {
        CrabSlider volume = window.AddSlider("Volume", 100f, 0f, MaximumVolume, unit: "%");
        window.Opened += () =>
        {
            VoicePlayback playback = FindPlayback(window.ClientId);
            volume.Setting.IsEnabled = playback != null;
            volume.Value = (playback?.prop_Single_0 ?? 1f) * 100f;
        };
        volume.Changed += value =>
        {
            VoicePlayback playback = FindPlayback(window.ClientId);
            if (playback != null)
                playback.prop_Single_0 = value / 100f;
        };

        CrabButton profile = window.AddButton("Profile");
        profile.Color = ProfileButtonColor;
        profile.Pressed += () => SteamFriends.ActivateGameOverlayToUser("steamid", new(window.ClientId));
    }

    internal static void AddToRow(CrabPlayerRow row)
    {
        Texture microphone = StatusUI.Instance.hpCircle.transform.parent.GetChild(2).GetChild(0).GetComponent<RawImage>().texture;
        CrabPlayerIcon icon = row.AddIcon(microphone);
        icon.IsVisible = IsTalking(row.ClientId);

        _talkingIcons.Add(row, icon);
        row.Removed += () => _talkingIcons.Remove(row);
    }

    internal static IEnumerator CoroShowWhoIsTalking()
    {
        while (true)
        {
            yield return new WaitForSeconds(TalkingCheckInterval);

            if (PlayerList.Instance.parent.activeInHierarchy)
                foreach (var (row, icon) in _talkingIcons)
                    icon.IsVisible = IsTalking(row.ClientId);
        }
    }


    private static VoicePlayerState FindVoice(ulong clientId)
        => DissonanceManager.Instance.comms.FindPlayer(clientId.ToString());

    private static VoicePlayback FindPlayback(ulong clientId)
        => FindVoice(clientId)?.prop_InterfacePrivateAbstractBoSiBoVoVeBoVoQuObVoUnique_0;

    private static bool IsTalking(ulong clientId)
        => FindVoice(clientId)?.prop_Boolean_1 == true;
}
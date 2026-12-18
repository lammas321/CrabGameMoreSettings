Depends on [CrabDevKit](https://thunderstore.io/c/crab-game/p/lammas123/CrabDevKit/). Mod managers install it for you, but if you install mods by hand, get its latest version too.

## Additional Controls
- Alternate (extra) keybind options for jump and crouch.
- Hold to jump, allows you to hold the jump button to continuously jump (the same as holding jump in Minecraft).
- Hold to sprint (enabled by default), when disabled, the sprint key will become a toggle, the same way disabling hold to crouch makes it a toggle.
- Hold to interact, makes holding the interact button interact with whatever you're looking at continuously without needing to spam it (the same as holding the interact key on interactables in Minecraft, yes I used a Minecraft comparison a second time).
- and Hold to attack, makes holding the attack button continuously punch when holding nothing, swing when holding a melee weapon, fire when holding a gun, and throw when holding a snowball.

It should be noted that hold to jump, interact, and sprint all respect the vanilla game's cooldowns, meaning you cannot...
-  Press the ready button more than once per second (1 second cooldown)
-  Punch more than twice per second (0.5 second cooldown)
-  Use items during their swing/fire/throw cooldowns
-  Etc.

## Microphone Selector
You can now pick your microphone from in game without having to change your computer's default and restarting the game!

## Voice Chat Indicator
Though this isn't a setting per se, in the TAB menu you will now see microphone icons next to anyone that is currently talking (has sound coming through their microphone in audible range of you).

![Voice Chat Indicator](https://github.com/user-attachments/assets/21041e66-c273-4c0f-bbaf-0976dcf918a0)

This can be helpful to find and identify mic spammers in larger/packed lobbies faster and mute or kick them!

## Individual Volume Sliders
When clicking the three dots next to a player's name in the Tab menu, you may adjust that player's volume between 0% and 300%!

## Steam Profile Viewer
Additionally in the Tab menu, you can select "Profile" to open the Steam Overlay and view another player's Steam profile.

## Found a problem?
Let me know by opening an issue on [GitHub](https://github.com/lammas321/CrabGameMoreSettings/issues), or by reaching out to me (`@lammas123`) in the [CrabGame+ Discord](https://discord.gg/jBGMZqndT3), with:
- What happened, and what you were doing at the time.
- `BepInEx/LogOutput.log` from that session. It's overwritten the next time you start the game, so grab it first.
- Which other mods you have installed.
- If the game crashed, the newest folder in `%TEMP%\Dani\Crab Game\Crashes`.

These files can contain your Windows username and players' Steam names, so send them to me privately on Discord if you'd rather not post them.

Parts of MoreSettings's code were written with the help of AI (Claude). I decide what it does and how it should work, review the code myself, and test it thoroughly in game before releasing it.
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using TooltipAttribute = HutongGames.PlayMaker.TooltipAttribute;
using GenericVariableExtension;
using TeamCherry.Localization;
using FifthChorus.Util;
using FifthChorus.Patches.FSM;
using FifthChorus.Patches;
using BepInEx.Configuration;

namespace FifthChorus
{
    [BepInPlugin("com.prodigg.fifthchorus", "Fifth Chorus", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private const string HARMONY_ID = "com.prodigg.fifthchorus";
        internal static ManualLogSource Log;
        private static Harmony _rootHarmony;

        internal static ConfigEntry<KeyboardShortcut> PracticeMenuKey;

        private void Awake()
        {
            Log = Logger;

            // init central logger
            ModLog.Init(
                Logger,
                allowedTypes: null, // all types allowed
                disabledLevels: null
            );

            ModLog.Info<Plugin>("Fifth Chorus mod initializing...");

            PracticeMenuKey = Config.Bind("Controls", "Open Fifth Chorus Menu", new KeyboardShortcut(KeyCode.F6), "Open/close the Fifth Chorus Menu.");
            var uiHost = new GameObject("FifthChorusUIHost");
            GameObject.DontDestroyOnLoad(uiHost);
            uiHost.AddComponent<UI.FifthChorusMenu>();

            ModLog.Info<Plugin>("Fifth Chorus UI initialized.");

            _rootHarmony = new Harmony(HARMONY_ID);

            PostLoadPatches.Initialize();
            _rootHarmony.PatchAll(typeof(PostLoadPatches));
            _rootHarmony.PatchAll(typeof(PlayMakerFSMAwakePatch));
            _rootHarmony.PatchAll(typeof(InputCursorPatches.Patch_SetCursorEnabled));
            _rootHarmony.PatchAll(typeof(InputCursorPatches.Patch_InputHandler_Update));
            _rootHarmony.PatchAll(typeof(SaveGamePatches.Patch_SaveGame_Nullify));

            ModLog.Info<Plugin>("Harmony patches applied.");
        }
    }
}

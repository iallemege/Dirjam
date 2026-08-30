using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Dirjam
{
    internal static class DirjamInfo
    {
        public const string GUID = "com.iallemege.dirjam";
        public const string Name = "DIRJAM";
        public const string Version = "1.0.0";
    }

    [BepInPlugin(DirjamInfo.GUID, DirjamInfo.Name, DirjamInfo.Version)]
    public class DirjamPlugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;
        private Harmony _harmony;

        private void Awake()
        {
            Log = Logger;
            DirjamBoard.Bind(Config);
            _harmony = new Harmony(DirjamInfo.GUID);
            _harmony.PatchAll(typeof(DirjamPlugin).Assembly);
            Logger.LogInfo("DIRJAM / 定向干扰 " + DirjamInfo.Version
                + " (standalone — arrows 40-456, time 80-500s)");
        }

        private void Update()
        {
            DirjamBoard.Tick();
        }

        private void FixedUpdate()
        {
            DirjamBoard.ApplyLocalHold();
        }

        private void OnGUI()
        {
            DirjamBoard.Draw();
        }

        private void OnDestroy()
        {
            if (_harmony != null)
                _harmony.UnpatchSelf();
        }
    }

    /// <summary>Public surface for Oritasy hold-jam / AP / eject coexistence.</summary>
    public static class DirjamApi
    {
        public static bool IsActive
        {
            get { return DirjamBoard.IsActive; }
        }

        public static bool BlocksControls
        {
            get { return DirjamBoard.BlocksControls; }
        }

        public static bool IsActiveFor(Aircraft ac)
        {
            return DirjamBoard.IsActiveFor(ac);
        }

        public static bool ShouldSuppressHold(Aircraft ac)
        {
            return DirjamBoard.ShouldSuppressHold(ac);
        }

        public static void ApplyLevelFlight(Aircraft ac)
        {
            DirjamBoard.ApplyLevelFlight(ac);
        }

        public static void AbortForManualEject()
        {
            DirjamBoard.AbortForManualEject();
        }
    }
}

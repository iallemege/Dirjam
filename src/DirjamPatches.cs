using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace Dirjam
{
    [HarmonyPatch(typeof(RadarJammer), "Fire")]
    [HarmonyPriority(Priority.First)]
    internal static class Patch_RadarJammer_Fire_Dirjam
    {
        private static bool Prefix(RadarJammer __instance)
        {
            if (!DirjamBoard.On() || __instance == null)
                return true;
            Aircraft ac = __instance.aircraft;
            if (ac == null)
                return true;
            if (DirjamBoard.TryBegin(ac))
                return false;
            return true;
        }
    }

    [HarmonyPatch(typeof(RadarJammer), "Update")]
    [HarmonyPriority(Priority.First)]
    internal static class Patch_RadarJammer_Update_Dirjam
    {
        private static bool Prefix(RadarJammer __instance)
        {
            if (__instance == null)
                return true;
            if (DirjamBoard.IsActiveFor(__instance.aircraft))
                return false;
            return true;
        }
    }

    [HarmonyPatch(typeof(Aircraft), "Countermeasures", new Type[] { typeof(bool), typeof(byte) })]
    [HarmonyPriority(Priority.First)]
    internal static class Patch_Aircraft_Countermeasures_Dirjam
    {
        private static bool Prefix(Aircraft __instance, bool active)
        {
            if (!active || __instance == null || !DirjamBoard.On())
                return true;
            if (!DirjamBoard.IsJammerSelected(__instance))
                return true;
            if (DirjamBoard.TryBegin(__instance))
                return false;
            return true;
        }
    }

    [HarmonyPatch(typeof(Weapon), "Fire", new Type[] { typeof(Unit), typeof(Unit), typeof(Vector3), typeof(WeaponStation), typeof(GlobalPosition) })]
    internal static class Patch_Weapon_Fire_Dirjam
    {
        private static bool Prefix(Unit owner)
        {
            return !DirjamBoard.IsFireSilenced(owner);
        }
    }

    [HarmonyPatch(typeof(Weapon), "RemoteSingleFire", new Type[] { typeof(Unit), typeof(Unit), typeof(Vector3), typeof(WeaponStation), typeof(GlobalPosition) })]
    internal static class Patch_Weapon_RemoteFire_Dirjam
    {
        private static bool Prefix(Unit owner)
        {
            return !DirjamBoard.IsFireSilenced(owner);
        }
    }

    [HarmonyPatch(typeof(Gun), "Fire", new Type[] { typeof(Unit), typeof(Unit), typeof(Vector3), typeof(WeaponStation), typeof(GlobalPosition) })]
    internal static class Patch_Gun_Fire_Dirjam
    {
        private static bool Prefix(Unit firingUnit)
        {
            return !DirjamBoard.IsFireSilenced(firingUnit);
        }
    }

    [HarmonyPatch(typeof(WeaponStation), "Fire", new Type[] { typeof(Unit), typeof(Unit) })]
    internal static class Patch_WeaponStation_Fire_Dirjam
    {
        private static bool Prefix(Unit owner)
        {
            return !DirjamBoard.IsFireSilenced(owner);
        }
    }

    [HarmonyPatch(typeof(PilotPlayerState), "FixedUpdateState")]
    [HarmonyPriority(Priority.First)]
    internal static class Patch_PilotPlayer_DirjamHold
    {
        private static readonly FieldInfo AircraftField =
            AccessTools.Field(typeof(PilotBaseState), "aircraft");

        private static bool Prefix(PilotPlayerState __instance, Pilot pilot)
        {
            if (!DirjamBoard.IsActive)
                return true;
            try
            {
                Aircraft ac = AircraftField != null
                    ? AircraftField.GetValue(__instance) as Aircraft : null;
                if (ac == null && pilot != null)
                    ac = pilot.aircraft;
                DirjamBoard.ApplyLevelFlight(ac);
            }
            catch { }
            return false;
        }
    }

    [HarmonyPatch(typeof(PilotPlayerState), "PlayerControls")]
    [HarmonyPriority(Priority.First)]
    internal static class Patch_PilotPlayer_DirjamControls
    {
        private static readonly FieldInfo PilotField =
            AccessTools.Field(typeof(PilotBaseState), "pilot");
        private static FieldInfo _playerInputField;
        private static MethodInfo _rewiredGetButtonDown;
        private static readonly object[] RewiredButtonArgs = new object[1];

        private static bool Prefix(PilotPlayerState __instance)
        {
            if (!DirjamBoard.IsActive)
                return true;
            TryEject(__instance);
            return false;
        }

        private static void TryEject(PilotPlayerState state)
        {
            if (state == null || !GameManager.flightControlsEnabled)
                return;
            if (!RewiredButtonDown("Eject"))
                return;
            try
            {
                Pilot pilot = PilotField != null ? PilotField.GetValue(state) as Pilot : null;
                if (pilot == null || pilot.aircraft == null)
                    return;
                DirjamBoard.AbortForManualEject();
                pilot.aircraft.StartEjectionSequence();
            }
            catch { }
        }

        private static bool RewiredButtonDown(string action)
        {
            try
            {
                if (_playerInputField == null)
                    _playerInputField = typeof(GameManager).GetField("playerInput",
                        BindingFlags.Public | BindingFlags.Static);
                object pi = _playerInputField != null ? _playerInputField.GetValue(null) : null;
                if (pi == null)
                    return false;
                if (_rewiredGetButtonDown == null)
                    _rewiredGetButtonDown = pi.GetType().GetMethod("GetButtonDown",
                        new Type[] { typeof(string) });
                if (_rewiredGetButtonDown == null)
                    return false;
                RewiredButtonArgs[0] = action;
                object v = _rewiredGetButtonDown.Invoke(pi, RewiredButtonArgs);
                return v is bool && (bool)v;
            }
            catch
            {
                return false;
            }
        }
    }
}

using System;
using System.Reflection;
using HarmonyLib;
using NuclearOption.Networking;
using UnityEngine;

namespace Dirjam
{
    internal static class DirjamUtil
    {
        private static bool _jamTried;
        private static Type _jamType;
        private static MethodInfo _jamDeactivate;

        internal static bool SameHq(Unit a, Unit b)
        {
            if (a == null || b == null)
                return false;
            try
            {
                FactionHQ ha = a.NetworkHQ;
                FactionHQ hb = b.NetworkHQ;
                return ha != null && hb != null && object.ReferenceEquals(ha, hb);
            }
            catch
            {
                return false;
            }
        }

        internal static bool IsPlayerFlown(Aircraft ac)
        {
            if (ac == null)
                return false;
            try
            {
                Pilot[] pilots = ac.pilots;
                if (pilots != null)
                {
                    for (int i = 0; i < pilots.Length; i++)
                    {
                        if (pilots[i] != null && pilots[i].playerControlled)
                            return true;
                    }
                }
            }
            catch { }
            return IsLocalAircraft(ac);
        }

        internal static bool IsLocalAircraft(Aircraft ac)
        {
            try
            {
                Aircraft local;
                if (GameManager.GetLocalAircraft(out local) && local != null)
                    return object.ReferenceEquals(local, ac);
            }
            catch { }
            return false;
        }

        internal static float Distance(Unit a, Unit b)
        {
            if (a == null || b == null)
                return float.MaxValue;
            try
            {
                return FastMath.Distance(
                    GlobalPositionExtensions.GlobalPosition(a),
                    GlobalPositionExtensions.GlobalPosition(b));
            }
            catch
            {
                try
                {
                    return Vector3.Distance(a.transform.position, b.transform.position);
                }
                catch
                {
                    return float.MaxValue;
                }
            }
        }

        internal static void HoldHeadingTerrain(Aircraft ac, float headingDeg, float aglMeters)
        {
            if (ac == null || ac.autopilot == null)
                return;
            try
            {
                Vector3 fwd = Quaternion.Euler(0f, headingDeg, 0f) * Vector3.forward;
                Vector3 aimLocal = ac.transform.position + fwd * 15000f;
                aimLocal.y = ac.transform.position.y;
                AutopilotPlane plane = ac.autopilot as AutopilotPlane;
                if (plane != null)
                {
                    plane.AutoAim(aimLocal.ToGlobalPosition(), true, false, false, 0.95f, 38f,
                        true, aglMeters, Vector3.zero);
                    return;
                }
                ac.autopilot.AutoAim(aimLocal.ToGlobalPosition(), aglMeters,
                    ac.transform.forward, Vector3.zero, true);
            }
            catch { }
        }

        internal static void DeactivateOritasyJam(Aircraft ac)
        {
            if (ac == null)
                return;
            EnsureJamType();
            if (_jamType == null || _jamDeactivate == null)
                return;
            try
            {
                Component jam = ac.GetComponent(_jamType);
                if (jam != null)
                    _jamDeactivate.Invoke(jam, null);
            }
            catch { }
        }

        private static void EnsureJamType()
        {
            if (_jamTried)
                return;
            _jamTried = true;
            try
            {
                Assembly[] all = AppDomain.CurrentDomain.GetAssemblies();
                for (int i = 0; i < all.Length; i++)
                {
                    Assembly a = all[i];
                    if (a == null)
                        continue;
                    string n = a.GetName().Name;
                    if (n == null || n.IndexOf("Oritasy", StringComparison.OrdinalIgnoreCase) < 0)
                        continue;
                    Type t = a.GetType("Oritasy.RwContinuousJammer");
                    if (t == null)
                        continue;
                    _jamType = t;
                    _jamDeactivate = AccessTools.Method(t, "Deactivate");
                    return;
                }
            }
            catch { }
        }
    }
}

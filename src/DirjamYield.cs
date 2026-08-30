using System;
using System.Reflection;

namespace Dirjam
{
    /// <summary>
    /// When Oritasy DIRJAM is on (F8 Profile), this pack yields.
    /// Type lookup once — no per-frame assembly walk.
    /// </summary>
    internal static class DirjamYield
    {
        private static bool _tried;
        private static PropertyInfo _owns;

        internal static bool OritasyOwns
        {
            get
            {
                Ensure();
                if (_owns == null)
                    return false;
                try
                {
                    object v = _owns.GetValue(null, null);
                    return v is bool && (bool)v;
                }
                catch
                {
                    return false;
                }
            }
        }

        private static void Ensure()
        {
            if (_tried)
                return;
            _tried = true;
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
                    if (n.IndexOf("Hud", StringComparison.OrdinalIgnoreCase) >= 0)
                        continue;
                    Type t = a.GetType("Oritasy.DirjamPriority");
                    if (t == null)
                        continue;
                    _owns = t.GetProperty("Owns", BindingFlags.Public | BindingFlags.Static);
                    return;
                }
            }
            catch { }
        }
    }
}

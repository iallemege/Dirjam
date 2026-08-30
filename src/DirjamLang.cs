using UnityEngine;

namespace Dirjam
{
    internal static class DirjamLang
    {
        private const string PrefKey = "WeXon.UiLang";

        internal static bool IsChinese
        {
            get
            {
                try
                {
                    if (PlayerPrefs.HasKey(PrefKey))
                        return PlayerPrefs.GetInt(PrefKey, 0) != 0;
                }
                catch { }
                return false;
            }
        }

        internal static string T(string en, string zh)
        {
            if (!IsChinese)
                return en ?? "";
            return zh ?? en ?? "";
        }
    }
}

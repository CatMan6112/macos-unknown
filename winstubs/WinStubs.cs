using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace MacosUnknown
{
    // bepinex loads plugins in GUID order and a plugin's dll only gets loaded right before its Awake, so this can still catch Together's assembly in time.
    [BepInPlugin("0.macosunknown.winstubs", "Windows Stubs", "1.0.0")]
    public class WinStubs : BaseUnityPlugin
    {
        static ManualLogSource log;
        static Harmony harmony;

        // mod methods that call windows only code on startup, which crash the whole game on mac.
        static readonly Dictionary<string, string[]> Stubs = new Dictionary<string, string[]>
        {
            // kernel32 GetCurrentProcess lands on an old Carbon function with the same name on mac, and the game dies with SIGBUS.
            { "Together.Win32Util", new[] { "SetBootPriority", "SetTitle" } },
            // windows audio mixer over COM. mono aborts on it and a catch cant stop it.
            { "Together.HeadlessAudio", new[] { "RestoreThisWindow" } },
        };

        static readonly HashSet<string> done = new HashSet<string>();

        void Awake()
        {
            log = Logger;
            harmony = new Harmony("0.macosunknown.winstubs");
            AppDomain.CurrentDomain.AssemblyLoad += (s, e) => Scan(e.LoadedAssembly);
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                Scan(a);
        }

        static void Scan(Assembly a)
        {
            foreach (var kv in Stubs)
            {
                if (done.Contains(kv.Key))
                    continue;
                Type t;
                try { t = a.GetType(kv.Key, false); }
                catch { continue; }
                if (t == null)
                    continue;
                done.Add(kv.Key);
                foreach (string name in kv.Value)
                {
                    var m = AccessTools.Method(t, name);
                    if (m == null)
                    {
                        log.LogWarning($"{kv.Key}.{name} isnt there anymore, skipped");
                        continue;
                    }
                    try
                    {
                        harmony.Patch(m, prefix: new HarmonyMethod(typeof(WinStubs), nameof(Skip)));
                        log.LogInfo($"stubbed {kv.Key}.{name}");
                    }
                    catch (Exception ex)
                    {
                        log.LogError($"couldnt stub {kv.Key}.{name}: {ex.Message}");
                    }
                }
            }
        }

        static bool Skip() => false;
    }
}

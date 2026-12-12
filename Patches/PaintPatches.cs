using HarmonyLib;
using SE_Bridge;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ShipyardExpansion.Patches
{
    [HarmonyPatch(typeof(BoatCustomColors))]
    internal static class PaintPatches
    {
        [HarmonyPatch("ApplyColor")]
        [HarmonyPrefix]
        internal static void ApplyColorPatch(int partIndex, int newColor, BoatCustomColors __instance, ref int[] ___currentColors)
        {
            VerifyColorSize(__instance, ref ___currentColors);

            if (partIndex > 4 && __instance.GetComponent<SE_ColorCompanion>() is SE_ColorCompanion comp)
            {
                ___currentColors[partIndex] = newColor;
                __instance.ApplyPartColor(newColor, comp.parts[partIndex - 5].renderers, comp.parts[partIndex - 5].initialMaterial, comp.parts[partIndex - 5].paintedMaterial);

            }

        }
        [HarmonyPatch("LoadColors")]
        [HarmonyPostfix]
        internal static void LoadColorsPatch(BoatCustomColors __instance, int[] ___currentColors)
        {
            VerifyColorSize(__instance, ref ___currentColors);
            
            for (int i = 5; i < ___currentColors.Length; i++)
            {
                __instance.ApplyColor(i, ___currentColors[i]);
            }
        }
        [HarmonyPatch("GetCurrentColors")]
        [HarmonyPrefix]
        internal static void GetColorsPatch(BoatCustomColors __instance, ref int[] ___currentColors)
        {
            VerifyColorSize(__instance, ref ___currentColors);

        }


        static void VerifyColorSize(BoatCustomColors __instance, ref int[] ___currentColors)
        {
            if (__instance.GetComponent<SE_ColorCompanion>() is SE_ColorCompanion companion && companion.parts != null && ___currentColors.Length <= 5)
            {
                int oldLength = ___currentColors.Length;
                Array.Resize(ref ___currentColors, ___currentColors.Length + companion.parts.Length);
                for (int i = oldLength; i < ___currentColors.Length; ++i)
                {
                    ___currentColors[i] = -1;
                }
            }
        }
    }
}

using BepInEx.Bootstrap;
using HarmonyLib;
using SE_Bridge;
using ShipyardExpansion.Scripts;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShipyardExpansion.Patches
{

    [HarmonyPatch(typeof(ShipyardUI))]
    internal static class ShipyardUIPatches
    {
        static SailScaleButton scaleUpButton;
        static SailScaleButton scaleDownButton;
        static GameObject widthUpButton;
        static GameObject widthDownButton;
        static GameObject rotateForwardButton;
        static GameObject rotateBackwardButton;
        static GameObject flipButton;
        static GameObject textureButton;
        static GameObject unlockButton;
        static GameObject newPaintButtons;
        static ShipyardColorPageButton paintButtonLeft;

        static int[] partCounts;

        private static void AddPage(int currPage, Transform partsMenu, ref ShipyardButton[] leftButtons, ref ShipyardButton[] rightButtons, ref TextMesh[] optionTexts)
        {
            GameObject pageContainer = new GameObject($"PageContainer_{currPage}");
            pageContainer.transform.SetParent(partsMenu, false);

            ShipyardButton[] newLefts = new ShipyardButton[ShipyardPageButton.pageSize];
            for (int j = 0; j < ShipyardPageButton.pageSize; j++)
            {
                newLefts[j] = UnityEngine.Object.Instantiate(leftButtons[j], pageContainer.transform);
            }
            leftButtons = leftButtons.Concat(newLefts).ToArray();

            ShipyardButton[] newRights = new ShipyardButton[ShipyardPageButton.pageSize];
            for (int j = 0; j < ShipyardPageButton.pageSize; j++)
            {
                newRights[j] = UnityEngine.Object.Instantiate(rightButtons[j], pageContainer.transform);
            }
            rightButtons = rightButtons.Concat(newRights).ToArray();

            TextMesh[] newTexts = new TextMesh[ShipyardPageButton.pageSize];
            for (int j = 0; j < ShipyardPageButton.pageSize; j++)
            {
                newTexts[j] = UnityEngine.Object.Instantiate(optionTexts[j], pageContainer.transform);
            }
            optionTexts = optionTexts.Concat(newTexts).ToArray();

            ShipyardPageButton.pageContainers.Add(pageContainer);
            Debug.Log("SE: added new part options page to shipyard");
        }

        [HarmonyPatch("RefreshPartsPanel")]
        [HarmonyPrefix]
        public static void RefreshPatch(int category, bool freshStart, ref ShipyardButton[] ___partOptionsLeftButtons, ref ShipyardButton[] ___partOptionsRightButtons, ref TextMesh[] ___partOptionsTexts, GameObject ___newPartsMenu)
        {
            if (freshStart)
            {
                partCounts = new int[8];
                BoatCustomParts component = GameState.currentShipyard.GetCurrentBoat().GetComponent<BoatCustomParts>();
                foreach (var part in component.availableParts)
                {
                    partCounts[part.category]++;
                }

            }
            ShipyardPageButton.currentPageCount = Mathf.CeilToInt(Mathf.Max((float)partCounts[category] / ShipyardPageButton.pageSize, 1));

            if (ShipyardPageButton.pageContainers.Count < ShipyardPageButton.currentPageCount)
            {
                Debug.Log("SE: page count = " + ShipyardPageButton.currentPageCount);
                for (int i = ShipyardPageButton.pageContainers.Count; i < ShipyardPageButton.currentPageCount; i++)
                {
                    AddPage(i, ___newPartsMenu.transform, ref ___partOptionsLeftButtons, ref ___partOptionsRightButtons, ref ___partOptionsTexts);
                }
            }

            ShipyardPageButton.UpdatePage();
        }

        [HarmonyPatch("Awake")]
        [HarmonyPrefix]
        public static void AwakePatch2(ref GameObject[] ___mastButtons, ref ShipyardButton[] ___partOptionsLeftButtons, ref ShipyardButton[] ___partOptionsRightButtons, ref TextMesh[] ___partOptionsTexts, GameObject ___newPartsMenu)
        {
            // mast buttons (clickable ball things for selecting masts)
            GameObject[] newButtons = new GameObject[Plugin.mastListSize];
            for (int i = 0; i < newButtons.Length; i++)
            {
                if (i < ___mastButtons.Length)
                {
                    newButtons[i] = ___mastButtons[i];
                }
                else
                {
                    var button = UnityEngine.Object.Instantiate(___mastButtons[0], ___mastButtons[0].transform.parent).gameObject;
                    button.name = "shipyard ui mast button (" + i + ")";
                    button.GetComponent<ShipyardButton>().index = i;
                    newButtons[i] = button;
                }
            }
            ___mastButtons = newButtons;

            var thing = UnityEngine.Object.Instantiate(AssetTools.bundle2.LoadAsset<GameObject>("Assets/ShipyardExpansion/page_buttons.prefab"), ___newPartsMenu.transform).transform;
            ShipyardPageButton.currentPageText = thing.Find("text").GetComponent<TextMesh>();
            thing.Find("page_left").gameObject.AddComponent<ShipyardPageButton>().buttonType = 0;
            thing.Find("page_right").gameObject.AddComponent<ShipyardPageButton>().buttonType = 1;

            ShipyardPageButton.pageSize = ___partOptionsTexts.Length;
            ShipyardPageButton.pageContainers = new List<GameObject>();
            var cont0 = new GameObject("PageContainer_0");
            cont0.transform.SetParent(___newPartsMenu.transform, false);

            for (int i = 0; i < ShipyardPageButton.pageSize; i++)
            {
                ___partOptionsLeftButtons[i].transform.SetParent(cont0.transform);
            }
            for (int i = 0; i < ShipyardPageButton.pageSize; i++)
            {
                ___partOptionsRightButtons[i].transform.SetParent(cont0.transform);
            }
            for (int i = 0; i < ShipyardPageButton.pageSize; i++)
            {
                ___partOptionsTexts[i].transform.SetParent(cont0.transform);
            }

            ShipyardPageButton.pageContainers.Add(cont0);
            Debug.Log("SE: added initial page container to page buttons");

        }

        [HarmonyPatch("Awake")]
        [HarmonyPostfix]
        public static void AwakePatch(GameObject ___moveUpButton, GameObject ___sailMenu, GameObject ___newPartsMenu, GameObject ___paintMenu, ref ShipyardButton[] ___paintColorButtons, GameObject ___paintMenuHull)
        {
            GameObject scalingButtons = UnityEngine.GameObject.Instantiate(AssetTools.bundle2.LoadAsset("sail_buttons_new.prefab"), ___moveUpButton.transform.parent) as GameObject;
            
            var buttonUp = scalingButtons.transform.Find("button scale sail up").gameObject;
            scaleUpButton = buttonUp.AddComponent<SailScaleButton>();
            scaleUpButton.buttonType = SailScaleButton.ButtonType.scaleUp;

            var buttonDown = scalingButtons.transform.Find("button scale sail down").gameObject;
            scaleDownButton = buttonDown.AddComponent<SailScaleButton>();
            scaleDownButton.buttonType = SailScaleButton.ButtonType.scaleDown;

            widthUpButton = scalingButtons.transform.Find("button scale width up").gameObject;
            SailScaleButton buttonWider = widthUpButton.AddComponent<SailScaleButton>();
            buttonWider.buttonType = SailScaleButton.ButtonType.increaseWidth;

            widthDownButton = scalingButtons.transform.Find("button scale width down").gameObject;
            SailScaleButton buttonNarrower = widthDownButton.AddComponent<SailScaleButton>();
            buttonNarrower.buttonType = SailScaleButton.ButtonType.decreaseWidth;


            rotateForwardButton = scalingButtons.transform.Find("button rotate fwd").gameObject;
            SailScaleButton buttonrotFwd = rotateForwardButton.AddComponent<SailScaleButton>();
            buttonrotFwd.buttonType = SailScaleButton.ButtonType.rotateForward;

            rotateBackwardButton = scalingButtons.transform.Find("button rotate bkwd").gameObject;
            SailScaleButton buttonrotBkwd = rotateBackwardButton.AddComponent<SailScaleButton>();
            buttonrotBkwd.buttonType = SailScaleButton.ButtonType.rotateBackward;

            flipButton = scalingButtons.transform.Find("button flip").gameObject;
            SailScaleButton buttonflip = flipButton.AddComponent<SailScaleButton>();
            buttonflip.buttonType = SailScaleButton.ButtonType.flip;


            var textureB1 = scalingButtons.transform.Find("button sail texture").gameObject;

            unlockButton = scalingButtons.transform.Find("button unlock sail").gameObject;
            //testButton = GameObject.Instantiate(textureB1, scalingButtons.transform);
            //testButton.transform.Translate(-1f, 0f, 0f);
            unlockButton.AddComponent<SailUnlockButton>();
            //testButton.GetComponentInChildren<TextMesh>().text = "Unlock\nSail";

            var textureB2 = scalingButtons.transform.Find("button sail texture p2").gameObject;
            if (Chainloader.PluginInfos.ContainsKey("net.lilith.allsailcolors"))
            {
                textureButton = textureB2;
                textureB1.SetActive(false);
            }
            else
            {
                textureButton = textureB1;
                textureB2.SetActive(false);
            }
            textureButton.AddComponent<TextureButton>();

            GameObject furlButton = UnityEngine.GameObject.Instantiate(AssetTools.bundle2.LoadAsset("button sail toggle.prefab"), ___sailMenu.transform) as GameObject;
            furlButton.AddComponent<ShipyardUnfurlButton>();

            GameObject cutawayButton = UnityEngine.GameObject.Instantiate(AssetTools.bundle2.LoadAsset("button cutaway toggle.prefab"), ___newPartsMenu.transform) as GameObject;
            cutawayButton.AddComponent<ShipyardCutawayButton>();
            //cutawayButton.transform.Translate(0f, 0.2f, 0f);

            newPaintButtons = UnityEngine.GameObject.Instantiate(___paintMenuHull, ___paintMenu.transform) as GameObject;//UnityEngine.GameObject.Instantiate(AssetTools.bundle2.LoadAsset("paint_buttons.prefab"), ___paintMenu.transform) as GameObject;
            newPaintButtons.transform.localPosition = new Vector3(newPaintButtons.transform.localPosition.x, -3f, newPaintButtons.transform.localPosition.z);
            GameObject paintPageButtons = UnityEngine.GameObject.Instantiate(AssetTools.bundle2.LoadAsset("page_buttons.prefab"), newPaintButtons.transform) as GameObject;
            paintPageButtons.transform.localPosition = new Vector3(0f, -1f, 0f);
            paintPageButtons.transform.localScale = new Vector3(0.7f, 0.88f, 0.264f);
            paintPageButtons.transform.localRotation = Quaternion.identity;
            var paintButtonRight = paintPageButtons.transform.Find("page_right").gameObject.AddComponent<ShipyardColorPageButton>();
            paintButtonLeft = paintPageButtons.transform.Find("page_left").gameObject.AddComponent<ShipyardColorPageButton>();
            ShipyardButton[] colorButtons = newPaintButtons.GetComponentsInChildren<ShipyardButton>();
            paintButtonLeft.colorButtons = colorButtons;
            paintButtonRight.colorButtons = colorButtons;
            paintButtonLeft.left = true;

            ___paintColorButtons = ___paintColorButtons.AddRangeToArray(colorButtons);
        }
        [HarmonyPatch("UpdateMoveButtons")]
        [HarmonyPostfix]
        public static void UpdateMoveButtonsPatch(GameObject ___scaleUpButton, GameObject ___scaleDownButton, GameObject ___widthUpButton, GameObject ___widthDownButton, GameObject ___moveUpButton, GameObject ___moveDownButton)
        {
            bool active = GameState.currentShipyard.sailInstaller.GetCurrentSail() != null && !GameState.currentShipyard.sailInstaller.GetCurrentSail().IsInstalled();
            SailScaler currentSail = active? GameState.currentShipyard.sailInstaller.GetCurrentSail().GetComponent<SailScaler>() : null;
            bool rotatable = active && currentSail != null && (currentSail.rotatablePart != null || GameState.currentShipyard.sailInstaller.GetCurrentMast().onlySquareSails);
            bool heightable = active && currentSail != null && currentSail.scaleType.Equals(ScaleType.Square) && !Plugin.combinedScale.Value;
            bool widthable = active && currentSail != null && (currentSail.scaleType.Equals(ScaleType.Jib) || currentSail.scaleType.Equals(ScaleType.Square));
            bool flippable = active && currentSail != null && currentSail.flippable;
            
/*            if (currentSail != null && currentSail.movable)
            {
                ___moveDownButton.SetActive(false);
                ___moveUpButton.SetActive(false);
            }*/

            scaleUpButton.gameObject.SetActive(active && Plugin.overrideScaling.Value);
            scaleDownButton.gameObject.SetActive(active && Plugin.overrideScaling.Value);
            if (Plugin.overrideScaling.Value)
            {
                ___scaleUpButton.SetActive(false);
                ___scaleDownButton.SetActive(false);
                ___widthUpButton.SetActive(false);
                ___widthDownButton.SetActive(false);

            }

            scaleUpButton.buttonType = heightable ? SailScaleButton.ButtonType.increaseHeight : SailScaleButton.ButtonType.scaleUp;
            scaleDownButton.buttonType = heightable ? SailScaleButton.ButtonType.decreaseHeight : SailScaleButton.ButtonType.scaleDown;
            scaleUpButton.SetText("+\n" + (heightable ? "Height" : "Size"));
            scaleDownButton.SetText("-\n" + (heightable ? "Height" : "Size"));

            widthUpButton.SetActive(widthable);
            widthDownButton.SetActive(widthable);

            rotateForwardButton.SetActive(rotatable);
            rotateBackwardButton.SetActive(rotatable);

            flipButton.SetActive(flippable);

            textureButton.SetActive(GameState.currentShipyard.sailInstaller.GetCurrentSail() != null);
            unlockButton.SetActive(GameState.currentShipyard.sailInstaller.GetCurrentSail() != null && GameState.currentShipyard.sailInstaller.GetCurrentSail().IsInstalled() && GameState.currentShipyard.sailInstaller.GetCurrentSail().GetComponent<SailScaler>());

        }

        [HarmonyPatch("SailMastCompatible")]
        [HarmonyPostfix]
        public static void SailCompat(GameObject sailPrefab, ref bool __result)
        {
            if (__result) { return; }
            var sail = sailPrefab.GetComponent<SailConnections>();
            var mast = GameState.currentShipyard.sailInstaller.GetCurrentMast();
            if ((mast.midAngleWinch == null || mast.midAngleWinch.Length == 0) && sail != null && sail.angleControllerMid != null)
            {
                __result = false;
            }
        }

        [HarmonyPatch("UpdatePaintColorButtons")]
        [HarmonyPostfix]
        public static void UpdatePaintColorButtons()
        {
            SE_ColorCompanion component = GameState.currentShipyard.GetCurrentBoat().GetComponent<SE_ColorCompanion>();
            newPaintButtons.SetActive(component != null && component.parts.Length > 0);
            if (paintButtonLeft.gameObject.activeInHierarchy) paintButtonLeft.ChangePage(0);
        }
    }

    [HarmonyPatch(typeof(ShipyardButton), "SetText")]
    public static class ButtonPatch
    {
        public static void Prefix(ShipyardButton __instance, ref string text)
        {
            if (__instance.function == ShipyardButton.ButtonFunction.selectSail && text.Contains("%"))
            {
                text = text.Insert(text.IndexOf('('), "\n");
            }
        }

    }
}

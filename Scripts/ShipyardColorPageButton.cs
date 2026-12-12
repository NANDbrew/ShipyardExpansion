using SE_Bridge;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ShipyardExpansion.Scripts
{
    public class ShipyardColorPageButton : GoPointerButton
    {
        public ShipyardButton[] colorButtons;
        public TextMesh label;
        public TextMesh page;
        public bool left;
        
        public void Awake()
        {
            page = transform.parent.Find("text").GetComponent<TextMesh>();
            label = transform.parent.parent.Find("text").GetComponent<TextMesh>();
        }

        public override void OnActivate()
        {
            ChangePage(left ? -1 : 1);

        }

        public void ChangePage(int index)
        {
            index += colorButtons[0].index;
            var parts = GameState.currentShipyard.GetCurrentBoat().GetComponent<SE_ColorCompanion>().parts;
            if (index >= parts.Length + 5) index = parts.Length + 4;
            if (index < 5) index = 5;

            for (int i = 0; i < colorButtons.Length; i++)
            {
                colorButtons[i].index = index;
            }
            label.text = parts[index - 5].categoryName;
            page.text = $"{index - 4} / {parts.Length}";
        }
    }
}

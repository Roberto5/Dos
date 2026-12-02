// <mdk sortorder="6" />
using Sandbox.Game.EntityComponents;
using Sandbox.ModAPI.Ingame;
using Sandbox.ModAPI.Interfaces;
using SpaceEngineers.Game.ModAPI.Ingame;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using VRage;
using VRage.Collections;
using VRage.Game;
using VRage.Game.Components;
using VRage.Game.GUI.TextPanel;
using VRage.Game.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame.Utilities;
using VRage.Game.ObjectBuilders.Definitions;
using VRageMath;

namespace IngameScript
{
    public partial class Program : MyGridProgram
    {
        // ********************** Settings *************
        struct Settings
        {
            public int CloseTimeout;
            public int TimeoutVacum;
            public string ExcludeString;
            public Color dePressColor;
            public Color PressColor;
            public float dePressBlinkLength;
            public float PressBlinkLength;
            public float blinkInterval;
        }
        class CustomDataSettings
        {
            public int CloseTimeout = 3;
            public int TimeoutVacum = 5;
            public string ExcludeString = "noClose";
            public Color dePressColor = new Color(255, 40, 40);
            public Color PressColor = new Color(80, 160, 255);
            public float dePressBlinkLength = 50f;
            public float PressBlinkLength = 100f;
            public float blinkInterval = .8f;

            public CustomDataSettings()
            {
            }

            public CustomDataSettings(Settings source)
            {
                CloseTimeout = source.CloseTimeout;
                TimeoutVacum = source.TimeoutVacum;
                ExcludeString = source.ExcludeString;
                dePressColor = source.dePressColor;
                PressColor = source.PressColor;
                dePressBlinkLength = source.dePressBlinkLength;
                PressBlinkLength = source.PressBlinkLength;
                blinkInterval = source.blinkInterval;
            }
            // ToString override
            public override string ToString()
            {
                return "CloseTimeout: " + CloseTimeout + "\n" +
                    "TimeoutVacum: " + TimeoutVacum + "\n" +
                    "ExcludeString: " + ExcludeString + "\n" +
                    "dePressColor: " + dePressColor.ToString() + "\n" +
                    "PressColor: " + PressColor.ToString() + "\n" +
                    "dePressBlinkLength: " + dePressBlinkLength + "\n" +
                    "PressBlinkLength: " + PressBlinkLength + "\n" +
                    "blinkInterval: " + blinkInterval + "\n";
            }
        }
    }
}
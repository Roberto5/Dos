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

            public CustomDataSettings(CustomDataSettings source)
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
        }

        static readonly CustomDataSettings Default = new CustomDataSettings();

        //custom data
        static readonly string defaultCustomData = "CloseTimeout 3\n" +
        "TimeoutVacum 5\n" +
        "ExcludeString noClose\n" +
        "dePressColor 255,40,40\n" +
        "PressColor 80,160,255\n" +
        "dePressBlinkLength 50\n" +
        "PressBlinkLength 100\n" +
        "blinkInterval 0.8";
        
        public Program()
        {
            if ((Me.CustomData == "") || (Me.CustomData == defaultCustomData))
            {
                Me.CustomData = defaultCustomData;
            }
            else
            {
                ReadCustomData(Me.CustomData, Default);
            }
            Runtime.UpdateFrequency = UpdateFrequency.Update10;
            mEcho = Echo;
            MyGTS = GridTerminalSystem;
        }

        public void Save()
        {

        }
        static System.Action<String> mEcho;  // A pointer to the Echo method
        static IMyGridTerminalSystem MyGTS;  // A pointer to the grid terminal system
        public void Main(string argument, UpdateType updateSource)
        {

            Echo("Hello, World!");
        }
        /**

            * Read custom data from programmable block
            * @param RawData: string with custom data
            * @param Default: CustomDataSettings object to store the parsed values
            */
        static void ReadCustomData(String RawData, CustomDataSettings Default)
        {
            if (RawData == null || Default == null) return;

            string[] lines = RawData.Split('\n');
            // Read each line and parse the name and value
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0) continue;
                // Find the first whitespace character to separate name and value
                int separator = -1;
                for (int j = 0; j < line.Length; j++)
                {
                    if (char.IsWhiteSpace(line[j]))
                    {
                        separator = j;
                        break;
                    }
                }
                // If no separator was found or the separator is at the start or end of the line, skip this line
                if (separator <= 0 || separator == line.Length - 1) continue;

                string name = line.Substring(0, separator);
                string value = line.Substring(separator).Trim();
                int intValue;
                float floatValue;
                Color colorValue;

                switch (name)
                {
                    case "CloseTimeout":
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out intValue))
                            Default.CloseTimeout = intValue;
                        break;
                    case "TimeoutVacum":
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out intValue))
                            Default.TimeoutVacum = intValue;
                        break;
                    case "ExcludeString":
                        Default.ExcludeString = value;
                        break;
                    case "dePressColor":
                        if (TryParseColor(value, out colorValue)) Default.dePressColor = colorValue;
                        break;
                    case "PressColor":
                        if (TryParseColor(value, out colorValue)) Default.PressColor = colorValue;
                        break;
                    case "dePressBlinkLength":
                        if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out floatValue))
                            Default.dePressBlinkLength = floatValue;
                        break;
                    case "PressBlinkLength":
                        if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out floatValue))
                            Default.PressBlinkLength = floatValue;
                        break;
                    case "blinkInterval":
                        if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out floatValue))
                            Default.blinkInterval = floatValue;
                        break;
                }
            }
        }
        /**
            * Try to parse a color from a string in the format "R,G,B"
            * @param value: string to parse
            * @param color: output color
            * @return true if parsing was successful, false otherwise
            */
        static bool TryParseColor(string value, out Color color)
        {
            color = default(Color);
            string[] components = value.Split(',');
            if (components.Length != 3) return false;

            int red;
            int green;
            int blue;
            if (!int.TryParse(components[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out red) ||
                !int.TryParse(components[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out green) ||
                !int.TryParse(components[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out blue))
                return false;

            color = new Color(red, green, blue);
            return true;
        }
    }
}

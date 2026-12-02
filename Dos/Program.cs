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
        //default setting
        static readonly Settings defaultSettings = new Settings()
        {
            CloseTimeout = 3,
            TimeoutVacum = 5,
            ExcludeString = "noClose",
            dePressColor = new Color(255, 40, 40),
            PressColor = new Color(80, 160, 255),
            dePressBlinkLength = 50f,
            PressBlinkLength = 100f,
            blinkInterval = .8f
        };
        //******************************************
        // lo script inizia qui, non modificare.
        //globals
        static readonly CustomDataSettings Default = new CustomDataSettings(defaultSettings);
        static List<Door> Doors = new List<Door>();
        //custom data
        static readonly string defaultCustomData = Default.ToString();
        List<Airlock> airlock = new List<Airlock>();
        static int time = 0;
        const int updateInterval = 1000;
        int updatetimer = updateInterval;
        List<Hangar> HangarDoors = new List<Hangar>();
        enum DoorType
        {
            None = 0,
            Internal = 1,
            External = 2
        }
        static Log L;
        static IMyAirVent ExternalVent;
        public Program()
        {
            if (Me.CustomData.Trim() == "")
            {
                Me.CustomData = defaultCustomData;
            }
            else
            {
                ReadCustomData(Me.CustomData, Default);
                Me.CustomData = Default.ToString();
            }
            Runtime.UpdateFrequency = UpdateFrequency.Update10;
            mEcho = Echo;
            MyGTS = GridTerminalSystem;
            List<IMyTextSurface> display = new List<IMyTextSurface>();
            try
            {
                display.Add(Me.GetSurface(0));

                List<IMyTextPanel> debugPanels = new List<IMyTextPanel>();
                MyGTS.GetBlocksOfType(debugPanels, panel =>
                    panel.CustomName.IndexOf("[debug]", StringComparison.OrdinalIgnoreCase) >= 0);
                foreach (IMyTextPanel panel in debugPanels)
                    display.Add(panel);//@todo controllare al prossimo debug
            }
            catch (Exception e)
            {
                Echo("Error occurred while initializing display." + e.Message);
            }

            L = new Log(display);
        }

        public void Save()
        {

        }
        static System.Action<String> mEcho;  // A pointer to the Echo method
        static IMyGridTerminalSystem MyGTS;  // A pointer to the grid terminal system
        //**************************************** MAIN ***************************
        public void Main(string argument, UpdateType updateSource)
        {
            // ****************************************************************     Controll PB Param **********************************************************
            bool closeAll = false;
            HangarDoors.ForEach(h => { if (h.opening) h.Open(); });
            HangarDoors.ForEach(h => { if (h.closing) h.Close(); });
            string command = "";
            string value = "";
            argument = argument.Trim();
            int separator = argument.IndexOf(' ');
            if (separator >= 0)
            {
                command = argument.Substring(0, separator).Trim();
                value = argument.Substring(separator).Trim();
            }
            else
            {
                command = argument.Trim();
            }

            Airlock a;
            switch (command)
            {
                case "toggle":
                    HangarDoors.Find(h => h.name == value)?.Toggle();
                    break;
                case "open":
                    HangarDoors.Find(h => h.name == value)?.Open();
                    break;
                case "close":
                    if (value == "") closeAll = true;
                    else
                        HangarDoors.Find(h => h.name == value)?.Close();
                    break;
                case "pressurize":
                    a = airlock.Find(x => x.name == value);
                    if ((a != null) && (a.Vent.Count > 0))
                    {
                        a.SetVent(false);
                    }
                    break;
                case "depressurize":
                    a = airlock.Find(x => x.name == value);
                    if ((a != null) && (a.Vent.Count > 0))
                    {
                        a.SetVent(true);
                    }
                    break;
                case "toggleVent":
                    a = airlock.Find(x => x.name == value);
                    if ((a != null) && (a.Vent.Count > 0))
                    {
                        a.ToggleVent();
                    }
                    break;
            }

            //********************************************************* update the list of doors ***********************************************
            if ((argument == "update") || (updatetimer <= 0)) { UpdateDoor(); updatetimer = updateInterval; }///
            updatetimer--;
            //********************************************************* update open door list   *************************************************
            bool b = false;
            //cerco se una porta è aperta
            foreach (Door door in Doors)
            {
                if (closeAll) //chiudo tutto se c'è il comando
                    door.close();
                else
                {
                    if (door.isOpen()&& !door.data.noclose) //la porta è aperta
                    {
                        b = true;
                        //imposto il timer se non è impostato
                        if (door.time == -1) door.time = time + (door.timeout * 60);
                        else
                        {
                            //controllo se il timer è scaduto
                            if (time >= door.time) door.close();
                        }
                    }
                    //tolgo il timer se la porta è chiusa
                    if (door.isClosed()) door.time = -1;
                }
            }
            //update time
            if (!b) time = 0;
            if (Runtime.UpdateFrequency == UpdateFrequency.Update1) time++;
            else time += 10;
            //se c'è un time attivo aumento la frequenza
            if (b) Runtime.UpdateFrequency = UpdateFrequency.Update1;
            else Runtime.UpdateFrequency = UpdateFrequency.Update10;
            // ************************************************************************************* airlock controll ********************************************************
            Airlock.Controll(airlock);
            // print log
            L.Print();
        }
        //****************************************functions ******************************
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
                // Find the first : character to separate name and value
                int separator = line.IndexOf(':');
                // If no separator was found or the separator is at the start or end of the line, skip this line
                //@todo se il valore è un bool, l'assenza di separatore allore è = true
                if (separator <= 0 || separator == line.Length - 1) continue;

                string name = line.Substring(0, separator);
                string value = line.Substring(separator+1).Trim();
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
        bool Samegrid(IMyDoor a)
        {
            return a.CubeGrid == Me.CubeGrid;
        }
        /**
         * get block with group name
         */
        static List<IMyTerminalBlock> getBlocks(String name)
        {
            IMyBlockGroup tempGroup = MyGTS.GetBlockGroupWithName(name);
            List<IMyTerminalBlock> tempList = new List<IMyTerminalBlock>();
            if (tempGroup != null)
            {
                tempGroup.GetBlocks(tempList);
            }
            else
            {
                L.Error("group '" + name + "' not found!");
                tempList = null;
            }
            return tempList;
        }


    }
}

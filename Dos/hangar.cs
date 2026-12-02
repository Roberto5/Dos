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
        class Hangar
        {
            public String name = "";
            private List<IMyDoor> Doors = new List<IMyDoor>();
            private List<IMyAirVent> Vent = new List<IMyAirVent>();
            private List<IMyFunctionalBlock> lights = new List<IMyFunctionalBlock>();
            private List<IMyAirVent> externalVent;
            private int t = 0;
            public bool opening = false;
            public bool closing = false;
            public HangarData data;
            public Hangar(string name, HangarData Hdata)
            {
                L.Print("new hangar '" + name + "'", "info");
                this.name = name;
                this.data=Hdata;
                this.Doors = getBlocks(name)?.ConvertAll(x => x as IMyDoor);
                if (this.Doors == null)
                {
                    L.Print("hangar '" + name + "' not found", "Error");
                    return;
                }
                this.Vent = getBlocks(name + " Vent")?.ConvertAll(x => x as IMyAirVent) ?? new List<IMyAirVent>();
                this.lights = getBlocks(name + " Light")?.ConvertAll(x => x as IMyFunctionalBlock) ?? new List<IMyFunctionalBlock>();
                foreach (IMyFunctionalBlock l in this.lights)
                {

                    if (l is IMyReflectorLight)
                    {
                        (l as IMyReflectorLight).Color = Default.dePressColor;
                    }
                    else
                    {
                        (l as IMyInteriorLight).Color = Default.dePressColor;
                        (l as IMyInteriorLight).BlinkIntervalSeconds = Default.blinkInterval;
                        (l as IMyInteriorLight).BlinkLength = Default.dePressBlinkLength;
                    }
                }
                /*foreach (IMyDoor d in this.Doors)
                {
                    if (d.CustomData.Trim()!="")
                    {
                        this.data=new HangarData(d.CustomData);
                        if (this.data.name!="") break;
                    }
                }*/
                this.externalVent=getBlocks(this.data.externalVent)?.ConvertAll(x => x as IMyAirVent) ?? new List<IMyAirVent>();
                if (ExternalVent != null) this.externalVent.Add(ExternalVent);
                this.t = time;
            }
            public void Toggle()
            {
                if ((this.Doors[0].Status == DoorStatus.Open) || (this.Doors[0].Status == DoorStatus.Opening)) this.Close();
                else this.Open();
            }
            public void Open()
            {
                L.Print("open " + this.name, "hangar");
                this.closing = false;
                if (!this.opening && (this.Doors?[0].Status != DoorStatus.Open)) this.t = time;
                this.opening = this.Doors?[0].Status != DoorStatus.Open;
                //depressurize hangar
                L.Print("external vent :" + this.externalVent?[0].GetOxygenLevel(), "hangar");
                if ((this.externalVent?[0].GetOxygenLevel() ?? 0) < 0.5)
                    this.Vent?.ForEach(v => { v.Depressurize = true; });
                else this.Vent?.ForEach(v => { v.Depressurize = false; });

                /*/open valve @todo rifare valve
                if (this.Vent?[0].GetOxygenLevel() > 0) valve.Open(this.name);
                else valve.Close(this.name);*/
                //Timeoutvacum

                if (((this.Vent?[0].GetOxygenLevel() ?? 0) == 0) || (time > (Default.TimeoutVacum * 60) + this.t) || ((this.externalVent?[0].GetOxygenLevel() ?? 0) > 0.5))
                {
                    L.Print("open with ox :" + this.Vent?[0].GetOxygenLevel(), "hangar");
                    this.Doors?.ForEach(h => { h.OpenDoor(); });
                }
                bool done = this.opening;
                this.lights?.ForEach(L => { L.Enabled = done; });
            }
            public void Close()
            {
                L.Print("close " + this.name, "hangar");
                this.opening = false;
                this.closing = ((this.Vent?[0].GetOxygenLevel() ?? 1) < 0.9) || (this.Doors[0].Status != DoorStatus.Closed);
                this.Vent.ForEach(v => { v.Depressurize = false; });
                bool done = this.closing;
                this.lights.ForEach(L => { L.Enabled = done; });
                this.Doors.ForEach(d => { d.CloseDoor(); });
            }
        }
        /**
        * Data structure for storing hangar information
        */
        class HangarData
        {
            public string name="";
            public string externalVent="";
            public HangarData(string data)
            {
                if (data.Trim() != "")
                {
                    string[] lines = data.Split('\n');
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i].Trim();
                        if (line.Length == 0) continue;
                        // Find the first : character to separate name and value
                        int separator = line.IndexOf(':');
                        if (separator <= 0 || separator == line.Length - 1) continue;
                        string name = line.Substring(0, separator);
                        string value = line.Substring(separator+1).Trim();
                        switch (name)
                        {
                            case "hangar":
                                this.name = value;
                                break;
                            case "externalVent":
                                this.externalVent = value;
                                break;
                        }
                    }
                }
            }
        }
    }
}
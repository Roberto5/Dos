// <mdk sortorder="3" />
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
        class Door
        {
            public long id = 0;
            public String name = "";
            public int time = 0;
            private IMyDoor obj;
            public int timeout = Default.CloseTimeout;
            public DoorData data;
            public Door(IMyDoor obj, int time = -1)
            {
                this.name = obj.CustomName;
                this.id = obj.EntityId;
                this.time = time;
                this.obj = obj;
                this.data = new DoorData(obj.CustomData);
                this.timeout = this.data.timeout;
            }
            public void Lock()
            {
                this.obj.Enabled = false;
            }
            public void unLock()
            {
                this.obj.Enabled = true;
            }
            public void close()
            {
                this.time = -1;
                this.obj.CloseDoor();
            }
            public bool isClosed()
            {
                return this.obj.Status == DoorStatus.Closed;
            }
            public bool isOpen()
            {
                return this.obj.Status == DoorStatus.Open;
            }
            public bool isOpeningOrOpen()
            {
                return this.obj.Status == DoorStatus.Opening ||
                       this.obj.Status == DoorStatus.Open;
            }

            public void open()
            {
                this.obj.OpenDoor();
            }
        }

        class DoorData
        {
            /*airlock: name   // Name of the airlock
    -int or ext  // Indicates whether this is an interior or exterior door
    -hangar: nameOfHangar  // Name of the hangar used to disable the airlock
    -merge: nameOfMergeBlockWithoutSpace // Name of the merge block used by the airlock
    -externalVent: nameOfVentWithoutSpace // Name of the vent used to disable the airlock in an oxygen atmosphere
    -timeout: n  // Sets a custom timeout for this door
    -noclose // Disables automatic closing
    -isAnHangarDoor // Marks the door as a hangar gate*/
            public string airlock = "";
            public DoorType type = DoorType.None;
            public string hangar = "";
            public string merge = "";
            public string externalVent = "";
            public int timeout = Default.CloseTimeout;
            public bool noclose = false;
            public bool isAnHangarDoor = false;
            public DoorData(string data)
            {
                if ((data != null) || (data.Trim() != ""))
                {
                    string[] lines = data.Split('\n');
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i].Trim();
                        if (line.Length == 0) continue;
                        // Find the first : character to separate name and value
                        int separator = line.IndexOf(':');
                        // Handle lines that do not contain a separator
                        if (separator <= 0 || separator == line.Length - 1)
                        {
                            switch (line)
                            {
                                case "noclose":
                                    this.noclose = true;
                                    break;
                                case "isAnHangarDoor":
                                    this.isAnHangarDoor = true;
                                    break;
                                case "int":
                                    this.type = DoorType.Internal;
                                    break;
                                case "ext":
                                    this.type = DoorType.External;
                                    break;
                                default: continue;

                            }
                            continue;
                        }
                        string name = line.Substring(0, separator);
                        string value = line.Substring(separator + 1).Trim();
                        int intvalue = 0;
                        switch (name)
                        {
                            case "airlock":
                                this.airlock = value;
                                break;
                            case "hangar":
                                this.hangar = value;
                                break;
                            case "merge":
                                this.merge = value;
                                break;
                            case "externalVent":
                                this.externalVent = value;
                                break;
                            case "timeout":
                                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out intvalue))
                                {
                                    this.timeout = intvalue;
                                }
                                break;
                        }
                    }
                }
            }
        }
    }

}
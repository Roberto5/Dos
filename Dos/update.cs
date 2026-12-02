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
        void UpdateDoor()
        {
            List<IMyDoor> A = new List<IMyDoor>();
            Doors = new List<Door>();
            MyGTS.GetBlocksOfType(A, Samegrid);
            int kd = 0;
            airlock = null;
            airlock = new List<Airlock>();
            HangarDoors.Clear();
            ExternalVent = null;
            List<IMyAirVent> externalVents = new List<IMyAirVent>();
            MyGTS.GetBlocksOfType(externalVents, vent =>
                vent.CustomName.IndexOf("[externalVent]", StringComparison.OrdinalIgnoreCase) >= 0);
            if (externalVents.Count > 0)
                ExternalVent = externalVents[0];
            Door temp = null;
            
            foreach (IMyDoor door in A)
            {
                temp = null;
                //is an hangar door
                if ((door.GetType().Name == "MyAirtightHangarDoor") || (door.CustomData.Contains("isAnHangarDoor")))
                {
                    HangarData hdata=new HangarData(door.CustomData);
                    if (hdata.name!="")
                    {
                        if (HangarDoors.Find(h => h.name == hdata.name)==null)
                        {
                            HangarDoors.Add(new Hangar(hdata.name, hdata));
                        }
                    }
                }
                //is a door
                if ((door.GetType().Name != "MyAirtightHangarDoor") && (!door.CustomData.Contains("isAnHangarDoor")) )
                {
                    temp = new Door(door, -1);
                    Doors.Add(temp);
                    kd++;
                }

                //find airlock
                if (temp != null)
                {
                    if (temp.data.airlock != "")
                    {//found airlock
                        String name = temp.data.airlock;
                        int k = Airlock.Find(name, airlock);
                        if (k == -1)
                        {
                            //Echo("new airlock " + name);
                            airlock.Add(new Airlock(name));
                            k = airlock.Count - 1;
                        }
                        //has hangar
                        if (temp.data.hangar != "")
                        {
                            List<IMyTerminalBlock> temph = getBlocks(temp.data.hangar + " Vent");
                            if (temph != null)
                            {
                                airlock[k].HangarVent = temph.ConvertAll(x => x as IMyAirVent);
                            }
                        }
                        //has a 
                        //has merge
                        if (temp.data.merge != "")
                        {
                            IMyTerminalBlock merge = MyGTS.GetBlockWithName(temp.data.merge);
                            if (merge != null)
                            {
                                airlock[k].AddBlock(merge, "IMyShipMergeBlock");
                            }
                        }
                        switch(temp.data.type)
                        {
                            case DoorType.Internal:
                                airlock[k].Add(kd, "int");
                                break;
                            case DoorType.External:
                                airlock[k].Add(kd, "ext");
                                break;
                        }
                    }
                }
                

            }
        }
    }
}
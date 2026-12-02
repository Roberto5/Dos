using KeenSoftwareHouse.Library.Extensions;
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
        struct Oxigen
        {
            public float hangar;
            public float airlock;
            public float external;
        }
        class Airlock
        {
            public String name { get; }
            public List<int> intDoor { get; private set; } = new List<int>();
            public List<int> extDoor { get; private set; } = new List<int>();
            public List<IMyAirVent> Vent { get; private set; } = new List<IMyAirVent>();
            public List<IMyInteriorLight> Light { get; private set; } = new List<IMyInteriorLight>();
            public List<IMyAirVent> HangarVent = new List<IMyAirVent>();
            public IMyShipMergeBlock merge { get; private set; }
            public List<IMyTextPanel> LCDs { get; private set; } = new List<IMyTextPanel>();
            public bool enabled = false;
            public Airlock(String name)
            {
                this.name = name;

                List<IMyTerminalBlock> blocks = new List<IMyTerminalBlock>();
                blocks = getBlocks(name + " Vent");
                if (blocks != null) this.Vent.AddList(blocks.ConvertAll<IMyAirVent>(i => i as IMyAirVent));
                blocks = getBlocks(name + " Light");
                if (blocks != null) this.Light.AddList(blocks.ConvertAll<IMyInteriorLight>(i => i as IMyInteriorLight));
                blocks = getBlocks(name + " LCD");
                if (blocks != null)
                {
                    foreach (IMyTerminalBlock i in blocks)
                    {
                        IMyTextPanel p = i as IMyTextPanel;
                        p.ContentType = ContentType.TEXT_AND_IMAGE;
                        p.Alignment = TextAlignment.CENTER;
                        p.FontSize = 4;
                        this.LCDs.Add(p);
                    }
                }
            }
            public void AddBlock(IMyTerminalBlock Item, string Type)
            {

                switch (Type)
                {
                    case "IMyAirVent": this.Vent.Add(Item as IMyAirVent); break;
                    case "IMyInteriorLight": this.Light.Add(Item as IMyInteriorLight); break;
                    case "IMyShipMergeBlock": this.merge = Item as IMyShipMergeBlock; break;
                    case "IMyTextPanel":
                        this.LCDs.Add(Item as IMyTextPanel);
                        (Item as IMyTextPanel).ContentType = ContentType.TEXT_AND_IMAGE;
                        (Item as IMyTextPanel).Alignment = TextAlignment.CENTER;
                        (Item as IMyTextPanel).FontSize = 4; break;
                }
            }
            public void Add(int k, String type)
            {
                switch (type)
                {
                    case "int": this.intDoor.Add(k); break;
                    case "ext": this.extDoor.Add(k); break;
                }
            }
            public void SetLight(String mode)
            {
                Color c = new Color(0, 200, 50); ;//=PressColor;
                float blink = 100f;
                switch (mode)
                {
                    case "Pressurized": c = Default.PressColor; blink = Default.PressBlinkLength; break;
                    case "dePressurized": c = Default.dePressColor; blink = Default.dePressBlinkLength; break;
                }

                for (int i = 0; i < this.Light.Count; i++)
                {
                    this.Light[i].Color = c;
                    this.Light[i].BlinkLength = blink;
                    this.Light[i].BlinkIntervalSeconds = Default.blinkInterval;
                }
            }
            public void SetVent(bool mode)
            {
                foreach (IMyAirVent v in this.Vent)
                    v.Depressurize = mode;
            }
            public void ToggleVent()
            {
                foreach (IMyAirVent v in this.Vent)
                    v.Depressurize = !v.Depressurize;
            }
            public static int Find(String f, List<Airlock> l)
            {
                bool b = true;
                int i;
                for (i = 0; i < l.Count && b; i++)
                    b = l[i].name != f;
                i--;
                return b ? -1 : i;
            }
            public static void Controll(List<Airlock> airlocks)
            {
                // ************************************************* airlock controll ********************************************************
                foreach (Airlock a in airlocks)
                {
                    //recupero le info sull'ossigeno
                    Oxigen oxi = new Oxigen()
                    {
                        hangar = 0,
                        airlock = 0,
                        external = 0
                    };
                    //float air = 0;//hangar air level
                    bool hangarVent = false;
                    if (a.HangarVent.Count > 0)
                    {
                        oxi.hangar = a.HangarVent[0].GetOxygenLevel();
                        hangarVent = true;
                    }
                    if (a.Vent.Count > 0)
                    {
                        oxi.airlock = a.Vent[0].GetOxygenLevel();
                    }
                    //oxigen external
                    if (ExternalVent != null)
                    {
                        oxi.external = ExternalVent.GetOxygenLevel();
                    }
                    /*
                    l'arilock è attivo se:
                    -ha almeno 1 porta interna e una esterna
                    -all'esterno c'è ossigeno >0.9
                    -nell'hangar c'è ossigeno >0.5
                    -il merge è collegato
                    */
                    a.enabled = (a.intDoor.Count > 0)
                        && (a.extDoor.Count > 0)
                        && (oxi.external < 0.8)
                        && (oxi.hangar < 0.5)
                        && !(a.merge?.IsConnected == true);


                    //****** controll if ship is docking
                    bool docked = false;
                    if (a.merge != null) docked = a.merge.IsConnected;


                    //has interior and exterior door?
                    if (a.enabled)
                    {
                        // has vent?
                        if (a.Vent.Count > 0)
                        {
                            //float ox = a.Vent[0].GetOxygenLevel();
                            //@todo ripensare la valvola
                            /*if ((a.Vent[0].Status == VentStatus.Depressurizing) && (ox > 0))
                            {
                                valve.Open(a.name);
                            }
                            if (ox == 0)
                            {
                                valve.Close(a.name);
                            }*/
                            //color change with pressure
                            Color c = new Color(255, 255 * oxi.airlock, 255 * oxi.airlock);
                            for (int j = 0; j < a.Light.Count; j++)
                                a.Light[j].Color = c;
                            if (!a.Vent[0].CanPressurize || (oxi.airlock < 0.5))
                            {
                                //lock int door
                                LockDoor(a.intDoor);
                                UnlockDoor(a.extDoor);
                            }
                            if (oxi.airlock > 0.5)
                            {
                                UnlockDoor(a.intDoor);
                                LockDoor(a.extDoor);
                            }
                        }
                        else
                        {//************************************************************************** no vent ********************************************************
                            // if int is open close ext and lock
                            // if ext is open close int and lock
                            //interior check
                            bool intClose = true, extClose = true;
                            for (int j = 0; j < a.intDoor.Count && intClose; j++)
                            {
                                intClose = Doors[a.intDoor[j]].isClosed();
                            }
                            //exterior check
                            for (int j = 0; j < a.extDoor.Count && extClose; j++)
                            {
                                extClose = Doors[a.extDoor[j]].isClosed();
                            }
                            if (intClose)
                            { //ind door is closed
                                // unlock ext door
                                UnlockDoor(a.extDoor);
                            }
                            else
                            {
                                LockDoor(a.extDoor);
                            }
                            if (extClose)
                            { //ext door is closed
                                // unlock int door
                                UnlockDoor(a.intDoor);
                            }
                            else
                            {
                                LockDoor(a.intDoor);
                            }
                            if ((extClose) && (intClose)) a.SetLight("Pressurized");
                            else a.SetLight("dePressurized");
                        }
                    }
                    else
                    {
                        
                        a.SetLight("disabled");
                        UnlockDoor(a.intDoor);
                        UnlockDoor(a.extDoor);
                        a.SetVent(false);
                        //when open a door open all door
                        bool openingOrOpen = false;
                        foreach (int index in a.intDoor)
                            if (Doors[index].isOpeningOrOpen()) openingOrOpen = true;
                        foreach (int index in a.extDoor)
                            if (Doors[index].isOpeningOrOpen()) openingOrOpen = true;

                        if (openingOrOpen)
                        {
                            foreach (int index in a.intDoor) Doors[index].open();
                            foreach (int index in a.extDoor) Doors[index].open();
                        }
                    }
                    if (a?.LCDs.Count > 0) //***** write lcd
                    {
                        //controllare lo stile
                        String text = "";
                        bool DcloseInt = true;
                        for (int i = 0; (i < a.intDoor.Count) && DcloseInt; i++)
                            DcloseInt = Doors[a.intDoor[i]].isClosed();
                        bool DcloseExt = true;
                        for (int i = 0; (i < a.extDoor.Count) && DcloseExt; i++)
                            DcloseExt = Doors[a.extDoor[i]].isClosed();
                        if (!DcloseInt) text += "Interior door open\n";
                        if (!DcloseExt) text += "Exterior door open\n";
                        if (a.Vent.Count > 0) text += "Oxygen :" + Math.Round(oxi.airlock * 100, 2) + "%\n";
                        if (hangarVent) text += "Hangar oxygen :" + Math.Round(oxi.hangar * 100, 2) + "%\n";
                        if (a.merge != null) text += "Dock " + (docked ? "connected" : "not connected") + "\n";
                        foreach (IMyTextPanel panel in a.LCDs)
                        {
                            panel.WriteText(text);
                        }
                    }
                }
            }
            static void LockDoor(List<int> d)
            {
                for (int i = 0; i < d.Count; i++)
                {
                    if (Doors[d[i]].isClosed()) Doors[d[i]].Lock();
                    else Doors[d[i]].close();
                }
            }
            static void UnlockDoor(List<int> d)
            {
                for (int i = 0; i < d.Count; i++)
                {
                    Doors[d[i]].unLock();
                }
            }
        }
    }
}
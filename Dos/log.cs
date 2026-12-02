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
        //********************************************************* LOG  ********************************************
        class LogItem
        {
            public String name;
            public List<String> message = new List<string>();
            public static int dim = 5;
            // Limit the number of stored messages; if overflow is true, remove the oldest message when a new one is added
            public bool overflow = false;
            public LogItem(string name, String message)
            {
                this.name = name;
                this.message.Add(message);
            }
            public void Add(String message)
            {
                // Remove the oldest message if the limit is exceeded
                if ((this.message.Count >= LogItem.dim) && this.overflow) this.message.RemoveAt(0); 
                this.message.Add(message);
            }
            /**
                * Return a string representation of the log item, including its name and the last logItem.dim messages.
                * @return A string representation of the log item.
                */
            public override String ToString()
            {
                List<string> item;
                if (this.message.Count > LogItem.dim) item = this.message.GetRange(this.message.Count - LogItem.dim - 1, LogItem.dim);
                else item = this.message;
                return this.name + ":\n" + String.Join("\n", item.ToArray()) + "\n";
            }
            public string getCompleteLog()
            {
                return this.name + ":\n" + String.Join("\n", this.message.ToArray()) + "\n";
            }
        }
        class Log
        {
            private List<LogItem> message = new List<LogItem>();
            private List<IMyTextSurface> LCDs = new List<IMyTextSurface>();
            static public bool Echo = false;
            static public bool mode = true;
            static public bool completeLog = false;
            public Log(List<IMyTextSurface> lcd = null)
            {
                this.LCDs = lcd ?? new List<IMyTextSurface>();
            }
            public void Print()
            {
                string str = "";
                foreach (LogItem el in this.message)
                    str += (Log.completeLog ? el.getCompleteLog() : el.ToString()) + "\n";
                foreach (IMyTextSurface display in this.LCDs)
                    display.WriteText(str);
                if (Log.Echo) mEcho(str);

            }
            public void Print(String text, String display = "Debug")
            {
                int i;
                if (Log.mode || (display == "Error"))
                {
                    i = this.message.FindIndex(x => x.name == display);
                    if (i > -1) this.message[i].Add(text);
                    else this.message.Add(new LogItem(display, text));
                }
            }
            public void Error(String text)
            {
                this.Print(text, "Error");
            }
        }
    }
}
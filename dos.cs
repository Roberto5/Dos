// Usage
// ======
// 
// ## How to use
// 
// After the configured timeout, the script automatically closes any door whose
// Custom Data does not contain the exclusion string `noClose`.
// 
// To set a custom timeout for an individual door, add this to its Custom Data:
// 
// ```text
// timeout 10
// ```
// 
// ## Airlock manager
// 
// ### Simple airlock
// 
// You need two doors. Add the following to the interior door's Custom Data:
// 
// ```text
// airlock: name
// int
// ```
// 
// For the exterior door, use `ext` instead of `int`.
// 
// ### Airlock with a vent
// 
// You need two doors and at least one air vent. You can also add a light, a merge
// block, or an exterior (hangar) vent.
// 
// Use the same configuration as for a simple airlock. Names are case-sensitive.
// 
// - Put the air vents in a group named `name Vent`.
// - Put any lights in a group named `name Light`.
// - When the airlock is pressurized, the exterior door is locked.
// - Add a button inside the airlock that runs the programmable block with the
//   command `pressurize name`.
// - Add a button outside the airlock that runs the programmable block with the
//   command `depressurize name`.
// 
// If you set `hangar: nameOfHangar`, the airlock is deactivated when the hangar
// vent detects oxygen.
// 
// For an airlock docking port that uses a merge block, add
// `merge: nameOfMergeBlockWithoutSpace` to the Custom Data.
// 
// ### Airlock door Custom Data
// 
// - `airlock: name`: sets the airlock's name.
// - `int` or `ext`: identifies the interior or exterior door.
// - `hangar: nameOfHangar`: identifies the hangar that deactivates the airlock.
// - `merge: nameOfMergeBlockWithoutSpace`: identifies the merge block used by
//   the airlock.
// - `timeout: n`: sets a custom timeout for this door.
// - `noclose`: disables automatic closing for this door.
// - `isAnHangarDoor`: tells the script to recognize gate blocks as hangar doors.
// 
// ## Hangar manager
// 
// You need at least one hangar door. If the door is a gate, add
// `isAnHangarDoor` to its Custom Data.
// 
// - Put all the hangar doors in a group named `name`.
// - Add `hangar: name` to the Custom Data of at least one hangar door.
// - Put the air vent in a group named `name Vent`.
// - Optionally, put a light in a group named `name Light`.
// - Optionally, set `externalVent: nameOfVent` in the Custom Data.
// 
// Run the programmable block with `open name`, `close name`, or `toggle name` to
// open, close, or toggle the hangar.
// 
// ## External air vent
// 
// Place an air vent outside and add `[externalVent]` to its name to disable
// airlocks when oxygen is detected outside.
// 
// ## Default parameters
// 
// ```text
// CloseTimeout 3       // seconds to wait before closing a door
// TimeoutVacum 5        // seconds to try to depressurize the room
// ExcludeString noClose // string that prevents a door from closing
// 
// // Light parameters
// dePressColor 255,40,40
// PressColor 80,160,255
// dePressBlinkLength 50
// PressBlinkLength 100
// blinkInterval 0.8
// ```
// 
// 
// ## Commands
// 
// Run the programmable block with one of these commands:
// 
// ### Hangar commands
// 
// - `open <hangar-name>`: open the named hangar.
// - `close <hangar-name>`: close the named hangar.
// - `close`: close all doors.
// - `toggle <hangar-name>`: toggle the named hangar between open and closed.
// 
// ### Airlock commands
// 
// - `pressurize <airlock-name>`: pressurize the named airlock.
// - `depressurize <airlock-name>`: depressurize the named airlock.
// - `toggleVent <airlock-name>`: toggle the vent state of the named airlock.
    // Default settings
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
    // The script starts here; do not modify this section.
    // goto https://github.com/Roberto5/Dos for source code and documentation.
    static CustomDataSettings Default=new CustomDataSettings(defaultSettings);static List<Door>Doors=new List<Door>();
static string defaultCustomData=Default.ToString();List<Airlock>airlock=new List<Airlock>();static int time=0;const int
updateInterval=1000;int updatetimer=updateInterval;List<Hangar>HangarDoors=new List<Hangar>();enum DoorType{None=0,Internal=1,External
=2}static Log L;static IMyAirVent ExternalVent;public
 Program
(){if(Me.CustomData.Trim()==""){Me.CustomData=defaultCustomData;}else{ReadCustomData(Me.CustomData,Default);Me.CustomData
=Default.ToString();}Runtime.UpdateFrequency=UpdateFrequency.Update10;mEcho=Echo;MyGTS=GridTerminalSystem;List<
IMyTextSurface>display=new List<IMyTextSurface>();try{display.Add(Me.GetSurface(0));List<IMyTextPanel>debugPanels=new List<
IMyTextPanel>();MyGTS.GetBlocksOfType(debugPanels,panel=>panel.CustomName.IndexOf("[debug]",StringComparison.OrdinalIgnoreCase)>=0);
foreach(IMyTextPanel panel in debugPanels)display.Add(panel);}catch(Exception e){Echo(
"Error occurred while initializing display."+e.Message);}L=new Log(display);}public void
 Save
(){}static System.Action<String>mEcho;static IMyGridTerminalSystem MyGTS;public void
 Main
(string argument,UpdateType updateSource){bool closeAll=false;HangarDoors.ForEach(h=>{if(h.opening)h.Open();});
HangarDoors.ForEach(h=>{if(h.closing)h.Close();});string command="";string value="";argument=argument.Trim();int separator=argument
.IndexOf(' ');if(separator>=0){command=argument.Substring(0,separator).Trim();value=argument.Substring(separator).Trim();
}else{command=argument.Trim();}Airlock a;switch(command){case"toggle":HangarDoors.Find(h=>h.name==value)?.Toggle();break;
case"open":HangarDoors.Find(h=>h.name==value)?.Open();break;case"close":if(value=="")closeAll=true;else HangarDoors.Find(h=>
h.name==value)?.Close();break;case"pressurize":a=airlock.Find(x=>x.name==value);if((a!=null)&&(a.Vent.Count>0)){a.SetVent
(false);}break;case"depressurize":a=airlock.Find(x=>x.name==value);if((a!=null)&&(a.Vent.Count>0)){a.SetVent(true);}break
;case"toggleVent":a=airlock.Find(x=>x.name==value);if((a!=null)&&(a.Vent.Count>0)){a.ToggleVent();}break;}if((argument==
"update")||(updatetimer<=0)){UpdateDoor();updatetimer=updateInterval;}updatetimer--;bool b=false;foreach(Door door in Doors){if(
closeAll)door.close();else{if(door.isOpen()&&!door.data.noclose){b=true;if(door.time==-1)door.time=time+(door.timeout*60);else{
if(time>=door.time)door.close();}}if(door.isClosed())door.time=-1;}}if(!b)time=0;if(Runtime.UpdateFrequency==
UpdateFrequency.Update1)time++;else time+=10;if(b)Runtime.UpdateFrequency=UpdateFrequency.Update1;else Runtime.UpdateFrequency=
UpdateFrequency.Update10;Airlock.Controll(airlock);L.Print();}static void ReadCustomData(String RawData,CustomDataSettings Default){if(
RawData==null||Default==null)return;string[]lines=RawData.Split('\n');for(int i=0;i<lines.Length;i++){string line=lines[i].Trim
();if(line.Length==0)continue;int separator=line.IndexOf(':');if(separator<=0||separator==line.Length-1)continue;string
name=line.Substring(0,separator);string value=line.Substring(separator+1).Trim();int intValue;float floatValue;Color
colorValue;switch(name){case"CloseTimeout":if(int.TryParse(value,NumberStyles.Integer,CultureInfo.InvariantCulture,out intValue))
Default.CloseTimeout=intValue;break;case"TimeoutVacum":if(int.TryParse(value,NumberStyles.Integer,CultureInfo.InvariantCulture,
out intValue))Default.TimeoutVacum=intValue;break;case"ExcludeString":Default.ExcludeString=value;break;case"dePressColor":
if(TryParseColor(value,out colorValue))Default.dePressColor=colorValue;break;case"PressColor":if(TryParseColor(value,out
colorValue))Default.PressColor=colorValue;break;case"dePressBlinkLength":if(float.TryParse(value,NumberStyles.Float,CultureInfo.
InvariantCulture,out floatValue))Default.dePressBlinkLength=floatValue;break;case"PressBlinkLength":if(float.TryParse(value,NumberStyles
.Float,CultureInfo.InvariantCulture,out floatValue))Default.PressBlinkLength=floatValue;break;case"blinkInterval":if(
float.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out floatValue))Default.blinkInterval=floatValue;break;}
}}static bool TryParseColor(string value,out Color color){color=default(Color);string[]components=value.Split(',');if(
components.Length!=3)return false;int red;int green;int blue;if(!int.TryParse(components[0].Trim(),NumberStyles.Integer,
CultureInfo.InvariantCulture,out red)||!int.TryParse(components[1].Trim(),NumberStyles.Integer,CultureInfo.InvariantCulture,out
green)||!int.TryParse(components[2].Trim(),NumberStyles.Integer,CultureInfo.InvariantCulture,out blue))return false;color=new
Color(red,green,blue);return true;}bool Samegrid(IMyDoor a)=>a.CubeGrid==Me.CubeGrid;static List<IMyTerminalBlock>getBlocks(
String name){IMyBlockGroup tempGroup=MyGTS.GetBlockGroupWithName(name);List<IMyTerminalBlock>tempList=new List<
IMyTerminalBlock>();if(tempGroup!=null){tempGroup.GetBlocks(tempList);}else{L.Error("group '"+name+"' not found!");tempList=null;}return
tempList;}struct Oxigen{public float hangar,airlock,external;}class Airlock{public String name{get;}List<int>intDoor{get;set;}=
new List<int>();List<int>extDoor{get;set;}=new List<int>();public List<IMyAirVent>Vent{get;set;}=new List<IMyAirVent>();
List<IMyInteriorLight>Light{get;set;}=new List<IMyInteriorLight>();public List<IMyAirVent>HangarVent=new List<IMyAirVent>();
IMyShipMergeBlock merge{get;set;}List<IMyTextPanel>LCDs{get;set;}=new List<IMyTextPanel>();bool enabled=false;public Airlock(String name)
{this.name=name;List<IMyTerminalBlock>blocks=new List<IMyTerminalBlock>();blocks=getBlocks(name+" Vent");if(blocks!=null)
this.Vent.AddList(blocks.ConvertAll<IMyAirVent>(i=>i as IMyAirVent));blocks=getBlocks(name+" Light");if(blocks!=null)this.
Light.AddList(blocks.ConvertAll<IMyInteriorLight>(i=>i as IMyInteriorLight));blocks=getBlocks(name+" LCD");if(blocks!=null){
foreach(IMyTerminalBlock i in blocks){IMyTextPanel p=i as IMyTextPanel;p.ContentType=ContentType.TEXT_AND_IMAGE;p.Alignment=
TextAlignment.CENTER;p.FontSize=4;this.LCDs.Add(p);}}}public void AddBlock(IMyTerminalBlock Item,string Type){switch(Type){case
"IMyAirVent":this.Vent.Add(Item as IMyAirVent);break;case"IMyInteriorLight":this.Light.Add(Item as IMyInteriorLight);break;case
"IMyShipMergeBlock":this.merge=Item as IMyShipMergeBlock;break;case"IMyTextPanel":this.LCDs.Add(Item as IMyTextPanel);(Item as IMyTextPanel
).ContentType=ContentType.TEXT_AND_IMAGE;(Item as IMyTextPanel).Alignment=TextAlignment.CENTER;(Item as IMyTextPanel).
FontSize=4;break;}}public void Add(int k,String type){switch(type){case"int":this.intDoor.Add(k);break;case"ext":this.extDoor.
Add(k);break;}}void SetLight(String mode){Color c=new Color(0,200,50);;float blink=100f;switch(mode){case"Pressurized":c=
Default.PressColor;blink=Default.PressBlinkLength;break;case"dePressurized":c=Default.dePressColor;blink=Default.
dePressBlinkLength;break;}for(int i=0;i<this.Light.Count;i++){this.Light[i].Color=c;this.Light[i].BlinkLength=blink;this.Light[i].
BlinkIntervalSeconds=Default.blinkInterval;}}public void SetVent(bool mode){foreach(IMyAirVent v in this.Vent)v.Depressurize=mode;}public
void ToggleVent(){foreach(IMyAirVent v in this.Vent)v.Depressurize=!v.Depressurize;}public static int Find(String f,List<
Airlock>l){bool b=true;int i;for(i=0;i<l.Count&&b;i++)b=l[i].name!=f;i--;return b?-1:i;}public static void Controll(List<
Airlock>airlocks){foreach(Airlock a in airlocks){Oxigen oxi=new Oxigen(){hangar=0,airlock=0,external=0};bool hangarVent=false;
if(a.HangarVent.Count>0){oxi.hangar=a.HangarVent[0].GetOxygenLevel();hangarVent=true;}if(a.Vent.Count>0){oxi.airlock=a.
Vent[0].GetOxygenLevel();}if(ExternalVent!=null){oxi.external=ExternalVent.GetOxygenLevel();}a.enabled=(a.intDoor.Count>0)&&
(a.extDoor.Count>0)&&(oxi.external<0.8)&&(oxi.hangar<0.5)&&!(a.merge?.IsConnected==true);bool docked=false;if(a.merge!=
null)docked=a.merge.IsConnected;if(a.enabled){if(a.Vent.Count>0){Color c=new Color(255,255*oxi.airlock,255*oxi.airlock);for(
int j=0;j<a.Light.Count;j++)a.Light[j].Color=c;if(!a.Vent[0].CanPressurize||(oxi.airlock<0.5)){LockDoor(a.intDoor);
UnlockDoor(a.extDoor);}if(oxi.airlock>0.5){UnlockDoor(a.intDoor);LockDoor(a.extDoor);}}else{bool intClose=true,extClose=true;for(
int j=0;j<a.intDoor.Count&&intClose;j++){intClose=Doors[a.intDoor[j]].isClosed();}for(int j=0;j<a.extDoor.Count&&extClose;j
++){extClose=Doors[a.extDoor[j]].isClosed();}if(intClose){UnlockDoor(a.extDoor);}else{LockDoor(a.extDoor);}if(extClose){
UnlockDoor(a.intDoor);}else{LockDoor(a.intDoor);}if((extClose)&&(intClose))a.SetLight("Pressurized");else a.SetLight(
"dePressurized");}}else{a.SetLight("disabled");UnlockDoor(a.intDoor);UnlockDoor(a.extDoor);a.SetVent(false);bool openingOrOpen=false;
foreach(int index in a.intDoor)if(Doors[index].isOpeningOrOpen())openingOrOpen=true;foreach(int index in a.extDoor)if(Doors[
index].isOpeningOrOpen())openingOrOpen=true;if(openingOrOpen){foreach(int index in a.intDoor)Doors[index].open();foreach(int
index in a.extDoor)Doors[index].open();}}if(a?.LCDs.Count>0){String text="";bool DcloseInt=true;for(int i=0;(i<a.intDoor.
Count)&&DcloseInt;i++)DcloseInt=Doors[a.intDoor[i]].isClosed();bool DcloseExt=true;for(int i=0;(i<a.extDoor.Count)&&DcloseExt
;i++)DcloseExt=Doors[a.extDoor[i]].isClosed();if(!DcloseInt)text+="Interior door open\n";if(!DcloseExt)text+=
"Exterior door open\n";if(a.Vent.Count>0)text+="Oxygen :"+Math.Round(oxi.airlock*100,2)+"%\n";if(hangarVent)text+="Hangar oxygen :"+Math.Round
(oxi.hangar*100,2)+"%\n";if(a.merge!=null)text+="Dock "+(docked?"connected":"not connected")+"\n";foreach(IMyTextPanel
panel in a.LCDs){panel.WriteText(text);}}}}static void LockDoor(List<int>d){for(int i=0;i<d.Count;i++){if(Doors[d[i]].
isClosed())Doors[d[i]].Lock();else Doors[d[i]].close();}}static void UnlockDoor(List<int>d){for(int i=0;i<d.Count;i++){Doors[d[i
]].unLock();}}}class Door{long id=0;String name="";public int time=0,timeout=Default.CloseTimeout;IMyDoor obj;public
DoorData data;public Door(IMyDoor obj,int time=-1){this.name=obj.CustomName;this.id=obj.EntityId;this.time=time;this.obj=obj;
this.data=new DoorData(obj.CustomData);this.timeout=this.data.timeout;}public void Lock()=>this.obj.Enabled=false;public
void unLock()=>this.obj.Enabled=true;public void close(){this.time=-1;this.obj.CloseDoor();}public bool isClosed()=>this.obj
.Status==DoorStatus.Closed;public bool isOpen()=>this.obj.Status==DoorStatus.Open;public bool isOpeningOrOpen()=>this.obj
.Status==DoorStatus.Opening||this.obj.Status==DoorStatus.Open;public void open()=>this.obj.OpenDoor();}class DoorData{
public string airlock="",hangar="",merge="";public DoorType type=DoorType.None;string externalVent="";public int timeout=
Default.CloseTimeout;public bool noclose=false;bool isAnHangarDoor=false;public DoorData(string data){if((data!=null)||(data.
Trim()!="")){string[]lines=data.Split('\n');for(int i=0;i<lines.Length;i++){string line=lines[i].Trim();if(line.Length==0)
continue;int separator=line.IndexOf(':');if(separator<=0||separator==line.Length-1){switch(line){case"noclose":this.noclose=true
;break;case"isAnHangarDoor":this.isAnHangarDoor=true;break;case"int":this.type=DoorType.Internal;break;case"ext":this.
type=DoorType.External;break;default:continue;}continue;}string name=line.Substring(0,separator);string value=line.Substring
(separator+1).Trim();int intvalue=0;switch(name){case"airlock":this.airlock=value;break;case"hangar":this.hangar=value;
break;case"merge":this.merge=value;break;case"externalVent":this.externalVent=value;break;case"timeout":if(int.TryParse(value
,NumberStyles.Integer,CultureInfo.InvariantCulture,out intvalue)){this.timeout=intvalue;}break;}}}}}class Hangar{public
String name="";List<IMyDoor>Doors=new List<IMyDoor>();List<IMyAirVent>Vent=new List<IMyAirVent>(),externalVent;List<
IMyFunctionalBlock>lights=new List<IMyFunctionalBlock>();int t=0;public bool opening=false,closing=false;HangarData data;public Hangar(
string name,HangarData Hdata){L.Print("new hangar '"+name+"'","info");this.name=name;this.data=Hdata;this.Doors=getBlocks(name
)?.ConvertAll(x=>x as IMyDoor);if(this.Doors==null){L.Print("hangar '"+name+"' not found","Error");return;}this.Vent=
getBlocks(name+" Vent")?.ConvertAll(x=>x as IMyAirVent)??new List<IMyAirVent>();this.lights=getBlocks(name+" Light")?.ConvertAll(
x=>x as IMyFunctionalBlock)??new List<IMyFunctionalBlock>();foreach(IMyFunctionalBlock l in this.lights){if(l is
IMyReflectorLight){(l as IMyReflectorLight).Color=Default.dePressColor;}else{(l as IMyInteriorLight).Color=Default.dePressColor;(l as
IMyInteriorLight).BlinkIntervalSeconds=Default.blinkInterval;(l as IMyInteriorLight).BlinkLength=Default.dePressBlinkLength;}}this.
externalVent=getBlocks(this.data.externalVent)?.ConvertAll(x=>x as IMyAirVent)??new List<IMyAirVent>();if(ExternalVent!=null)this.
externalVent.Add(ExternalVent);this.t=time;}public void Toggle(){if((this.Doors[0].Status==DoorStatus.Open)||(this.Doors[0].Status==
DoorStatus.Opening))this.Close();else this.Open();}public void Open(){L.Print("open "+this.name,"hangar");this.closing=false;if(!
this.opening&&(this.Doors?[0].Status!=DoorStatus.Open))this.t=time;this.opening=this.Doors?[0].Status!=DoorStatus.Open;L.
Print("external vent :"+this.externalVent?[0].GetOxygenLevel(),"hangar");if((this.externalVent?[0].GetOxygenLevel()??0)<0.5)
this.Vent?.ForEach(v=>{v.Depressurize=true;});else this.Vent?.ForEach(v=>{v.Depressurize=false;});if(((this.Vent?[0].
GetOxygenLevel()??0)==0)||(time>(Default.TimeoutVacum*60)+this.t)||((this.externalVent?[0].GetOxygenLevel()??0)>0.5)){L.Print(
"open with ox :"+this.Vent?[0].GetOxygenLevel(),"hangar");this.Doors?.ForEach(h=>{h.OpenDoor();});}bool done=this.opening;this.lights?.
ForEach(L=>{L.Enabled=done;});}public void Close(){L.Print("close "+this.name,"hangar");this.opening=false;this.closing=((this.
Vent?[0].GetOxygenLevel()??1)<0.9)||(this.Doors[0].Status!=DoorStatus.Closed);this.Vent.ForEach(v=>{v.Depressurize=false;});
bool done=this.closing;this.lights.ForEach(L=>{L.Enabled=done;});this.Doors.ForEach(d=>{d.CloseDoor();});}}class HangarData{
public string name="",externalVent="";public HangarData(string data){if(data.Trim()!=""){string[]lines=data.Split('\n');for(
int i=0;i<lines.Length;i++){string line=lines[i].Trim();if(line.Length==0)continue;int separator=line.IndexOf(':');if(
separator<=0||separator==line.Length-1)continue;string name=line.Substring(0,separator);string value=line.Substring(separator+1).
Trim();switch(name){case"hangar":this.name=value;break;case"externalVent":this.externalVent=value;break;}}}}}class LogItem{
public String name;List<String>message=new List<string>();static int dim=5;bool overflow=false;public LogItem(string name,
String message){this.name=name;this.message.Add(message);}public void Add(String message){if((this.message.Count>=LogItem.dim)
&&this.overflow)this.message.RemoveAt(0);this.message.Add(message);}public override String ToString(){List<string>item;if(
this.message.Count>LogItem.dim)item=this.message.GetRange(this.message.Count-LogItem.dim-1,LogItem.dim);else item=this.
message;return this.name+":\n"+String.Join("\n",item.ToArray())+"\n";}public string getCompleteLog()=>this.name+":\n"+String.
Join("\n",this.message.ToArray())+"\n";}class Log{List<LogItem>message=new List<LogItem>();List<IMyTextSurface>LCDs=new List
<IMyTextSurface>();static bool Echo=false,mode=true,completeLog=false;public Log(List<IMyTextSurface>lcd=null){this.LCDs=
lcd??new List<IMyTextSurface>();}public void Print(){string str="";foreach(LogItem el in this.message)str+=(Log.completeLog
?el.getCompleteLog():el.ToString())+"\n";foreach(IMyTextSurface display in this.LCDs)display.WriteText(str);if(Log.Echo)
mEcho(str);}public void Print(String text,String display="Debug"){int i;if(Log.mode||(display=="Error")){i=this.message.
FindIndex(x=>x.name==display);if(i>-1)this.message[i].Add(text);else this.message.Add(new LogItem(display,text));}}public void
Error(String text)=>this.Print(text,"Error");}struct Settings{public int CloseTimeout,TimeoutVacum;public string
ExcludeString;public Color dePressColor,PressColor;public float dePressBlinkLength,PressBlinkLength,blinkInterval;}class
CustomDataSettings{public int CloseTimeout=3,TimeoutVacum=5;public string ExcludeString="noClose";public Color dePressColor=new Color(255,
40,40),PressColor=new Color(80,160,255);public float dePressBlinkLength=50f,PressBlinkLength=100f,blinkInterval=.8f;public
CustomDataSettings(Settings source){CloseTimeout=source.CloseTimeout;TimeoutVacum=source.TimeoutVacum;ExcludeString=source.ExcludeString;
dePressColor=source.dePressColor;PressColor=source.PressColor;dePressBlinkLength=source.dePressBlinkLength;PressBlinkLength=source.
PressBlinkLength;blinkInterval=source.blinkInterval;}public override string ToString()=>"CloseTimeout: "+CloseTimeout+"\n"+
"TimeoutVacum: "+TimeoutVacum+"\n"+"ExcludeString: "+ExcludeString+"\n"+"dePressColor: "+dePressColor.ToString()+"\n"+"PressColor: "+
PressColor.ToString()+"\n"+"dePressBlinkLength: "+dePressBlinkLength+"\n"+"PressBlinkLength: "+PressBlinkLength+"\n"+
"blinkInterval: "+blinkInterval+"\n";}void UpdateDoor(){List<IMyDoor>A=new List<IMyDoor>();Doors=new List<Door>();MyGTS.GetBlocksOfType(A
,Samegrid);int kd=0;airlock=null;airlock=new List<Airlock>();HangarDoors.Clear();ExternalVent=null;List<IMyAirVent>
externalVents=new List<IMyAirVent>();MyGTS.GetBlocksOfType(externalVents,vent=>vent.CustomName.IndexOf("[externalVent]",
StringComparison.OrdinalIgnoreCase)>=0);if(externalVents.Count>0)ExternalVent=externalVents[0];Door temp=null;foreach(IMyDoor door in A)
{temp=null;if((door.GetType().Name=="MyAirtightHangarDoor")||(door.CustomData.Contains("isAnHangarDoor"))){HangarData
hdata=new HangarData(door.CustomData);if(hdata.name!=""){if(HangarDoors.Find(h=>h.name==hdata.name)==null){HangarDoors.Add(
new Hangar(hdata.name,hdata));}}}if((door.GetType().Name!="MyAirtightHangarDoor")&&(!door.CustomData.Contains(
"isAnHangarDoor"))){temp=new Door(door,-1);Doors.Add(temp);kd++;}if(temp!=null){if(temp.data.airlock!=""){String name=temp.data.airlock;
int k=Airlock.Find(name,airlock);if(k==-1){airlock.Add(new Airlock(name));k=airlock.Count-1;}if(temp.data.hangar!=""){List<
IMyTerminalBlock>temph=getBlocks(temp.data.hangar+" Vent");if(temph!=null){airlock[k].HangarVent=temph.ConvertAll(x=>x as IMyAirVent);}}
if(temp.data.merge!=""){IMyTerminalBlock merge=MyGTS.GetBlockWithName(temp.data.merge);if(merge!=null){airlock[k].AddBlock
(merge,"IMyShipMergeBlock");}}switch(temp.data.type){case DoorType.Internal:airlock[k].Add(kd,"int");break;case DoorType.
External:airlock[k].Add(kd,"ext");break;}}}}}

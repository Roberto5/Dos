Usage
======

## How to use

After the configured timeout, the script automatically closes any door whose
Custom Data does not contain the exclusion string `noClose`.

To set a custom timeout for an individual door, add this to its Custom Data:

```text
timeout 10
```

## Airlock manager

### Simple airlock

You need two doors. Add the following to the interior door's Custom Data:

```text
airlock: name
int
```

For the exterior door, use `ext` instead of `int`.

### Airlock with a vent

You need two doors and at least one air vent. You can also add a light, a merge
block, or an exterior (hangar) vent.

Use the same configuration as for a simple airlock. Names are case-sensitive.

- Put the air vents in a group named `name Vent`.
- Put any lights in a group named `name Light`.
- When the airlock is pressurized, the exterior door is locked.
- Add a button inside the airlock that runs the programmable block with the
  command `pressurize name`.
- Add a button outside the airlock that runs the programmable block with the
  command `depressurize name`.

If you set `hangar: nameOfHangar`, the airlock is deactivated when the hangar
vent detects oxygen.

For an airlock docking port that uses a merge block, add
`merge: nameOfMergeBlockWithoutSpace` to the Custom Data.

### Airlock door Custom Data

- `airlock: name`: sets the airlock's name.
- `int` or `ext`: identifies the interior or exterior door.
- `hangar: nameOfHangar`: identifies the hangar that deactivates the airlock.
- `merge: nameOfMergeBlockWithoutSpace`: identifies the merge block used by
  the airlock.
- `timeout: n`: sets a custom timeout for this door.
- `noclose`: disables automatic closing for this door.
- `isAnHangarDoor`: tells the script to recognize gate blocks as hangar doors.

## Hangar manager

You need at least one hangar door. If the door is a gate, add
`isAnHangarDoor` to its Custom Data.

- Put all the hangar doors in a group named `name`.
- Add `hangar: name` to the Custom Data of at least one hangar door.
- Put the air vent in a group named `name Vent`.
- Optionally, put a light in a group named `name Light`.
- Optionally, set `externalVent: nameOfVent` in the Custom Data.

Run the programmable block with `open name`, `close name`, or `toggle name` to
open, close, or toggle the hangar.

## External air vent

Place an air vent outside and add `[externalVent]` to its name to disable
airlocks when oxygen is detected outside.

## Default parameters

```text
CloseTimeout 3       // seconds to wait before closing a door
TimeoutVacum 5        // seconds to try to depressurize the room
ExcludeString noClose // string that prevents a door from closing

// Light parameters
dePressColor 255,40,40
PressColor 80,160,255
dePressBlinkLength 50
PressBlinkLength 100
blinkInterval 0.8
```


## Commands

Run the programmable block with one of these commands:

### Hangar commands

- `open <hangar-name>`: open the named hangar.
- `close <hangar-name>`: close the named hangar.
- `close`: close all doors.
- `toggle <hangar-name>`: toggle the named hangar between open and closed.

### Airlock commands

- `pressurize <airlock-name>`: pressurize the named airlock.
- `depressurize <airlock-name>`: depressurize the named airlock.
- `toggleVent <airlock-name>`: toggle the vent state of the named airlock.
# Vision Belt simulator

A desktop emulator for the Vision Belt capstone concept: nearby obstacles are
mapped to 12 vibration motors around an elliptical belt. The current profile
uses the team-confirmed three front-facing sensor zones, with four motors per
sensor. Range and field-of-view values remain provisional until the exact
sensor model is confirmed.

## Run the demo

From Rider, set `TophBeltSimulator.GUI` as the startup project and press Run.
Or from a terminal in this folder:

```bash
dotnet run --project TophBeltSimulator.GUI/TophBeltSimulator.GUI.csproj
```

## Demo flow

1. Start in **Exploration Mode**. Each orange circle is an obstacle. Its label
   is the exact wearer-to-obstacle distance in meters.
2. Drag an obstacle around the room. The nearest-distance display, named
   strongest motor, motor output list, and cyan motor on the elliptical belt
   update together. Brighter/larger cyan means stronger vibration.
3. Click **Add obstacle** or click unused room space to add additional objects.
4. Click **Start walking demo**, then use the arrow keys. Follow the solid
   corridor walls, avoid orange obstacles, and reach the green exit while using
   the directional motor feedback.

## How the model works

The engine remains separate from the Avalonia user interface. `SensorArray`
measures each obstacle from the wearer position; `SensorProcessor` gathers the
nearest reading in each sensor direction; and `HapticMapper` converts distance
to motor intensity using `1 / distance` (capped at 100%). The GUI only renders
that engine state and presents the distance in meters.

## Quick verification

```bash
dotnet build TophBeltSimulator.sln
dotnet run --project TophBeltSimulator/TophBeltSimulator.csproj
```

The console scenario provides a compact check that the four directions produce
the expected non-zero motor intensities.

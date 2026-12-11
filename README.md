# Vision Belt (Toph Belt)

**ECE 4710 — ECE Senior Capstone**

**Final presentation:** December 11, 2026

The Vision Belt is a wearable haptic spatial-awareness prototype. A forward-facing time-of-flight sensor measures nearby objects and an ESP32 translates the measurement into directional vibration feedback around a belt. The project explores a non-visual way to communicate the proximity and horizontal direction of obstacles to a wearer.

This repository is the final record of the project: research-era firmware, the implemented ESP32 firmware, a desktop simulator, enclosure models and iterations, wiring/design diagrams, photographs, and demonstration videos.

## Team

- William Michaels
- David Brown
- Elden Harrison
- Luke Jones

All four members contributed to the ECE 4710 Senior Capstone project. 

## Project outcome

The implemented prototype uses an ESP32, an ST VL53L5CX 8×8 time-of-flight ranging sensor, and four vibration motors. The firmware:

- samples the sensor at 10 Hz over I²C;
- accepts valid ranging zones and finds the closest target in each of four horizontal sectors;
- independently drives the far-left, left, right, and far-right motors with PWM; and
- increases vibration strength as an in-range target becomes closer, while disabling the motors on sensor communication or frame-read errors.

The repository also contains a .NET/Avalonia desktop simulator used to visualize haptic feedback, obstacle placement, and a walking demonstration. Its three-sensor-zone / twelve-motor layout is a simulator model for presentation and exploration; it is distinct from the four-motor hardware firmware.

> **Safety note:** This is a capstone prototype, not a certified mobility, navigation, or safety device. It must not be relied upon as a wearer’s only obstacle-detection aid.

## System architecture

```text
Nearby object
     ↓
VL53L5CX 8×8 time-of-flight sensor
     ↓  I²C (SDA 21, SCL 22)
ESP32 firmware: validate zones → nearest target per sector → distance-to-PWM mapping
     ↓  GPIO PWM control signals
MOSFET/transistor motor-driver circuitry
     ↓
Four vibration motors on the belt
```

The motor GPIO pins provide control signals only. The motors require suitable external driver circuitry, an appropriate power source, and a common ground with the ESP32.

## Hardware implementation

| Item | Implemented configuration |
| --- | --- |
| Controller | ESP32 |
| Range sensor | ST VL53L5CX time-of-flight sensor in 8×8 mode |
| Sensor bus | I²C at 400 kHz; SDA GPIO 21, SCL GPIO 22 |
| Sensor enable/reset | LPn GPIO 18 |
| Haptics | Four independently controlled vibration motors |
| Motor outputs | Far left: GPIO 27; left: GPIO 26; right: GPIO 25; far right: GPIO 33 |
| PWM | ESP-IDF LEDC, 10-bit duty cycle, 200 Hz |
| Distance response | 100 mm or closer: 100%; 101–1599 mm: linear 100% to 35%; 1600 mm or farther: off |

The sensor’s eight rows are grouped in pairs. In the current physical orientation, sensor rows 1–2 drive the far-right motor, rows 3–4 the right motor, rows 5–6 the left motor, and rows 7–8 the far-left motor. See [`toph_belt/README.md`](toph_belt/README.md) for wiring, orientation, tuning constants, and troubleshooting.

## Material Belt Development
The belt’s material component was developed through several iterations. The initial prototype was made from a piece of scrap fabric cut to the required length. With assistance from a seamstress, we created a two-layer fabric belt with space between the layers for components such as the battery. This version also used Velcro closures so it could wrap around the user’s waist.

After testing the first version, we found that the microcontrollers did not fit securely inside the belt and that the design did not accommodate users with different waist sizes. To address these issues, we added additional Velcro adjustment points, created dedicated pouches for each LiDAR sensor, and added small slots to hold each of the 12 vibration motors.

After three to four design iterations, we produced the final belt design. Holes were then added to route the wiring through the belt and to allow the sensors an unobstructed field of view.


## Three-semester development record

| Semester | Work completed |
| --- | --- |
| 1 — Research and scope | Conducted project research, evaluated the concept, and defined the project scope. |
| 2 — Resources and initial implementation | Gathered project resources, defined the implementation approach, and began implementation work. |
| 3 — Implementation, testing, and reporting | Completed the full project implementation; developed and tested the firmware and simulator; produced the enclosure, diagrams, media, and final reporting materials. |

## Repository guide

| Location | Purpose |
| --- | --- |
| [`toph_belt/`](toph_belt) | Final ESP-IDF firmware project for the physical ESP32/VL53L5CX/four-motor prototype. |
| [`TophBeltSimulator/`](TophBeltSimulator) | .NET 8 simulator, including the reusable simulation engine and Avalonia desktop presentation interface. |
| [`Vision Belt Diagrams/`](Vision%20Belt%20Diagrams) | System diagrams, visual concepts, wiring illustrations, enclosure photos/renders, 3D-model iterations, and demonstration media. |
| [`pio_old/`](pio_old) | Earlier PlatformIO/ESP-IDF work, retained as an implementation-history artifact rather than the final firmware. |
| [`README.md`](README.md) | This final-project overview and file inventory. |

## Running the software

### Physical firmware

Install a compatible ESP-IDF environment, connect the hardware, then run from `toph_belt/`:

```bash
idf.py set-target esp32
idf.py build
idf.py -p PORT flash monitor
```

Replace `PORT` with the board’s serial device, such as `/dev/ttyUSB0` on many Linux systems. Exit the monitor with `Ctrl+]`.

### Desktop simulator

The simulator targets .NET 8. From `TophBeltSimulator/`:

```bash
dotnet build TophBeltSimulator.sln
dotnet run --project TophBeltSimulator.GUI/TophBeltSimulator.GUI.csproj
```

The GUI supports obstacle placement and dragging, an exploration scene, and a keyboard-driven walking demonstration. The separate console project can be run with:

```bash
dotnet run --project TophBeltSimulator/TophBeltSimulator.csproj
```

## File inventory

The following inventory describes the intentional project files. Build products such as `toph_belt/build/`, Python bytecode in `__pycache__/`, IDE caches, and operating-system metadata are generated locally and are not source deliverables. Files ending in `:Zone.Identifier` are Windows download-origin metadata; they do not contain project logic or documentation.

### Final ESP32 firmware — `toph_belt/`

| File | Contents |
| --- | --- |
| `CMakeLists.txt` | Top-level ESP-IDF/CMake project declaration for `toph_belt`. |
| `main/CMakeLists.txt` | Registers the application source and VL53L5CX driver sources and declares required ESP-IDF components. |
| `main/toph_belt_main.c` | Final application: I²C callbacks, sensor initialization, motor/PWM setup, 8×8 zone-to-sector mapping, nearest-target selection, distance-to-intensity conversion, and continuous control loop. |
| `main/vl53l5cx/vl53l5cx_api.c` | STMicroelectronics VL53L5CX driver implementation. |
| `main/vl53l5cx/vl53l5cx_api.h` | Public API, structures, options, and constants for the VL53L5CX driver. |
| `main/vl53l5cx/vl53l5cx_buffers.h` | Sensor firmware/configuration and calibration data buffers used by the driver. |
| `main/vl53l5cx/platform.c` | Platform-layer implementation supporting the VL53L5CX driver. |
| `main/vl53l5cx/platform.h` | Platform-layer declarations and callback definitions. |
| `main/vl53l5cx/LICENSE.md` | License and notice for the STMicroelectronics driver material. |
| `README.md` | Firmware-specific hardware wiring, mapping, response curve, build instructions, tuning notes, and troubleshooting. |
| `pytest_toph_belt.py` | ESP-IDF/pytest embedded, host, and QEMU startup checks that look for the application-ready log message. |
| `sdkconfig`, `sdkconfig.ci`, `sdkconfig.old` | ESP-IDF configuration snapshots for the project, CI, and an earlier configuration. |
| `.clangd` | Clangd language-server configuration. |
| `.gitignore` | Ignores firmware build and local development artifacts. |
| `.vscode/settings.json` | Local Visual Studio Code settings for this firmware project. |

### Simulator — `TophBeltSimulator/`

| File | Contents |
| --- | --- |
| `README.md` | Simulator-specific overview, controls, model description, and verification commands. |
| `TophBeltSimulator.sln` | Visual Studio solution containing the engine and GUI projects. |
| `global.json` | Pins the .NET SDK family to 8.0 with minor-version roll-forward. |
| `.gitignore` | Ignores .NET build output and user-specific IDE files. |
| `TophBeltSimulator/TophBeltSimulator.csproj` | .NET 8 console simulation-engine project definition. |
| `TophBeltSimulator/Program.cs` | Console sample that creates a scene, runs one simulation step, and prints motor intensities. |
| `TophBeltSimulator/Environment/SimulationEnvironment.cs` | Stores and manages simulated obstacles and walls. |
| `TophBeltSimulator/Simulation/Simulation.cs` | Coordinates sensing, processing, and mapping readings onto belt motors. |
| `TophBeltSimulator/Processing/SensorProcessor.cs` | Collects readings from every configured simulated sensor. |
| `TophBeltSimulator/Sensors/ISensor.cs` | Interface defining sensor position, direction, field of view, range, and scanning behavior. |
| `TophBeltSimulator/Sensors/LidarSensor.cs` | Simulated LiDAR sensor: considers point obstacles and wall segments within its field of view and range. |
| `TophBeltSimulator/Sensors/SensorArray.cs` | Builds sensor arrays, supports directional layouts and mounting offsets, and updates sensor locations with the wearer. |
| `TophBeltSimulator/Haptics/HapticMapper.cs` | Converts a simulated distance reading into capped inverse-distance vibration intensity. |
| `TophBeltSimulator/Haptics/TophBelt.cs` | Creates and positions the simulated vibration motors and turns them all off when needed. |
| `TophBeltSimulator/Haptics/VibrationMotor.cs` | Represents one motor’s location and vibration state. |
| `TophBeltSimulator/Models/Point2D.cs` | Immutable two-dimensional coordinate value. |
| `TophBeltSimulator/Models/Obstacle.cs` | Point-obstacle model. |
| `TophBeltSimulator/Models/Wall.cs` | Line-segment wall model. |
| `TophBeltSimulator/Models/SensorReading.cs` | Distance result returned by a simulated sensor. |
| `TophBeltSimulator/Models/VibrationState.cs` | Stores a motor’s current normalized intensity. |
| `TophBeltSimulator.GUI/TophBeltSimulator.GUI.csproj` | .NET 8 Avalonia desktop application project; references the simulation engine. |
| `TophBeltSimulator.GUI/Program.cs` | Avalonia application entry point and desktop-lifetime setup. |
| `TophBeltSimulator.GUI/App.axaml` | Application-level Avalonia theme and style declaration. |
| `TophBeltSimulator.GUI/App.axaml.cs` | Loads the Avalonia application and creates the main window. |
| `TophBeltSimulator.GUI/MainWindow.axaml` | XAML layout for the simulator window, canvas, controls, and motor-output panel. |
| `TophBeltSimulator.GUI/MainWindow.axaml.cs` | GUI behavior: rendering, obstacle interaction, sensor fields, motor display, walking maze, collision checks, and dashboard updates. |
| `TophBeltSimulator.GUI/app.manifest` | Windows compatibility manifest for the GUI application. |

### Design, hardware, and media — `Vision Belt Diagrams/`

| File or file set | Contents |
| --- | --- |
| `VisionBelt-How-It-Works-Technical.png` | Technical explanation of the sensing-to-haptics concept. |
| `VisionBelt-Components.png` | Visual component overview. |
| `VisionBelt-Layout-Overview.png` | Overall belt layout illustration. |
| `VisionBelt-Wiring-Overview.png` | Wiring overview illustration. |
| `VisionBelt-Wiring-Overview-Blue-Corrected.png` | Corrected blue version of the wiring overview. |
| `professional-enclosure-wiring.png` | Enclosure and wiring presentation image. |
| `professional-enclosure.png` | Professional enclosure presentation image. |
| `Belt Diagram.png` | Belt system diagram. |
| `Angle Diagram.png` | Sensor/belt angle diagram. |
| `VisionBelt-Wearer-Sketch.png`, `VisionBelt-Wearer-Sketch-Full.png` | Wearer concept sketches. |
| `VisionBelt-Wearer-Professional.png`, `VisionBelt-Wearer-Professional-Full.png` | Polished wearer concept renderings. |
| `VisionBelt-Piece.png`, `VisionBelt-Piece-Professional.png` | Individual belt-piece concept and polished rendering. |
| `VisionBeltParts.HEIC` | Photograph of belt parts/components. |
| `Full Belt Overview.HEIC` | Photograph showing the complete belt assembly. |
| `Belt Still.HEIC` | Still photograph of the belt. |
| `MosfetDriver_connected_to_four_motors.HEIC` | Photograph of the MOSFET motor-driver connection to four motors. |
| `Sensor_Haptic Demonstration1.2.MOV` | Sensor and haptic feedback demonstration video. |
| `Encased Model Demonstration.MOV` | Demonstration video of the encased model. |
| `Vision Belt Intro and Live Demo.mp4` | Project introduction and live-demo video. |
| `3D Model Iterations/robot_enclosures.scad` | OpenSCAD source for the five-piece enclosure and assembly, including dimensions, cutouts, mounting features, and locking geometry. |
| `3D Model Iterations/Version 1 Apart.png`, `Version 1 Together.png` | First enclosure iteration shown exploded and assembled. |
| `3D Model Iterations/Version 2 Apart.png`, `Version 2 Together.png` | Second enclosure iteration shown exploded and assembled. |
| `3D Model Iterations/Version 3 Apart.png`, `Version 3 Together.png` | Third enclosure iteration shown exploded and assembled. |
| `3D Model Iterations/Version 4 Apart.png`, `Version 4 Together.png` | Fourth enclosure iteration shown exploded and assembled. |
| `3D Model Iterations/Final Version Apart.png`, `Final Version Together.png` | Final enclosure shown exploded and assembled. |
| `3D Model Iterations/sus` | Small project artifact with no readable project content. |

### Earlier implementation archive — `pio_old/`

| File | Contents |
| --- | --- |
| `platformio.ini` | PlatformIO configuration for an ESP32 NodeMCU-32S board, including monitor settings. |
| `CMakeLists.txt` | Earlier ESP-IDF project configuration, named `Wifi-Manager`. |
| `src/CMakeLists.txt` | Automatically generated CMake source-discovery and component-registration file. |
| `src/main.c` | Early ESP32 GPIO blink program used to verify flashing and basic board operation. |
| `src/form.html` | Simple HTML form for SSID and password input; retained from the earlier Wi-Fi-manager work. |
| `sdkconfig.esp32dev`, `sdkconfig.nodemcu-32s` | ESP-IDF configuration files for the earlier ESP32 board variants. |
| `include/README` | PlatformIO template documentation for shared header files. |
| `lib/README` | PlatformIO template documentation for private libraries. |
| `test/README` | PlatformIO template documentation for unit tests. |
| `.gitignore` | Earlier project ignore rules. |
| `.vscode/extensions.json`, `.vscode/settings.json` | Visual Studio Code extension recommendations and workspace settings. |

### Root and metadata files

| File | Contents |
| --- | --- |
| `README.md` | This final README. |
| `.DS_Store` | macOS Finder metadata; not part of the project implementation. |
| `*:Zone.Identifier` files | Windows alternate-data-stream exports indicating download origin; they are non-functional metadata paired with their similarly named files. |

## Third-party software and acknowledgments

The VL53L5CX driver in `toph_belt/main/vl53l5cx/` is supplied by STMicroelectronics and retains its included license and notices. The desktop simulator uses Avalonia packages identified in `TophBeltSimulator.GUI.csproj`. ESP-IDF, PlatformIO, .NET, and Avalonia are development dependencies; consult their respective licenses and documentation when redistributing or extending the project.

## Repository status

This repository intentionally preserves intermediate work alongside the final implementation so the capstone’s progression is visible. For the physical prototype, begin with `toph_belt/`; for an interactive presentation or conceptual test environment, begin with `TophBeltSimulator/`; and for build evidence and visual documentation, see `Vision Belt Diagrams/`.

# Toph Belt

Toph Belt is an ESP-IDF firmware project that turns the 8x8 ranging grid from
an ST VL53L5CX time-of-flight sensor into directional haptic feedback. Four
vibration motors represent four horizontal sectors. An object closer to the
wearer produces a stronger vibration in the motor for its sector.

## How it works

The firmware samples the VL53L5CX at 10 Hz in 8x8 mode. For each frame, it:

1. Accepts only zones containing a target with a valid ranging status (`5` or
   `9`) and a positive distance.
2. Groups every two grid rows into one directional sector.
3. Keeps the closest target in each sector.
4. Converts that distance to a 0--100% PWM duty cycle and updates all four
   motors independently.

More than one motor may run at once. If I2C communication or frame retrieval
fails, the firmware turns every motor off.

## Hardware connections

| Device | ESP32 GPIO | Notes |
| --- | ---: | --- |
| VL53L5CX SDA | 21 | I2C data; internal pull-up enabled |
| VL53L5CX SCL | 22 | I2C clock at 400 kHz; internal pull-up enabled |
| VL53L5CX LPn | 18 | Sensor enable/reset control |
| Far-left motor | 27 | LEDC channel 0 |
| Left motor | 26 | LEDC channel 1 |
| Right motor | 25 | LEDC channel 2 |
| Far-right motor | 33 | LEDC channel 4 |

The motor GPIO pins supply PWM control signals, not motor power. Drive motors
through suitable transistor/MOSFET driver circuitry and provide an appropriate
external power supply with a common ground to the ESP32.

## Sensor-to-motor mapping

The VL53L5CX reports 64 zones as eight consecutive rows. The first rows map to
the rightmost motor and the last rows map to the leftmost motor in the current
firmware orientation:

| Sensor grid rows | Motor | GPIO |
| --- | --- | ---: |
| 1--2 | Far right | 33 |
| 3--4 | Right | 25 |
| 5--6 | Left | 26 |
| 7--8 | Far left | 27 |

Mount the sensor so this orientation matches the belt. To reverse the physical
direction, reverse the mapping in `motor_for_zone()` or the motor table in
`main/toph_belt_main.c`.

## Distance response

| Target distance | Motor output |
| --- | --- |
| 100 mm or closer | 100% duty cycle |
| 101--1599 mm | Linear response from 100% down to 35% |
| 1600 mm or farther | Off |

These values are defined near the top of `main/toph_belt_main.c` as
`FULL_DISTANCE_MM`, `OFF_DISTANCE_MM`, and `MIN_PERCENT`. Adjust them to tune
the belt's range and minimum perceptible feedback.

## Build and flash

This project requires an ESP-IDF environment compatible with the `idf.py`
tool. From the project root:

```bash
idf.py set-target esp32
idf.py build
idf.py -p PORT flash monitor
```

Replace `PORT` with the serial device for the development board (for example,
`/dev/ttyUSB0` on many Linux systems). Exit the serial monitor with
`Ctrl+]`. A successful startup prints:

```text
I (...) lidar_motors: Lidar active: GPIO 27, 26, 25, 33 map left to right
```

## Project layout

```text
.
├── CMakeLists.txt                 ESP-IDF project configuration
├── main/
│   ├── CMakeLists.txt             Application component and dependencies
│   ├── toph_belt_main.c           Haptic-control application
│   └── vl53l5cx/                  ST VL53L5CX driver and ESP-IDF adapter
└── pytest_toph_belt.py            ESP-IDF/QEMU startup tests
```

`main/toph_belt_main.c` contains the project-specific behavior and documents
each function. The files under `main/vl53l5cx/` are the ST sensor driver plus
the small ESP-IDF platform adapter; avoid modifying the driver itself when
tuning belt behavior.

## Troubleshooting

- If startup stops before `Lidar active`, confirm SDA, SCL, LPn, power, and
  ground connections; also verify the sensor uses its default I2C address.
- If no motors respond, verify each motor driver has a common ground with the
  ESP32 and check the GPIO-to-driver wiring in the table above.
- If vibration direction is reversed, change the sensor mounting orientation or
  update `motor_for_zone()` as described in the mapping section.
- If output is too weak or too sensitive, tune the three distance constants and
  rebuild the firmware.

## License and attribution

The VL53L5CX driver in `main/vl53l5cx/` is supplied by STMicroelectronics and
retains its included license and notices. Project-specific firmware and
documentation are in the project root and `main/`.

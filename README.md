# VR HW3: Arduino ↔ VR Two-Way Control

## Features
- **Arduino → VR**: Rotating the potentiometer rotates a cube in the VR scene.
- **VR → Arduino**: Dragging a slider in VR controls the servo motor (0–180°).

## Hardware
- Arduino UNO
- 10kΩ potentiometer → A0
- SG90 servo motor → D9

## Files
- `Arduino/VRBridge/VRBridge.ino` — Arduino sketch (sends pot value, receives servo angle)
- `Assets/ArduinoBridge.cs` — Unity script (serial communication, 9600 baud)

## How to Run
1. Upload `VRBridge.ino` to Arduino UNO.
2. Open the project in Unity 6, open the `VR Room` scene.
3. Set `Port Name` (e.g. COM3) on the ArduinoBridge object.
4. Close the Arduino Serial Monitor, then press Play.

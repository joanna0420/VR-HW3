// VR HW3: Arduino <-> Unity bridge
// Potentiometer (A0) -> sends 0-1023 to Unity every 50 ms
// Unity sends "angle\n" (0-180) -> servo on pin 9

#include <Servo.h>

const int POT_PIN = A0;
const int SERVO_PIN = 9;

Servo servo;
unsigned long lastSend = 0;
String inBuf = "";

void setup() {
  Serial.begin(9600);
  servo.attach(SERVO_PIN);
  servo.write(90);   // start in the middle
}

void loop() {
  // 1) Sensor -> Unity
  if (millis() - lastSend >= 50) {
    lastSend = millis();
    Serial.println(analogRead(POT_PIN));
  }

  // 2) Unity -> Servo
  while (Serial.available()) {
    char c = Serial.read();
    if (c == '\n') {
      int angle = constrain(inBuf.toInt(), 0, 180);
      servo.write(angle);
      inBuf = "";
    } else if (c != '\r') {
      inBuf += c;
    }
  }
}

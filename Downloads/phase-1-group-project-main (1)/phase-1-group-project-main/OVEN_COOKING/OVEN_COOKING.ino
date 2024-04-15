const int led1Pin = 7;
const int led2Pin = 6;
const int led3Pin = 5;
const int led4Pin = 4;
const int buzzerPin = 3;
const int startButtonPin = A0;
const unsigned long bakingTime = 10000;
bool isBaking = false;
unsigned long startTime = 0;

#define NOTE_C4  262
#define NOTE_CS4 277
#define NOTE_D4  294
#define NOTE_DS4 311
#define NOTE_E4  330
#define NOTE_F4  349
#define NOTE_FS4 370
#define NOTE_G4  392
#define NOTE_GS4 415
#define NOTE_A4  440
#define NOTE_AS4 466
#define NOTE_B4  494
#define NOTE_C5  523
#define NOTE_CS5 554
#define NOTE_D5  587
#define NOTE_DS5 622
#define NOTE_E5  659
#define NOTE_F5  698
#define NOTE_FS5 740
#define NOTE_G5  784
#define NOTE_GS5 831
#define NOTE_A5  880
#define NOTE_AS5 932
#define NOTE_B5  988
#define NOTE_C6  1047
#define NOTE_REST 0

const int marioMelody[] = {
  // Note frequencies (Hz)
  NOTE_E5, NOTE_E5, NOTE_REST, NOTE_E5, NOTE_REST, NOTE_C5, NOTE_E5, NOTE_REST, NOTE_G5, NOTE_REST, NOTE_REST,  NOTE_G4, NOTE_REST,  NOTE_REST, NOTE_C5, NOTE_REST, NOTE_G4, NOTE_REST, NOTE_REST, NOTE_E4, NOTE_REST, NOTE_REST, NOTE_A4, NOTE_REST, NOTE_B4, NOTE_REST, NOTE_AS4, NOTE_A4, NOTE_G4, NOTE_REST, NOTE_E5, NOTE_G5, NOTE_A5, NOTE_REST, NOTE_F5, NOTE_G5, NOTE_REST, NOTE_E5, NOTE_REST, NOTE_C5, NOTE_D5, NOTE_B4, NOTE_REST, NOTE_C5, NOTE_REST, NOTE_G4, NOTE_REST, NOTE_REST, NOTE_E4, NOTE_REST, NOTE_REST, NOTE_A4, NOTE_REST, NOTE_B4, NOTE_REST, NOTE_AS4, NOTE_A4, NOTE_G4, NOTE_REST, NOTE_E5, NOTE_G5, NOTE_A5, NOTE_REST, NOTE_F5, NOTE_G5, NOTE_REST, NOTE_E5, NOTE_REST, NOTE_C5, NOTE_D5, NOTE_B4, NOTE_REST
};

const int noteDuration = 200; // 

unsigned long previousMelodyTime = 0;
const unsigned long melodyInterval = 100;

void setup() {
  pinMode(led1Pin, OUTPUT);
  pinMode(led2Pin, OUTPUT);
  pinMode(led3Pin, OUTPUT);
  pinMode(led4Pin, OUTPUT);
  pinMode(buzzerPin, OUTPUT);
  pinMode(startButtonPin, INPUT_PULLUP);
  turnOffLEDs();
  turnOffBuzzer();
}

void loop() {
  unsigned long currentMillis = millis();

  // Check if it's time to play the melody
  if (currentMillis - previousMelodyTime >= melodyInterval && isBaking) {
    previousMelodyTime = currentMillis;
    soundMarioMelody();
  }

  // Blink LEDs independently
  if (isBaking) {
    blinkLEDs(led2Pin, led3Pin, 250); 
  }


  if (digitalRead(startButtonPin) == LOW && !isBaking) {
    isBaking = true;
    startTime = millis();
    digitalWrite(led1Pin, HIGH);
    soundOrderTaken();
    delay(2000);
    digitalWrite(led1Pin, LOW);
  }

  if (isBaking) {
    unsigned long elapsedTime = millis() - startTime;
    if (elapsedTime >= bakingTime) {
      digitalWrite(led4Pin, HIGH);
      digitalWrite(led3Pin, LOW);
      soundBuzzer();
      delay(5000);
      turnOffLEDs();
      turnOffBuzzer();
      isBaking = false;
    }
  }
}

void blinkLEDs(int pin1, int pin2, int interval) {
  static bool ledState = false;
  static unsigned long previousMillis = 0;
  unsigned long currentMillis = millis();

  if (currentMillis - previousMillis >= interval) {
    previousMillis = currentMillis;
    ledState = !ledState;
    digitalWrite(pin1, ledState);
    digitalWrite(pin2, !ledState);
  }
}

void turnOffLEDs() {
  digitalWrite(led1Pin, LOW);
  digitalWrite(led2Pin, LOW);
  digitalWrite(led3Pin, LOW);
  digitalWrite(led4Pin, LOW);
}

void soundBuzzer() {
  tone(buzzerPin, 1200);
  delay(50);
  noTone(buzzerPin);
  delay(50);
  tone(buzzerPin, 1000);
  delay(100);
  noTone(buzzerPin);
}

void turnOffBuzzer() {
  noTone(buzzerPin);
}

void soundOrderTaken() {
  tone(buzzerPin, 1000);
  delay(100);
  noTone(buzzerPin);
}

void soundMarioMelody() {
  static int noteIndex = 0;
  
  int note = marioMelody[noteIndex];
  if (note != NOTE_REST) {
    tone(buzzerPin, note, noteDuration);
    delay(noteDuration); 
  } else {
    delay(noteDuration); 
  }
  
  noteIndex++;
  if (noteIndex >= sizeof(marioMelody) / sizeof(marioMelody[0])) {
    noteIndex = 0; // Reset the index to loop the melody
  }
}

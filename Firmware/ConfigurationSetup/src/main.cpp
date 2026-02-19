#include <Arduino.h>
#include <Preferences.h>

Preferences preferences;

static const uint32_t SERIAL_BAUD = 115200;
static const char *NVS_NAMESPACE = "lumenlab";

String inputBuffer;

void processCommand(const String &cmd);
void writeKeyValue(const String &key, const String &value);
void sendOK();
void sendError(const String &msg);

void setup()
{
  Serial.begin(SERIAL_BAUD);
  while (!Serial)
  {
    delay(10);
  }

  Serial.println("LUMENLAB_PROVISIONING_READY");
}

void loop()
{
  while (Serial.available())
  {
    char c = Serial.read();

    if (c == '\n')
    {
      inputBuffer.trim();
      if (inputBuffer.length() > 0)
      {
        processCommand(inputBuffer);
      }
      inputBuffer = "";
    }
    else
    {
      inputBuffer += c;
    }
  }
}

void processCommand(const String &cmd)
{
  // This follows a custom, strict format which gets parsed.
  // SET key=value
  // SAVE
  // REBOOT

  if (cmd.startsWith("SET "))
  {
    int equalsIndex = cmd.indexOf('=');
    if (equalsIndex < 0)
    {
      sendError("INVALID_FORMAT");
      return;
    }

    String key = cmd.substring(4, equalsIndex);
    String value = cmd.substring(equalsIndex + 1);

    key.trim();
    value.trim();

    if (key.length() == 0)
    {
      sendError("EMPTY_KEY");
      return;
    }

    writeKeyValue(key, value);
  }
  else if (cmd == "SAVE")
  {
    preferences.end();
    sendOK();
  }
  else if (cmd == "REBOOT")
  {
    sendOK();
    delay(100);
    ESP.restart();
  }
  else
  {
    sendError("UNKNOWN_COMMAND");
  }
}

void writeKeyValue(const String &key, const String &value)
{
  if (!preferences.isKey(key.c_str()))
  {
    preferences.begin(NVS_NAMESPACE, false);
  }

  bool result = preferences.putString(key.c_str(), value);

  if (result)
    sendOK();
  else
    sendError("WRITE_FAILED");
}

void sendOK()
{
  Serial.println("OK");
}

void sendError(const String &msg)
{
  Serial.print("ERROR:");
  Serial.println(msg);
}

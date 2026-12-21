# tiva-serial-port-gui – Serial Port GUI for the Tiva C LaunchPad

A PC application (SharpDevelop / C# WinForms) that talks to a Tiva C LaunchPad (TM4C123GH6PM) over the serial port. It is used together with these embedded projects:

- [tiva-uart-clock](https://github.com/kadir-y/tiva-uart-clock) – digital clock set over UART
- [lm35-tiva-temperature](https://github.com/kadir-y/lm35-tiva-temperature) – UART clock + LM35 temperature measurement

## Screenshots

**Application window**

![Serial Port GUI main window](docs/01-main-window.png)

**Hardware:** Tiva C LaunchPad running [lm35-tiva-temperature](https://github.com/kadir-y/lm35-tiva-temperature). Line 1 of the LCD shows the text sent from the GUI (`Hello World`), line 2 shows the clock and the raw LM35 ADC value.

![Tiva C LaunchPad with 16x2 LCD and LM35 on a breadboard](docs/02-hardware.jpg)

## Features

| Section | Description |
|---------|-------------|
| **COM No / Baudrate** | Opens and closes the port (default `COM10`, `9600`) |
| **Outgoing → Send** | Sends the text as `*text=`; the board writes it to line 1 of the LCD |
| **Time → Update** | Validates the entered time (`HH:MM:SS`) and sends it as `!HH:MM:SS=` |
| **PC Time → Update** | Sends the PC's current time to the board (refreshed every second by a timer) |
| **Temperature → Get** | Sends `?` to the board, parses the `T:<°C>,<raw ADC>` reply and shows it |
| **Incoming** | Shows everything received from the board |

Incoming data is read in the `DataReceived` event, passed to the UI thread with `BeginInvoke` and processed line by line (`\n`).

## Serial protocol

| Command | Direction | Meaning |
|---------|-----------|---------|
| `*text=` | PC → Board | Write to LCD line 1 |
| `!HH:MM:SS=` | PC → Board | Set the time |
| `?` | PC → Board | Request the temperature |
| `T:25,310\n` | Board → PC | Temperature (°C) and raw ADC value |

Port settings: **9600 baud, 8 data bits, no parity, 1 stop bit (8N1)**.

## Requirements and running

- Windows, .NET Framework 4.0 (Client Profile)
- SharpDevelop 4.4+ (or Visual Studio)

1. Open `SerialPortGui.sln` in SharpDevelop / Visual Studio.
2. Build and run (F5).
3. Enter the LaunchPad's COM port number from Device Manager and click **OPEN PORT**.

## Files

| File | Description |
|------|-------------|
| `SerialPortGui/MainForm.cs` | UI logic, serial send/receive |
| `SerialPortGui/MainForm.Designer.cs` | Form layout |
| `SerialPortGui/Program.cs` | Entry point |
| `SerialPortGui/SerialPortGui.csproj` | Project file |
| `SerialPortGui.sln` | Solution file |

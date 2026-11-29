# Tabletop Turn Order Rotation

Build balanced starting-player rotations with byes for different table sizes and audit first-seat counts.

![Sample run from Tabletop Turn Order Rotation](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Enter the player order, the number of seats at one table, and the desired round count. Each round starts one position farther around the player list and fills contiguous seats in that order. The remaining players receive byes. Over a full cycle, every player starts once, uses each seat once, and receives the same number of byes. Short runs keep starting counts within one, but can have unequal participation counts.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.

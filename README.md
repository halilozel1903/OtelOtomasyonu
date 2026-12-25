# Hotel Manager

[![CI](https://github.com/halilozel1903/OtelOtomasyonu/actions/workflows/ci.yml/badge.svg)](https://github.com/halilozel1903/OtelOtomasyonu/actions/workflows/ci.yml)

A Windows desktop app for a small hotel, written in C# with Windows Forms and SQLite. The project started in 2017 as a first step into C# and databases (*Otel Otomasyonu*), and was rewritten for .NET 10 in 2026.

| Booking | Guests |
| :---: | :---: |
| <img src="docs/screenshots/booking.png" width="420" alt="Booking"> | <img src="docs/screenshots/guests.png" width="420" alt="Guests"> |
| **Menu** | **Sign in** |
| <img src="docs/screenshots/menu.png" width="420" alt="Menu"> | <img src="docs/screenshots/sign-in.png" width="320" alt="Sign in"> |

The guests in the pictures are examples from the tests.

## Features

- **Sign in**: the first start asks for a user name and password. Only a salted hash of the password is stored.
- **Booking**: pick the days, and the twelve rooms show which ones are free. One booking can take several rooms.
- **Guests**: search by name, change a stay, move it to another room or delete it.
- **News and music**: links to the pages of Beşiktaş JK, and a player for your own audio files.

The database is a single file, `%LOCALAPPDATA%\HotelManager\hotel.db`. The app creates it, so there is no server to install.

## Run it

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet run --project src/HotelManager
```

## Tests

```
dotnet test --solution HotelManager.slnx
```

`HotelManager.Data.Tests` also runs on Linux and macOS. `HotelManager.Tests` opens the real windows, so it needs Windows.

## Project structure

```
src/
├── HotelManager.Data/     Accounts, rooms and stays in SQLite
└── HotelManager/          The windows
tests/
├── HotelManager.Data.Tests/
└── HotelManager.Tests/
```

## License

[MIT](LICENSE)

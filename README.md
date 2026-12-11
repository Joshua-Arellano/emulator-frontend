# Emulator Frontend

A Windows desktop frontend for an NES game collection. It stores games and
accounts in SQL Server LocalDB through Entity Framework, shows box art and
manuals, and launches ROMs in Mesen.

![Emulator frontend showing a game library, game details and an NES game running](demo.webp)

> Screenshot from [josh-a.dev/#projects](https://josh-a.dev/#projects). Walkthrough:
> [youtube.com/watch?v=xxcRvYgpA0Q](https://www.youtube.com/watch?v=xxcRvYgpA0Q).

## Features

- Login and registration with BCrypt password hashing
- Home library grid of seeded NES titles with box art
- Search by title; admins get full create, read, update and delete
- Game details with description and a manual viewer
- Launch a ROM through the configured emulator (`mesen.exe`)
- Per-account paths for emulator, ROM and manual folders
- Link out to a ROM store

## Stack

C# · .NET Framework 4.8.1 · WinForms · Entity Framework 6 (SQL Server LocalDB) ·
BCrypt.Net · Visual Studio

## Running it

Windows only, because of WinForms and LocalDB.

1. Open `FinalProject.slnx` in Visual Studio 2022 and restore NuGet packages.
2. Build, which applies `Migrations/` to `(localdb)\MSSQLLocalDB` on first run.
3. Start the app and log in with a seeded account.

Seeded accounts:

| User  | Password  | Admin |
| ----- | --------- | ----- |
| admin | root      | yes   |
| user  | password2 | no    |

The seed rows point at `C:\Apps\Mesen_2.1.1_Windows` and `E:\Roms\Nintendo\nes`.
Change them under Settings, or edit `AccountContext.OnModelCreating` before the
first migration.

ROMs and manuals are not included; only the box art used by the seed data ships
in `Resources/`.

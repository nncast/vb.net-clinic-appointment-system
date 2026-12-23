<p align="center">
  <img src="ClinicSystem/ClinicSystem/Resources/logo%20green%20trim.png" alt="EverGreen Medical Clinic" width="250"/>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/version-0.6.0-2BB98A?style=flat-square" alt="version">
  <img src="https://img.shields.io/badge/status-complete-1A7F37?style=flat-square" alt="status">
  <img src="https://img.shields.io/badge/VB.NET-Windows_Forms-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="VB.NET">
  <img src="https://img.shields.io/badge/.NET_Framework-4.8.1-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET Framework">
  <img src="https://img.shields.io/badge/MySQL-XAMPP-4479A1?style=flat-square&logo=mysql&logoColor=white" alt="MySQL">
</p>

<p align="center">
  <b>Download v0.6.0:</b>
  <a href="https://github.com/nncast/vb.net-clinic-appointment-system/releases/download/v0.6.0/ClinicSystem-v0.6.0-Windows.zip">Windows (.zip)</a> ·
  <a href="https://github.com/nncast/vb.net-clinic-appointment-system/archive/refs/tags/v0.6.0.zip">Source (.zip)</a> ·
  <a href="https://www.youtube.com/watch?v=6MIb-sQymHw">Preview Video</a> |
  <a href="https://github.com/nncast/vb.net-clinic-appointment-system/releases">All releases</a>
</p>

# EverGreen Medical Clinic

**EverGreen Medical Clinic** is a desktop-based appointment and records management application developed in VB.NET.
It features user authentication for both admin and patient roles, and supports standard Create, Read, Update, and Delete (CRUD) operations with a MySQL backend.

> **Current version: v0.6.0**. New fields and buttons that explain missing and wrong values right under the field. See [Releases](https://github.com/nncast/vb.net-clinic-appointment-system/releases) for what changed in each version.

<p align="center">
  <img src="assets/screenshots/login.png" width="400" alt="The login window"/>
  <img src="assets/screenshots/signup.png" width="400" alt="Sign up form for patients"/>
  <img src="assets/screenshots/patients.png" width="400" alt="Patient records, seen by the admin"/>
  <img src="assets/screenshots/appointments.png" width="400" alt="Appointments of a patient"/>
  <img src="assets/screenshots/dialog-appointment.png" width="400" alt="The new appointment dialog"/>
</p>

## Features

- Login and registration for admin and patient roles
- Role-based access with separate views
- CRUD functionality for managing appointments and records
- Adding and editing happen in a dialog, so the list has the whole window and a cancelled edit writes nothing
- Missing and wrong values are explained right under their field, and what you typed stays
- Windows Forms interface that can be resized and maximised: the record list takes the extra room
- Activity log of every save, edit and delete, naming the admin or patient who did it

## Development environment

| Category | Details |
| --- | --- |
| Language | Visual Basic .NET |
| UI | Windows Forms, with [Sash.UI](https://github.com/nncast/sash/tree/main/ui) fields and buttons |
| Framework | .NET Framework 4.8.1 |
| Database | MySQL / MariaDB (XAMPP or WAMP) — database `clinic` |
| Driver | MySql.Data (MySQL Connector/NET) |
| IDE | Visual Studio 2012 or later |

## Requirements

| Tool | Download |
| --- | --- |
| Visual Studio 2012 or later | [visualstudio.microsoft.com](https://visualstudio.microsoft.com/downloads/) |
| .NET Framework 4.8.1 or later | [dotnet.microsoft.com](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481) |
| XAMPP or WAMP (for MySQL) | [XAMPP](https://www.apachefriends.org/index.html) · [WAMP](https://www.wampserver.com/en/) |
| SQLYog or any MySQL client | [SQLYog](https://github.com/webyog/sqlyog-community/wiki/Downloads) |
| MySQL .NET Connector (`MySql.Data.dll`) | Included in `lib/` (from [Connector/NET](https://dev.mysql.com/downloads/connector/net/)) |
| Sash.UI (`Sash.UI.dll`) | Included in `lib/` (from [Sash](https://github.com/nncast/sash/releases)) |

## Setup and run instructions

**Windows build (no Visual Studio needed)**

1. Download [`ClinicSystem-v0.6.0-Windows.zip`](https://github.com/nncast/vb.net-clinic-appointment-system/releases/download/v0.6.0/ClinicSystem-v0.6.0-Windows.zip) from the [v0.6.0 release](https://github.com/nncast/vb.net-clinic-appointment-system/releases/tag/v0.6.0) and extract it.
2. Start MySQL (XAMPP, WAMP, or another server) and import `database/clinic.sql` from the extracted folder.
3. If your MySQL server, port, user or password differ from `localhost:3306` / `root` / no password, open `ClinicSystem.exe.config` in Notepad and edit the `ClinicDb` connection string.
4. Run `ClinicSystem.exe`.

**From source**

1. Clone the repository, or download the [source .zip](https://github.com/nncast/vb.net-clinic-appointment-system/archive/refs/tags/v0.6.0.zip).
   ```bash
   git clone https://github.com/nncast/vb.net-clinic-appointment-system.git
   ```
2. Start MySQL using XAMPP, WAMP, or another server stack.
3. Import `database/clinic.sql` with SQLYog or another MySQL client.
4. Open `ClinicSystem/ClinicSystem.sln` in Visual Studio.
5. If your MySQL settings differ from the defaults, edit the `ClinicDb` connection string in `ClinicSystem/ClinicSystem/App.config`. `MySql.Data.dll` ships in the repository's `lib` folder, so nothing else needs to be installed for the reference.
6. Build and run the project.

Sign in as admin with `admin` / `admin` (the account lives in the `tbladmin` table), or as one of the sample patients with `test` / `test`. Passwords are stored as salted hashes, and new ones need at least 8 characters.

**Upgrading from v0.1.0?** Keep your data: run `database/upgrade-v0.1.1.sql` on your existing `clinic` database instead of importing `clinic.sql`. It adds the admin table and widens the password column; old plain-text passwords keep working and are replaced by a hash at the next sign-in.

---

*EverGreen Medical Clinic · Clinic Appointment System · 2024 · VB.NET · Windows Forms · .NET Framework 4.8.1 · MySQL*

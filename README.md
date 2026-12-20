# Proton Drive app for Windows

> This is a fork of [ProtonDriveApps/windows-drive](https://github.com/ProtonDriveApps/windows-drive).
> It adds user defined ignore rules to the sync engine, plus the tooling needed to build the
> published sources. Proton's original README starts at [License](#license) below.

**Supported Version:** v3.2.0

## What this fork adds

### Ignore rules

Files and folders inside a sync root can be kept out of synchronization, the same way `.gitignore`
keeps files out of a Git repository.

* `.protonignore` in any directory applies to that directory and everything below it, so a sync
  root full of repositories can give each one its own rules.
* `.gitignore` in any directory applies to that directory and everything below it, exactly where
  Git would apply it. On by default, can be turned off.
* Every `.protonignore` outranks every `.gitignore`, and a deeper file outranks a shallower one.
* Full gitignore pattern syntax: anchors, directory only patterns, negation, `*`, `?`, `**` and
  character classes.

Rules only take effect for items that are not yet indexed. Adding a rule never removes something
that is already in sync, it only stops new items from being picked up. See
[PROTONIGNORE.md](PROTONIGNORE.md) for the syntax, the precedence order and what happens when rules
change.

Proposed upstream in [PR #2](https://github.com/ProtonDriveApps/windows-drive/pull/2).

### A label on the About page

Next to the version number, the About page says that this is an unofficial fork.

### No automatic updates

The app checks the release feed of the official client, and installing from there would replace the
fork. It only tells you on the About page that Proton has released a new version, without
downloading or installing it.

### A source drop that builds

The published sources do not restore as they stand. `Proton.Cryptography` and `Proton.Drive.Sdk`
are referenced but exist on no public feed, so restore fails with `NU1101`. Both assemblies ship
inside the official client, which is a .NET single file bundle: `tools/bundlex` reads that bundle
format and `tools/localfeed/build-localfeed.ps1` repackages the missing assemblies into a local
NuGet feed. With that in place the whole solution compiles.

See [BUILDING.md](BUILDING.md) for the exact steps and the versions involved.

### Building it yourself

```powershell
.\build.ps1
```

That is the whole procedure. The script finds the .NET 10 SDK, including a user scoped one under
`%USERPROFILE%\.dotnet`, builds the local NuGet feed if it is missing, and publishes a self
contained `artifacts\ProtonDrive.exe`. Prerequisites are the .NET 10 SDK and an installed official
client of the same version, the script says so if either is missing.

### Why there is no download

The code in this repository is licensed under the GPL, so you may read, change, build and share it.
A finished build is a different matter:

* It contains `Proton.Cryptography`, `Proton.Sdk` and `Proton.Drive.Sdk` from the official client.
  Proton now publishes the source of these libraries under the MIT licence, in
  [sdk](https://github.com/ProtonDriveApps/sdk) and
  [dotnet-crypto](https://github.com/ProtonDriveApps/dotnet-crypto). The commits the client's copies
  were built from are not public, though, so a download could not come with the matching source
  that the GPL asks for. Building the libraries from those repositories may solve this, but nobody
  has tried it here yet.
* It carries Proton's name and logo. The GPL does not cover trademarks, and
  [Proton's terms](https://proton.me/legal/terms) require written permission to use them.
* It asks for your Proton credentials and is not signed, so you could not tell it apart from a
  manipulated copy.

Releases of this fork therefore contain source code only. This is how I read the licences, not legal
advice.

### Contributions to this fork

The "Contributions are not accepted at the moment" note further down is Proton's and refers to
their repository. For this fork, issues and pull requests are welcome. The ignore rules are
proposed upstream in [PR #2](https://github.com/ProtonDriveApps/windows-drive/pull/2), so anything
that improves them may end up there.

---

Copyright (c) 2026 Proton AG

## License

The code and data files in this repository are licensed under the terms of the GNU General Public License as published by the Free Software Foundation, either version 3 of the License, or (at your option) any later version. See [LICENSE](LICENSE.md) or https://www.gnu.org/licenses/ for a copy of the license.

However, some portion of code is licensed under the MIT License. See [LICENSE-MIT](LICENSE-MIT.md) for a copy of the license.

## Distribution

You can download the latest stable release from the [Proton Drive official website](https://proton.me/drive/download).

## Contributions

Contributions are not accepted at the moment.

# SabakaMetal

A hobby OS written in C# with no standard library and no .NET runtime. Boots via UEFI.

## Requirements

- Windows x64
- .NET 11 SDK
- Visual Studio Build Tools with the "Desktop development with C++" workload
- QEMU
- NASM assembler

## Running

```powershell
.\run.ps1
```

Paths to `link.exe` and QEMU are hardcoded in `run.ps1`, adjust them for your machine.

## License

MIT, see [LICENSE](LICENSE).

---

<p align="center">
  Part of <a href="https://github.com/sabaka-chabaka"><b>sabaka-chabaka's community</b></a> 🐾
</p>
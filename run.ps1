$obj = "src\obj\Release\net11.0\win-x64\native\SabakaMetal.obj"

dotnet msbuild src\SabakaMetal.csproj -restore -t:IlcCompile `
    -p:Configuration=Release -p:RuntimeIdentifier=win-x64 `
    -p:SelfContained=true -p:_IsPublishing=true
if ($LASTEXITCODE -ne 0) { return }

$nasm = "$env:LOCALAPPDATA\bin\NASM\nasm.exe"
& $nasm -f win64 src\Asm\Ports.asm -o src\obj\Ports.obj
if ($LASTEXITCODE -ne 0) { return }

mkdir -Force esp\EFI\BOOT | Out-Null
$link = "D:\VS2026Preview\VC\Tools\MSVC\14.52.37025\bin\Hostx64\x64\link.exe"
& $link /NOLOGO /SUBSYSTEM:EFI_APPLICATION /ENTRY:EfiMain /NODEFAULTLIB /OUT:esp\EFI\BOOT\BOOTX64.EFI $obj src\obj\Ports.obj
if ($LASTEXITCODE -ne 0) { return }

& "C:\Program Files\qemu\qemu-system-x86_64.exe" `
    -drive "if=pflash,format=raw,readonly=on,file=C:\Program Files\qemu\share\edk2-x86_64-code.fd" `
    -drive "format=raw,file=fat:rw:esp" `
    -serial file:serial.log
namespace SabakaMetal.Uefi;

public unsafe struct SystemTable
{
    public TableHeader Header;
    public char* FirmwareVendor;
    public uint FirmwareRevision;
    public void* ConsoleInHandle;
    public SimpleTextInput* ConIn;
    public void* ConsoleOutHandle;
    public SimpleTextOutput* ConOut;
    public void* StandardErrorHandle;
    public void* StdErr;
    public void* RuntimeServices;
    public BootServices* BootServices;
}
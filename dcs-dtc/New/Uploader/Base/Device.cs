namespace DTC.New.Uploader.Base;

public abstract class Device
{
    public abstract int Id { get; }
    public abstract string Name { get; }

    public Device() { }
}

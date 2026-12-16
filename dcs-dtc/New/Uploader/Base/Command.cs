namespace DTC.New.Uploader.Base;

/// <summary>
/// A cockpit control of a device, such as a button on an MFD. The code generator creates a
/// subclass for each command in an aircraft's <c>*Uploader.json</c>. An uploader passes a command
/// to <c>Cmd</c>, which adds a <see cref="Statement.Press"/> to the upload script.
/// </summary>
public abstract class Command
{
    public abstract int Id { get; }

    /// <summary>
    /// The press duration as a multiple of the aircraft's command delay, or -1 for a control
    /// that <c>DTC_ExecCommand</c> sets and does not release, such as a switch.
    /// </summary>
    public abstract decimal DelayFactor { get; }

    /// <summary>
    /// The value that the press sets, such as 1 for a button or -1 for a knob turned left.
    /// </summary>
    public abstract decimal Activation { get; }

    /// <summary>
    /// The wait after the press as a multiple of the aircraft's command delay.
    /// </summary>
    public abstract decimal PostDelayFactor { get; }

    public Device Device { get; }

    public Command(Device device)
    {
        this.Device = device;
    }
}

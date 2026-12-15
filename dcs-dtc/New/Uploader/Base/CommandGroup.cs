using System.Globalization;

namespace DTC.New.Uploader.Base;

/// <summary>
/// The commands of a device whose names start with the same prefix and end with a number or a
/// letter, such as <c>LSK_L1</c> to <c>LSK_L6</c>, or <c>Btn0</c> to <c>Btn9</c> and
/// <c>BtnA</c> to <c>BtnZ</c>. The code generator creates a group for each prefix, so an
/// uploader can select a key at upload time, as in <c>CDU.LSK_L[slot]</c>.
/// </summary>
public sealed class CommandGroup
{
    private readonly string deviceName;
    private readonly string name;
    private readonly IReadOnlyDictionary<string, Command> commands;

    /// <param name="deviceName">The device name, for error messages.</param>
    /// <param name="name">The group name, for error messages.</param>
    /// <param name="commands">
    /// The commands by key. A number key has no leading zeros, so <c>OSB01</c> has the key
    /// <c>"1"</c>. A letter key is an uppercase letter.
    /// </param>
    public CommandGroup(
        string deviceName,
        string name,
        IReadOnlyDictionary<string, Command> commands
    )
    {
        this.deviceName = deviceName;
        this.name = name;
        this.commands = commands;
    }

    /// <summary>
    /// Returns the command for a number, such as 3 for <c>LSK_L3</c>.
    /// </summary>
    public Command this[int number] => Get(number.ToString(CultureInfo.InvariantCulture));

    /// <summary>
    /// Returns the command for a digit or a letter, such as '3' for <c>Btn3</c> or 'A' for
    /// <c>BtnA</c>.
    /// </summary>
    public Command this[char key] => Get(key.ToString());

    /// <summary>
    /// Returns the command for a digit or a letter, or null if the group has no such key.
    /// </summary>
    public Command? Find(char key)
    {
        return commands.GetValueOrDefault(key.ToString());
    }

    private Command Get(string key)
    {
        if (commands.TryGetValue(key, out var command))
        {
            return command;
        }
        throw new ArgumentOutOfRangeException(
            nameof(key),
            key,
            $"Device {deviceName} has no {name} key {key}."
        );
    }
}

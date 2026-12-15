using System.Reflection;
using DTC.New.Uploader.Base;

namespace DTC.Tests.Uploaders;

public class DeviceTests
{
    public static TheoryData<Type> Devices()
    {
        Type[] types;
        try
        {
            types = typeof(Device).Assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            // Outside Windows, the types that use Windows Forms fail to load. The devices don't
            // use Windows Forms, so they are in the loaded types.
            // https://learn.microsoft.com/dotnet/api/system.reflection.reflectiontypeloadexception.types
            types = e.Types.OfType<Type>().ToArray();
        }

        var devices = types.Where(type => type.IsSubclassOf(typeof(Device)) && !type.IsAbstract);
        return new TheoryData<Type>(devices);
    }

    /// <summary>
    /// Some uploaders find commands by name, such as the keys that type a coordinate. Each
    /// command property of a generated device must be found by its name, including the commands
    /// of a device with a shared type.
    /// </summary>
    [Theory]
    [MemberData(nameof(Devices))]
    public void GetCommandFindsEachCommandByName(Type deviceType)
    {
        var device = (Device)Activator.CreateInstance(deviceType)!;
        var commands = deviceType
            .GetProperties()
            .Where(property => typeof(Command).IsAssignableFrom(property.PropertyType));

        foreach (var command in commands)
        {
            Assert.Same(command.GetValue(device), device.GetCommand(command.Name));
        }
    }
}

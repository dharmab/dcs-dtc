using System.Collections.Immutable;

namespace DTC.New.Uploader.Base;

/// <summary>
/// An upload script: the statements that an uploader built, and the aircraft values that
/// <see cref="Lua.Render"/> needs to write them as Lua.
/// </summary>
/// <param name="AircraftModel">
/// The model name in the aircraft's Lua function names, such as <c>F16C</c> in
/// <c>DTC_F16C_ExecCmd_SelectHARM</c>.
/// </param>
/// <param name="BaseDelay">
/// The command delay in milliseconds from the aircraft's settings. A
/// <see cref="Statement.Press"/> multiplies it by the command's delay factors.
/// </param>
public sealed record Script(
    string AircraftModel,
    decimal BaseDelay,
    ImmutableArray<Statement> Statements
);

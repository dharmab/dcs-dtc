namespace DTC.New.Presets.V2.Aircrafts.A10.Systems;

/// <summary>
/// The speeds that the CDU's POSINFO page can show, in the order that LSK R3 cycles through them.
/// </summary>
public enum CDUSpeed
{
    IAS = 0,
    TAS = 1,
    GS = 2,
}

/// <summary>
/// The display settings of the CDU.
/// </summary>
public class CDUSystem
{
    /// <summary>
    /// The current speed on the POSINFO page. The STRINFO page shows the same speed.
    /// </summary>
    public CDUSpeed Speed { get; set; } = CDUSpeed.IAS;
}

namespace DTC.New.Presets.V1.Aircrafts.F16;

public class CMSystem
{
    private Program[] programs;

    public Program[] Programs
    {
        get => programs;
        set => programs = value;
    }
    public int ChaffBingo { get; set; }
    public int FlareBingo { get; set; }
    public bool EnableUpload { get; set; }

    public CMSystem()
    {
        programs = new Program[6];
        Programs[0] = new Program(1, 1, 0.02M, 10, 1M, 1, 0.02M, 10, 1M, false);
        Programs[1] = new Program(2, 1, 0.02M, 10, 0.5M, 1, 0.02M, 10, 0.5M, false);
        Programs[2] = new Program(3, 2, 0.1M, 5, 1M, 2, 0.1M, 5, 1M, false);
        Programs[3] = new Program(4, 2, 0.1M, 5, 0.5M, 2, 0.1M, 5, 0.5M, false);
        Programs[4] = new Program(5, 2, 0.05M, 20, 0.75M, 2, 0.05M, 20, 0.75M, false);
        Programs[5] = new Program(6, 1, 0.02M, 1, 0.5M, 1, 0.02M, 1, 0.5M, false);

        ChaffBingo = 10;
        FlareBingo = 10;
    }

    public void AfterLoadFromJson()
    {
        if (Programs.Length == 5)
        {
            Array.Resize(ref programs, 6);
            programs[5] = new Program(6, 1, 0.02M, 1, 0.5M, 1, 0.02M, 1, 0.5M, false);
        }
    }
}

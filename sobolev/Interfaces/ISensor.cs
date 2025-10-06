namespace sobolev.Interfaces
{
    public interface ISensor
    {
        double GetReading();
        string SensorType { get; }
    }
}
namespace Matchmaker.Helpers.Interfaces;

public interface ITimeHelper
{
    double TimeMilliseconds { get; }

    void StartSw();
    void StopSw();
    void ResetSw();
}
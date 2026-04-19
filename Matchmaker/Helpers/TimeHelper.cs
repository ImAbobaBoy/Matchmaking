using System.Diagnostics;
using Matchmaker.Helpers.Interfaces;

namespace Matchmaker.Helpers;

public class TimeHelper : ITimeHelper
{
    private Stopwatch _stopwatch = new  Stopwatch();

    public double TimeMilliseconds
    {
        get
        {
            return _stopwatch.Elapsed.TotalMilliseconds;
        }
    }
    
    public void StartSw()
    {
        _stopwatch.Start();
    }

    public void StopSw()
    {
        _stopwatch.Stop();
    }

    public void ResetSw()
    {
        _stopwatch.Reset();
    }
}
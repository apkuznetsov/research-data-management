using System;
using System.Collections.Generic;

namespace Webapp.Helpers
{
    /// <summary>
    /// Argument builders for the external SensorListener/SensorOutputParser tools.
    /// Arguments are returned as a list so ProcessStartInfo.ArgumentList can pass them
    /// without shell-style string concatenation.
    /// </summary>
    public static class CommandBuilder
    {
        public static IReadOnlyList<string> BuildSensorListenerStartCommand(
            int testId,
            string sensorIpAddress, int sensorPort,
            int durationSeconds)
        {
            return new[]
            {
                "-testId", testId.ToString(),
                "-executionTime", durationSeconds.ToString(),
                "-sensors", $"{sensorIpAddress}:{sensorPort}"
            };
        }

        public static IReadOnlyList<string> BuildSensorOutputParserStartCommand(
            int testId,
            DateTime leftTimeBorder, DateTime rightTimeBorder,
            string sensorIpAddress, int sensorPort,
            string dirPath)
        {
            const string dateTimePattern = "yyyy-MM-ddTHH:mm:ssZ";

            return new[]
            {
                "-directoryPath", dirPath,
                "-leftTimeBorder", leftTimeBorder.ToString(dateTimePattern),
                "-rightTimeBorder", rightTimeBorder.ToString(dateTimePattern),
                "-testId", testId.ToString(),
                "-sensors", $"{sensorIpAddress}:{sensorPort}"
            };
        }
    }
}

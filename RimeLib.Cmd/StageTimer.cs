using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace RimeLib.Cmd
{
    /// <summary>Logs what a long command spends its time on, a "[t]" line for each stage.</summary>
    internal sealed class StageTimer
    {
        private readonly TextWriter m_Log;
        private readonly Stopwatch m_Watch = Stopwatch.StartNew();
        private readonly Dictionary<string, (TimeSpan Time, int Count)> m_Parts = new();

        public StageTimer(TextWriter p_Log)
        {
            m_Log = p_Log;
        }

        /// <summary>Ends a stage: everything since the last one, or since the timer was made.</summary>
        public void Stage(string p_Name)
        {
            m_Log.WriteLine($"[t] {p_Name} {m_Watch.Elapsed.TotalSeconds:0.0} s");
            m_Watch.Restart();
        }

        /// <summary>Adds the time since the last part or stage to a kind of part, which <see cref="Parts"/> logs together.</summary>
        public void Part(string p_Kind)
        {
            var (s_Time, s_Count) = m_Parts.GetValueOrDefault(p_Kind);
            m_Parts[p_Kind] = (s_Time + m_Watch.Elapsed, s_Count + 1);
            m_Watch.Restart();
        }

        public void Parts(string p_Name)
        {
            foreach (var (s_Kind, (s_Time, s_Count)) in m_Parts.OrderByDescending(p_P => p_P.Value.Time))
                m_Log.WriteLine($"[t] {p_Name} {s_Kind} x{s_Count} {s_Time.TotalSeconds:0.0} s");
            m_Parts.Clear();
            m_Watch.Restart();
        }
    }
}

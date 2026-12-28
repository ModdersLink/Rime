using System;
using System.Threading;

namespace Rime.Utils.RimeREPL
{
    /// <summary>
    /// The server garbage collector is made for speed: left alone it lets the garbage of a mount or a level build grow to
    /// gigabytes, and keeps it when the work is done. This collects the young objects, which most garbage is, after each
    /// half gigabyte. A full collection takes longer the more is alive, so it waits until what is left has grown by a quarter.
    /// When nothing runs any more, the memory is given back.
    /// </summary>
    internal static class GarbageLimit
    {
        private const long c_LeastGarbage = 512L << 20;
        private const long c_WorthReturning = 64L << 20;

        /// <summary>Less than this in one interval is no work.</summary>
        private const long c_Quiet = 1L << 20;
        private const int c_QuietIntervals = 10;
        private const int c_IntervalMs = 100;

        public static void Start() => new Thread(Run) { IsBackground = true, Priority = ThreadPriority.AboveNormal, Name = "Garbage limit" }.Start();

        private static void Run()
        {
            long s_AtCollection = 0, s_Before = 0, s_Alive = 0;
            var s_Quiet = 0;
            var s_Returned = true;
            while (true)
            {
                Thread.Sleep(c_IntervalMs);
                var s_Allocated = GC.GetTotalAllocatedBytes();
                s_Quiet = s_Allocated - s_Before < c_Quiet ? s_Quiet + 1 : 0;
                s_Before = s_Allocated;

                var s_Since = s_Allocated - s_AtCollection;
                var s_Return = s_Quiet >= c_QuietIntervals && (!s_Returned || s_Since > c_WorthReturning);
                if (!s_Return)
                {
                    if (s_Since < c_LeastGarbage)
                        continue;

                    GC.Collect(1, GCCollectionMode.Forced, true);
                    s_Returned = false;
                    s_AtCollection = GC.GetTotalAllocatedBytes();
                    if (GC.GetTotalMemory(false) - s_Alive < Math.Max(c_LeastGarbage, s_Alive / 4))
                        continue;
                }

                GC.Collect(GC.MaxGeneration, s_Return ? GCCollectionMode.Aggressive : GCCollectionMode.Forced, true, true);
                s_Returned = s_Return;
                s_Alive = GC.GetTotalMemory(false);
                s_AtCollection = GC.GetTotalAllocatedBytes();
            }
        }
    }
}

using System.Collections.Generic;

namespace SchedulerSim.Core
{
    // Base class for all scheduling algorithms.
    // To add a new algorithm: create a class that inherits from Scheduler,
    // implement Name, NeedsPriority, NeedsQuantum and Run(), then add it to AlgorithmCatalog.
    public abstract class Scheduler
    {
        public abstract string Name { get; }
        public virtual bool NeedsPriority { get { return false; } }   // does the user need to enter priorities?
        public virtual bool NeedsQuantum { get { return false; } }    // does the user need to enter a time quantum?

        // Runs the algorithm. "input" is not modified: we work on copies.
        public abstract ScheduleResult Run(List<Process> input, int quantum);

        // ---- Helpers shared by the algorithms ----

        // Makes a copy of the input list so the original is never changed.
        protected static List<Process> Copy(List<Process> input)
        {
            List<Process> copy = new List<Process>();
            foreach (Process p in input)
                copy.Add(new Process(p.Pid, p.Arrival, p.Burst, p.Priority));
            return copy;
        }

        // Adds a slice to the Gantt chart. If the previous slice is the same process
        // and touches this one, we just extend it (so P1 0-2 + P1 2-4 becomes P1 0-4).
        protected static void AddSlice(List<GanttSlice> gantt, string pid, int start, int end)
        {
            if (gantt.Count > 0)
            {
                GanttSlice last = gantt[gantt.Count - 1];
                if (last.Pid == pid && last.End == start)
                {
                    last.End = end;
                    return;
                }
            }
            gantt.Add(new GanttSlice(pid, start, end));
        }
    }
}

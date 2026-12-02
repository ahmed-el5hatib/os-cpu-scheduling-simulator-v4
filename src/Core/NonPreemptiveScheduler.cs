using System.Collections.Generic;

namespace SchedulerSim.Core
{
    // FCFS, SJF and Priority (non-preemptive) all work the same way:
    //   1. Look at the processes that have already arrived and are not finished.
    //   2. Pick ONE of them using a rule (the only difference between the algorithms).
    //   3. Run it until it finishes (no interruption).
    //   4. Repeat.
    // So we write the loop once here, and each algorithm only says "which one is better".
    public abstract class NonPreemptiveScheduler : Scheduler
    {
        // Returns true if process a should run BEFORE process b.
        protected abstract bool IsBetter(Process a, Process b);

        public override ScheduleResult Run(List<Process> input, int quantum)
        {
            ScheduleResult result = new ScheduleResult();
            List<Process> processes = Copy(input);
            result.Processes = processes;

            List<Process> notDone = new List<Process>(processes);
            int time = 0;

            while (notDone.Count > 0)
            {
                // Step 1 + 2: find the best process among those that have arrived.
                Process best = null;
                foreach (Process p in notDone)
                {
                    if (p.Arrival > time) continue;            // not arrived yet
                    if (best == null || IsBetter(p, best)) best = p;
                }

                // Nobody has arrived: the CPU is idle until the next arrival.
                if (best == null)
                {
                    int nextArrival = int.MaxValue;
                    foreach (Process p in notDone)
                        if (p.Arrival < nextArrival) nextArrival = p.Arrival;

                    AddSlice(result.Gantt, "Idle", time, nextArrival);
                    time = nextArrival;
                    continue;
                }

                // Step 3: run it to the end.
                AddSlice(result.Gantt, best.Pid, time, time + best.Burst);
                time += best.Burst;
                best.Completion = time;
                notDone.Remove(best);
            }

            result.CalculateTotals();
            return result;
        }
    }
}

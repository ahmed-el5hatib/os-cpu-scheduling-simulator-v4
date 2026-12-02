using System.Collections.Generic;

namespace SchedulerSim.Core
{
    // SRTF and Priority (preemptive) work the same way. We move the clock ONE time unit at a time:
    //   1. Look at the processes that have already arrived and are not finished.
    //   2. Pick the one with the smallest "key" (the only difference between the algorithms).
    //      If a newly arrived process has a smaller key than the running one, it takes the CPU
    //      (this is the "preemption").
    //   3. Run the chosen process for 1 time unit.
    //   4. Repeat. If nobody has arrived yet, the CPU is idle until the next arrival.
    //
    // Tie rules (when two processes have the same key):
    //   a) the process that is already running keeps the CPU (no needless switching),
    //   b) otherwise the one that arrived earlier goes first,
    //   c) otherwise the one listed first in the table.
    public abstract class PreemptiveScheduler : Scheduler
    {
        // The number used to compare processes. SMALLER key = runs first.
        protected abstract int Key(Process p, int remaining);

        public override ScheduleResult Run(List<Process> input, int quantum)
        {
            ScheduleResult result = new ScheduleResult();
            List<Process> processes = Copy(input);
            result.Processes = processes;

            // How much time each process still needs (same order as "processes").
            int[] remaining = new int[processes.Count];
            for (int i = 0; i < processes.Count; i++) remaining[i] = processes[i].Burst;

            int finished = 0;
            int time = 0;
            int running = -1;   // index of the process that ran in the previous time unit (-1 = none)

            while (finished < processes.Count)
            {
                // Step 1 + 2: find the best process among those that have arrived.
                int best = -1;
                for (int i = 0; i < processes.Count; i++)
                {
                    if (remaining[i] == 0 || processes[i].Arrival > time) continue;
                    if (best == -1 || IsBetter(i, best, running, processes, remaining))
                        best = i;
                }

                // Nobody is ready: CPU is idle until the next arrival.
                if (best == -1)
                {
                    int nextArrival = int.MaxValue;
                    for (int i = 0; i < processes.Count; i++)
                        if (remaining[i] > 0 && processes[i].Arrival < nextArrival) nextArrival = processes[i].Arrival;

                    AddSlice(result.Gantt, "Idle", time, nextArrival);
                    time = nextArrival;
                    running = -1;
                    continue;
                }

                // Step 3: run it for one time unit.
                AddSlice(result.Gantt, processes[best].Pid, time, time + 1);
                time++;
                remaining[best]--;
                running = best;

                if (remaining[best] == 0)
                {
                    processes[best].Completion = time;
                    finished++;
                }
            }

            result.CalculateTotals();
            return result;
        }

        // Returns true if candidate "a" should run before the current best "b".
        private bool IsBetter(int a, int b, int running, List<Process> processes, int[] remaining)
        {
            int keyA = Key(processes[a], remaining[a]);
            int keyB = Key(processes[b], remaining[b]);
            if (keyA != keyB) return keyA < keyB;

            // Tie rule a): the running process keeps the CPU.
            if (a == running) return true;
            if (b == running) return false;

            // Tie rule b): earlier arrival. Tie rule c): "a" has a bigger index than "b" (we scan in
            // table order), so on a full tie we keep "b".
            return processes[a].Arrival < processes[b].Arrival;
        }
    }
}

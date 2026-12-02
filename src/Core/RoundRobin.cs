using System.Collections.Generic;

namespace SchedulerSim.Core
{
    // Round Robin: every process gets the CPU for at most "quantum" time units,
    // then goes to the back of the queue if it is not finished.
    public class RoundRobin : Scheduler
    {
        public override string Name { get { return "Round Robin"; } }
        public override bool NeedsQuantum { get { return true; } }

        public override ScheduleResult Run(List<Process> input, int quantum)
        {
            ScheduleResult result = new ScheduleResult();
            List<Process> processes = Copy(input);
            result.Processes = processes;

            // How much time each process still needs (same order as "processes").
            int[] remaining = new int[processes.Count];
            for (int i = 0; i < processes.Count; i++) remaining[i] = processes[i].Burst;

            // The ready queue holds indexes into "processes".
            Queue<int> ready = new Queue<int>();
            bool[] queued = new bool[processes.Count];   // has this process ever entered the queue?
            int finished = 0;
            int time = 0;

            while (finished < processes.Count)
            {
                // Put every process that has arrived by now into the queue.
                EnqueueArrived(processes, ready, queued, time);

                // Nothing ready: CPU is idle until the next arrival.
                if (ready.Count == 0)
                {
                    int nextArrival = int.MaxValue;
                    for (int i = 0; i < processes.Count; i++)
                        if (!queued[i] && processes[i].Arrival < nextArrival) nextArrival = processes[i].Arrival;

                    AddSlice(result.Gantt, "Idle", time, nextArrival);
                    time = nextArrival;
                    continue;
                }

                // Run the first process in the queue for one quantum (or less if it finishes sooner).
                int current = ready.Dequeue();
                int runFor = remaining[current] < quantum ? remaining[current] : quantum;
                AddSlice(result.Gantt, processes[current].Pid, time, time + runFor);
                time += runFor;
                remaining[current] -= runFor;

                // Processes that arrived WHILE it was running go to the queue BEFORE it comes back.
                EnqueueArrived(processes, ready, queued, time);

                if (remaining[current] == 0)
                {
                    processes[current].Completion = time;
                    finished++;
                }
                else
                {
                    ready.Enqueue(current);   // not finished: back of the line
                }
            }

            result.CalculateTotals();
            return result;
        }

        // Adds to the queue every process with Arrival <= time that is not in the queue yet.
        // Processes arriving at the same time enter in the order they were entered by the user.
        private static void EnqueueArrived(List<Process> processes, Queue<int> ready, bool[] queued, int time)
        {
            for (int i = 0; i < processes.Count; i++)
            {
                if (!queued[i] && processes[i].Arrival <= time)
                {
                    ready.Enqueue(i);
                    queued[i] = true;
                }
            }
        }
    }
}

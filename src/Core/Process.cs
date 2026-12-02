namespace SchedulerSim.Core
{
    // One process in the simulation.
    // The first four fields are the INPUT, the last three are filled in by the algorithm.
    public class Process
    {
        public string Pid;       // Process ID, e.g. "P1"
        public int Arrival;      // Arrival Time (AT)
        public int Burst;        // Burst Time (BT)
        public int Priority;     // Lower number = higher priority

        public int Completion;   // Completion Time (CT)
        public int Turnaround;   // Turnaround Time (TAT) = CT - AT
        public int Waiting;      // Waiting Time (WT)     = TAT - BT

        public Process(string pid, int arrival, int burst, int priority = 0)
        {
            Pid = pid;
            Arrival = arrival;
            Burst = burst;
            Priority = priority;
        }
    }
}

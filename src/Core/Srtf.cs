namespace SchedulerSim.Core
{
    // Shortest Remaining Time First (preemptive SJF):
    // the process with the LEAST remaining burst time runs. When a new process arrives with a
    // shorter remaining time than the running one, it takes the CPU.
    public class Srtf : PreemptiveScheduler
    {
        public override string Name { get { return "SRTF (Preemptive SJF)"; } }

        protected override int Key(Process p, int remaining)
        {
            return remaining;   // less time left = runs first
        }
    }
}

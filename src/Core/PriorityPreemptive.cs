namespace SchedulerSim.Core
{
    // Priority Scheduling (preemptive): the process with the highest priority runs.
    // Smaller number = higher priority (1 is the highest).
    // When a new process arrives with a higher priority than the running one, it takes the CPU.
    public class PriorityPreemptive : PreemptiveScheduler
    {
        public override string Name { get { return "Priority (Preemptive)"; } }
        public override bool NeedsPriority { get { return true; } }

        protected override int Key(Process p, int remaining)
        {
            return p.Priority;   // smaller number = runs first
        }
    }
}

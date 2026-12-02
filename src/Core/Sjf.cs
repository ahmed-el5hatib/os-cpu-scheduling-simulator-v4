namespace SchedulerSim.Core
{
    // Shortest Job First (non-preemptive): the shortest burst runs first.
    public class Sjf : NonPreemptiveScheduler
    {
        public override string Name { get { return "SJF (Non-Preemptive)"; } }

        protected override bool IsBetter(Process a, Process b)
        {
            if (a.Burst != b.Burst) return a.Burst < b.Burst;
            return a.Arrival < b.Arrival;   // tie: earlier arrival first
        }
    }
}

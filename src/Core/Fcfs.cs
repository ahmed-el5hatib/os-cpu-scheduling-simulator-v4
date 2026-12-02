namespace SchedulerSim.Core
{
    // First Come First Served: the process that arrived first runs first.
    public class Fcfs : NonPreemptiveScheduler
    {
        public override string Name { get { return "FCFS"; } }

        protected override bool IsBetter(Process a, Process b)
        {
            return a.Arrival < b.Arrival;   // on a tie, the one listed first wins (we keep the current best)
        }
    }
}

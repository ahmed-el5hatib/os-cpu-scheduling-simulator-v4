using System.Collections.Generic;

namespace SchedulerSim.Core
{
    // The list of algorithms shown in the drop-down menu.
    //
    // v4 has FOUR algorithms: FCFS, SJF (non-preemptive), SRTF (preemptive) and Round Robin.
    // None of them needs a priority, so the Priority column stays hidden.
    // To make another version of the app, just change this list. Nothing else needs to change.
    public static class AlgorithmCatalog
    {
        public static List<Scheduler> GetAlgorithms()
        {
            List<Scheduler> list = new List<Scheduler>();
            list.Add(new Fcfs());
            list.Add(new Sjf());
            list.Add(new Srtf());
            list.Add(new RoundRobin());
            return list;
        }
    }
}

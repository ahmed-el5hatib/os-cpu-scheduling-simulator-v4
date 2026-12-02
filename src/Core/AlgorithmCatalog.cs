using System.Collections.Generic;

namespace SchedulerSim.Core
{
    // The list of algorithms shown in the drop-down menu.
    //
    // v4 has (same four as v2) FOUR algorithms: FCFS, Round Robin and the two PREEMPTIVE ones (SRTF, Priority).
    // To make another version of the app, just change this list. Nothing else needs to change.
    public static class AlgorithmCatalog
    {
        public static List<Scheduler> GetAlgorithms()
        {
            List<Scheduler> list = new List<Scheduler>();
            list.Add(new Srtf());
            list.Add(new PriorityPreemptive());
            list.Add(new Fcfs());
            list.Add(new RoundRobin());
            return list;
        }
    }
}

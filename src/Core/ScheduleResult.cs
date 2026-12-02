using System.Collections.Generic;

namespace SchedulerSim.Core
{
    // One block of the Gantt chart: the CPU runs Pid from Start to End.
    // Pid is "Idle" when the CPU has nothing to run.
    public class GanttSlice
    {
        public string Pid;
        public int Start;
        public int End;

        public GanttSlice(string pid, int start, int end)
        {
            Pid = pid;
            Start = start;
            End = end;
        }
    }

    // Everything an algorithm returns.
    public class ScheduleResult
    {
        public List<Process> Processes = new List<Process>();   // with CT / TAT / WT filled in
        public List<GanttSlice> Gantt = new List<GanttSlice>();
        public double AverageTurnaround;
        public double AverageWaiting;
        public double CpuUtilization;                           // in percent (0..100)

        // Called by every algorithm at the end to compute the averages and CPU utilization.
        public void CalculateTotals()
        {
            int sumTat = 0, sumWt = 0, busy = 0;
            int firstArrival = int.MaxValue, lastCompletion = 0;

            foreach (Process p in Processes)
            {
                p.Turnaround = p.Completion - p.Arrival;
                p.Waiting = p.Turnaround - p.Burst;
                sumTat += p.Turnaround;
                sumWt += p.Waiting;
                busy += p.Burst;
                if (p.Arrival < firstArrival) firstArrival = p.Arrival;
                if (p.Completion > lastCompletion) lastCompletion = p.Completion;
            }

            int n = Processes.Count;
            AverageTurnaround = (double)sumTat / n;
            AverageWaiting = (double)sumWt / n;

            // CPU utilization = time the CPU was busy / total time from the first arrival to the last completion.
            int totalTime = lastCompletion - firstArrival;
            CpuUtilization = 100.0 * busy / totalTime;
        }
    }
}

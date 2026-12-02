using System.Collections.Generic;
using SchedulerSim.Core;
using Xunit;

// Tests with small examples whose answers were worked out by hand.
public class SchedulerTests
{
    // Builds a list from (pid, arrival, burst, priority) tuples.
    static List<Process> Make(params (string, int, int, int)[] items)
    {
        var list = new List<Process>();
        foreach (var t in items) list.Add(new Process(t.Item1, t.Item2, t.Item3, t.Item4));
        return list;
    }

    // Gantt as text, e.g. "P1:0-5 P2:5-8"
    static string G(ScheduleResult r)
    {
        var parts = new List<string>();
        foreach (var s in r.Gantt) parts.Add(s.Pid + ":" + s.Start + "-" + s.End);
        return string.Join(" ", parts);
    }

    static Process Get(ScheduleResult r, string pid) { return r.Processes.Find(p => p.Pid == pid)!; }

    [Fact]
    public void Fcfs_Classic()
    {
        // P1 AT0 BT24, P2 AT0 BT3, P3 AT0 BT3
        var r = new Fcfs().Run(Make(("P1", 0, 24, 0), ("P2", 0, 3, 0), ("P3", 0, 3, 0)), 0);
        Assert.Equal("P1:0-24 P2:24-27 P3:27-30", G(r));
        Assert.Equal(0, Get(r, "P1").Waiting);
        Assert.Equal(24, Get(r, "P2").Waiting);
        Assert.Equal(27, Get(r, "P3").Waiting);
        Assert.Equal(17, r.AverageWaiting);
        Assert.Equal(27, r.AverageTurnaround);
        Assert.Equal(100, r.CpuUtilization);
    }

    [Fact]
    public void Fcfs_IdleGap()
    {
        // P1 runs 0-2, CPU idle 2-5, P2 runs 5-8. Utilization = 5/8
        var r = new Fcfs().Run(Make(("P1", 0, 2, 0), ("P2", 5, 3, 0)), 0);
        Assert.Equal("P1:0-2 Idle:2-5 P2:5-8", G(r));
        Assert.Equal(62.5, r.CpuUtilization);
        Assert.Equal(0, Get(r, "P2").Waiting);
    }

    [Fact]
    public void Fcfs_SortsByArrival_NotInputOrder()
    {
        var r = new Fcfs().Run(Make(("P1", 4, 2, 0), ("P2", 0, 3, 0)), 0);
        Assert.Equal("P2:0-3 Idle:3-4 P1:4-6", G(r));
    }

    [Fact]
    public void Srtf_Classic()
    {
        // AT 0,1,2,3  BT 8,4,9,5 (textbook example)
        // P1 runs 0-1; P2 (4) arrives and beats P1 (7 left): P2 1-5; then P4 (5) 5-10; then P1 (7) 10-17; P3 (9) 17-26
        var r = new Srtf().Run(Make(("P1", 0, 8, 0), ("P2", 1, 4, 0), ("P3", 2, 9, 0), ("P4", 3, 5, 0)), 0);
        Assert.Equal("P1:0-1 P2:1-5 P4:5-10 P1:10-17 P3:17-26", G(r));
        Assert.Equal(17, Get(r, "P1").Completion);
        Assert.Equal(9, Get(r, "P1").Waiting);
        Assert.Equal(0, Get(r, "P2").Waiting);
        Assert.Equal(15, Get(r, "P3").Waiting);
        Assert.Equal(2, Get(r, "P4").Waiting);
        Assert.Equal(6.5, r.AverageWaiting);
        Assert.Equal(13, r.AverageTurnaround);
    }

    [Fact]
    public void Srtf_AppExample()
    {
        // The example loaded by the app: P1(0,7) P2(2,4) P3(4,1) P4(5,4)
        // 0-2 P1 (5 left); P2 (4) preempts: 2-4; at 4 P3 (1) beats P2 (2 left): 4-5; P2 5-7; P4 7-11; P1 11-16
        var r = new Srtf().Run(Make(("P1", 0, 7, 3), ("P2", 2, 4, 1), ("P3", 4, 1, 4), ("P4", 5, 4, 2)), 0);
        Assert.Equal("P1:0-2 P2:2-4 P3:4-5 P2:5-7 P4:7-11 P1:11-16", G(r));
        Assert.Equal(3, r.AverageWaiting);
        Assert.Equal(7, r.AverageTurnaround);
        Assert.Equal(100, r.CpuUtilization);
    }

    [Fact]
    public void Srtf_EqualRemainingTime_DoesNotPreempt()
    {
        // At time 1: P1 has 4 left, P2 arrives with 4. Tie -> the running process (P1) keeps the CPU.
        var r = new Srtf().Run(Make(("P1", 0, 5, 0), ("P2", 1, 4, 0)), 0);
        Assert.Equal("P1:0-5 P2:5-9", G(r));
    }

    [Fact]
    public void Srtf_TieBetweenWaitingProcesses_EarlierArrivalFirst()
    {
        // At time 3 P2 and P3 both have 5 left and nobody is running: P2 arrived first.
        var r = new Srtf().Run(Make(("P3", 2, 5, 0), ("P2", 1, 5, 0), ("P1", 0, 3, 0)), 0);
        Assert.Equal("P1:0-3 P2:3-8 P3:8-13", G(r));
    }

    [Fact]
    public void Srtf_ArrivalAtTheMomentAProcessFinishes()
    {
        // P1 finishes exactly at 3 when P2 arrives: no gap, no idle.
        var r = new Srtf().Run(Make(("P1", 0, 3, 0), ("P2", 3, 2, 0)), 0);
        Assert.Equal("P1:0-3 P2:3-5", G(r));
    }

    [Fact]
    public void Srtf_IdleGap()
    {
        var r = new Srtf().Run(Make(("P1", 0, 2, 0), ("P2", 5, 3, 0)), 0);
        Assert.Equal("P1:0-2 Idle:2-5 P2:5-8", G(r));
        Assert.Equal(62.5, r.CpuUtilization);
    }

    [Fact]
    public void PriorityPreemptive_Classic()
    {
        // P1(0,7,prio 3) P2(2,4,1) P3(4,1,4) P4(5,4,2)
        // P1 0-2; P2 (prio 1) preempts 2-6; P4 (prio 2) 6-10; P1 10-15; P3 15-16
        var r = new PriorityPreemptive().Run(Make(("P1", 0, 7, 3), ("P2", 2, 4, 1), ("P3", 4, 1, 4), ("P4", 5, 4, 2)), 0);
        Assert.Equal("P1:0-2 P2:2-6 P4:6-10 P1:10-15 P3:15-16", G(r));
        Assert.Equal(15, Get(r, "P1").Completion);
        Assert.Equal(6, Get(r, "P2").Completion);
        Assert.Equal(16, Get(r, "P3").Completion);
        Assert.Equal(10, Get(r, "P4").Completion);
        Assert.Equal(9, r.AverageTurnaround);   // (15+4+12+5)/4
        Assert.Equal(5, r.AverageWaiting);      // (8+0+11+1)/4
    }

    [Fact]
    public void PriorityPreemptive_HigherPriorityArrivalInterrupts()
    {
        // P1 (prio 3) is interrupted at time 1 by P2 (prio 1), then continues.
        var r = new PriorityPreemptive().Run(Make(("P1", 0, 4, 3), ("P2", 1, 2, 1)), 0);
        Assert.Equal("P1:0-1 P2:1-3 P1:3-6", G(r));
        Assert.Equal(2, Get(r, "P1").Waiting);
    }

    [Fact]
    public void PriorityPreemptive_EqualPriority_DoesNotPreempt()
    {
        var r = new PriorityPreemptive().Run(Make(("P1", 0, 4, 2), ("P2", 1, 2, 2)), 0);
        Assert.Equal("P1:0-4 P2:4-6", G(r));
    }

    [Fact]
    public void PriorityPreemptive_EqualPriorityWaiting_EarlierArrivalFirst()
    {
        // P1 (prio 1) runs 0-3. P2 and P3 (both prio 2) wait; P2 arrived first.
        var r = new PriorityPreemptive().Run(Make(("P1", 0, 3, 1), ("P3", 2, 1, 2), ("P2", 1, 1, 2)), 0);
        Assert.Equal("P1:0-3 P2:3-4 P3:4-5", G(r));
    }

    [Fact]
    public void PriorityPreemptive_LowerPriorityArrivalDoesNotInterrupt_AndIdleAtStart()
    {
        var r = new PriorityPreemptive().Run(Make(("P1", 2, 3, 1), ("P2", 3, 1, 5)), 0);
        Assert.Equal("Idle:0-2 P1:2-5 P2:5-6", G(r));
    }

    [Fact]
    public void RoundRobin_Classic()
    {
        // P1 BT24, P2 BT3, P3 BT3, quantum 4 (textbook example)
        var r = new RoundRobin().Run(Make(("P1", 0, 24, 0), ("P2", 0, 3, 0), ("P3", 0, 3, 0)), 4);
        Assert.Equal("P1:0-4 P2:4-7 P3:7-10 P1:10-30", G(r));
        Assert.Equal(6, Get(r, "P1").Waiting);
        Assert.Equal(4, Get(r, "P2").Waiting);
        Assert.Equal(7, Get(r, "P3").Waiting);
        Assert.Equal(17.0 / 3, r.AverageWaiting, 6);
    }

    [Fact]
    public void RoundRobin_ArrivalsEnterQueueBeforePreemptedProcess()
    {
        // P1 AT0 BT5, P2 AT1 BT3, P3 AT2 BT1, quantum 2
        // 0-2 P1 | 2-4 P2 | 4-5 P3 | 5-7 P1 | 7-8 P2 | 8-9 P1
        var r = new RoundRobin().Run(Make(("P1", 0, 5, 0), ("P2", 1, 3, 0), ("P3", 2, 1, 0)), 2);
        Assert.Equal("P1:0-2 P2:2-4 P3:4-5 P1:5-7 P2:7-8 P1:8-9", G(r));
        Assert.Equal(9, Get(r, "P1").Completion);
        Assert.Equal(8, Get(r, "P2").Completion);
        Assert.Equal(5, Get(r, "P3").Completion);
    }

    [Fact]
    public void RoundRobin_IdleAtStart_And_MergesSameProcessSlices()
    {
        // Only one process, quantum 2, BT 5: slices merge into one block. Starts at 3 -> idle 0-3.
        var r = new RoundRobin().Run(Make(("P1", 3, 5, 0)), 2);
        Assert.Equal("Idle:0-3 P1:3-8", G(r));
    }

    [Fact]
    public void Input_IsNotModified()
    {
        var input = Make(("P1", 0, 3, 0));
        new Fcfs().Run(input, 0);
        Assert.Equal(0, input[0].Completion);
    }

    [Fact]
    public void Catalog_HasFourAlgorithms_SrtfPriorityFcfsRr()
    {
        Assert.Equal(4, AlgorithmCatalog.GetAlgorithms().Count);
    }
}

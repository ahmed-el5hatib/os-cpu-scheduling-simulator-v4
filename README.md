# CPU Scheduler Lab v4 - Lavender Edition

A small Windows desktop application (C#, WinForms) that simulates CPU scheduling algorithms.
You choose an algorithm, enter the processes, and the program shows the **Gantt chart**, the
**Completion / Turnaround / Waiting time** of every process, the **averages**, and the **CPU utilization**.

This is a **fourth, separate project** (see also [v1](https://github.com/ahmed-el5hatib/os-cpu-scheduling-simulator),
[v2](https://github.com/ahmed-el5hatib/os-cpu-scheduling-simulator-v2) and
[v3](https://github.com/ahmed-el5hatib/os-cpu-scheduling-simulator-v3)). It implements FCFS, SRTF, Priority (Preemptive)
and Round Robin, and has a soft **"Lavender" theme** (pale purple window, violet accents, pastel Gantt colors). The code is written to be **simple and easy to read**: plain C#, one small class per
algorithm, comments on every step.

## Algorithms in this version

| Algorithm | Notes |
|---|---|
| SRTF (Preemptive SJF) | The process with the least remaining time runs. A new arrival with less remaining time preempts the running process |
| Priority (Preemptive) | **Smaller number = higher priority** (1 is the highest). A new arrival with a higher priority preempts the running process |
| FCFS | First Come First Served |
| Round Robin | The user enters the **Time Quantum** |

Tie rules for the two preemptive algorithms: equal key -> the running process keeps the CPU (no preemption);
otherwise the earlier arrival goes first; otherwise the one listed first in the table.

## Download and run (no installation)

1. Go to the **Releases** page of this repository.
2. Download `CpuSchedulerSimulatorV4.exe` and double click it (Windows 10/11, 64-bit).
   It already contains everything it needs, you do not have to install .NET.

> Windows SmartScreen may warn about an unknown publisher because the file is not code-signed.
> Click "More info" then "Run anyway".

## How to use

1. **Select** the algorithm from the drop-down list.
2. **Enter the processes** in the table: PID, Arrival Time (AT), Burst Time (BT) and Priority
   (the Priority column appears only for Priority scheduling). For Round Robin also enter the **Time Quantum**.
   Use *Add Process*, *Remove Selected* or *Load Example*.
3. Press **Run Simulation**. You get the Gantt chart, CT / TAT / WT for each process,
   the average TAT and WT, and the CPU utilization.

## Formulas

- Turnaround Time (TAT) = Completion Time (CT) - Arrival Time (AT)
- Waiting Time (WT) = TAT - Burst Time (BT)
- Average TAT / WT = sum / number of processes
- CPU Utilization = busy time / total time x 100, where total time runs from the first arrival to the last completion.
  Gaps where no process has arrived yet appear as gray **Idle** blocks in the Gantt chart.

## Project structure

```
src/Core/   The scheduling logic. No user interface code here.
  Process.cs                  One process (input + results)
  ScheduleResult.cs           Gantt slices, averages, CPU utilization
  Scheduler.cs                Base class of every algorithm
  PreemptiveScheduler.cs      The shared one-time-unit-at-a-time loop of SRTF and Priority (preemptive)
  Srtf.cs  PriorityPreemptive.cs
  NonPreemptiveScheduler.cs   The shared loop used by FCFS
  Fcfs.cs  RoundRobin.cs
  AlgorithmCatalog.cs         The list of algorithms shown in the app
src/App/    The WinForms window
  MainForm.cs                 Controls and events
  GanttPanel.cs               Draws the Gantt chart
  Theme.cs                    All colors and fonts of the Lavender theme
tests/      Unit tests (xUnit) with hand-calculated examples (19 tests)
```

Start reading from `Fcfs.cs`, then `Srtf.cs` and `PreemptiveScheduler.cs`, then `RoundRobin.cs`.

## Adding an algorithm

1. Create a new class that inherits from `Scheduler` in `src/Core` (copy `RoundRobin.cs` as a starting point,
   or inherit from `PreemptiveScheduler` and only write `Key()`).
2. Fill in `Name`, `NeedsPriority`, `NeedsQuantum` and `Run()`.
3. Add one line `list.Add(new YourAlgorithm());` in `AlgorithmCatalog.cs`.

## Changing the theme

Everything about the look is in `src/App/Theme.cs` (colors, fonts) plus the Gantt palette in `GanttPanel.cs`.

## Build from source

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download) and Windows.

```
dotnet run --project src/App                 # run the app
dotnet test                                  # run the unit tests
dotnet publish src/App -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=true -o publish
```

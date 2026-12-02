using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SchedulerSim.Core;

namespace SchedulerSim.App
{
    // The one and only window of the application.
    // The controls are created in code (no designer) so everything is visible in this file.
    public class MainForm : Form
    {
        // ---- controls ----
        private ComboBox algorithmBox = new ComboBox();
        private Label quantumLabel = new Label();
        private NumericUpDown quantumBox = new NumericUpDown();
        private DataGridView inputGrid = new DataGridView();
        private Button addButton = new Button();
        private Button removeButton = new Button();
        private Button exampleButton = new Button();
        private Button runButton = new Button();
        private GanttPanel ganttPanel = new GanttPanel();
        private DataGridView resultGrid = new DataGridView();
        private Label summaryLabel = new Label();

        // The algorithms shown in the drop-down (see AlgorithmCatalog.cs).
        private List<Scheduler> algorithms = AlgorithmCatalog.GetAlgorithms();

        public MainForm()
        {
            Text = "CPU Scheduler Lab v4 - Lavender Edition";
            Width = 900;
            Height = 760;
            StartPosition = FormStartPosition.CenterScreen;

            BuildLayout();
            ApplyTheme();
            algorithmBox.SelectedIndex = 0;   // also triggers OnAlgorithmChanged
            LoadExample();
        }

        // ---------------------------------------------------------------
        // Step 0: create the controls and place them on the form
        // ---------------------------------------------------------------
        private void BuildLayout()
        {
            // --- Step 1: algorithm selection ---
            Label algoLabel = new Label();
            algoLabel.Text = "Algorithm:";
            algoLabel.SetBounds(15, 18, 70, 20);

            algorithmBox.DropDownStyle = ComboBoxStyle.DropDownList;
            algorithmBox.SetBounds(90, 15, 230, 25);
            foreach (Scheduler s in algorithms) algorithmBox.Items.Add(s.Name);
            algorithmBox.SelectedIndexChanged += OnAlgorithmChanged;

            quantumLabel.Text = "Time Quantum:";
            quantumLabel.SetBounds(350, 18, 95, 20);
            quantumBox.SetBounds(450, 15, 60, 25);
            quantumBox.Minimum = 1;
            quantumBox.Maximum = 1000;
            quantumBox.Value = 2;

            // --- Step 2: process table ---
            inputGrid.SetBounds(15, 55, 460, 220);
            inputGrid.AllowUserToAddRows = false;
            inputGrid.RowHeadersVisible = false;
            inputGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            inputGrid.Columns.Add("Pid", "PID");
            inputGrid.Columns.Add("Arrival", "Arrival Time (AT)");
            inputGrid.Columns.Add("Burst", "Burst Time (BT)");
            inputGrid.Columns.Add("Priority", "Priority");

            addButton.Text = "Add Process";
            addButton.SetBounds(490, 55, 130, 30);
            addButton.Click += OnAddClicked;

            removeButton.Text = "Remove Selected";
            removeButton.SetBounds(490, 95, 130, 30);
            removeButton.Click += OnRemoveClicked;

            exampleButton.Text = "Load Example";
            exampleButton.SetBounds(490, 135, 130, 30);
            exampleButton.Click += delegate { LoadExample(); };

            // --- Step 3: run ---
            runButton.Text = "Run Simulation";
            runButton.SetBounds(490, 235, 130, 40);
            runButton.Click += OnRunClicked;

            // --- Results ---
            Label ganttLabel = new Label();
            ganttLabel.Text = "Gantt Chart:";
            ganttLabel.SetBounds(15, 290, 200, 20);
            ganttPanel.SetBounds(15, 312, 860, 105);
            ganttPanel.BorderStyle = BorderStyle.FixedSingle;

            resultGrid.SetBounds(15, 430, 860, 200);
            resultGrid.ReadOnly = true;
            resultGrid.AllowUserToAddRows = false;
            resultGrid.RowHeadersVisible = false;
            resultGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            resultGrid.Columns.Add("Pid", "PID");
            resultGrid.Columns.Add("Arrival", "AT");
            resultGrid.Columns.Add("Burst", "BT");
            resultGrid.Columns.Add("Priority", "Priority");
            resultGrid.Columns.Add("Completion", "Completion Time (CT)");
            resultGrid.Columns.Add("Turnaround", "Turnaround Time (TAT)");
            resultGrid.Columns.Add("Waiting", "Waiting Time (WT)");

            summaryLabel.SetBounds(15, 640, 860, 60);
            summaryLabel.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);

            Label titleLabel = new Label();
            titleLabel.Text = "Scheduler Lab v4";
            titleLabel.Font = Theme.Title;
            titleLabel.ForeColor = Theme.Accent;
            titleLabel.TextAlign = ContentAlignment.MiddleRight;
            titleLabel.SetBounds(600, 8, 275, 36);

            Controls.AddRange(new Control[] {
                titleLabel, algoLabel, algorithmBox, quantumLabel, quantumBox,
                inputGrid, addButton, removeButton, exampleButton, runButton,
                ganttLabel, ganttPanel, resultGrid, summaryLabel
            });
        }

        // ---------------------------------------------------------------
        // Theme: soft lavender colors for every control (colors are defined in Theme.cs)
        // ---------------------------------------------------------------
        private void ApplyTheme()
        {
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            Font = Theme.Normal;

            foreach (Control c in Controls)
            {
                if (c is Label) { c.ForeColor = Theme.Text; c.BackColor = Theme.Background; }
                if (c is Button) StyleButton((Button)c, Theme.Button);
            }
            StyleButton(runButton, Theme.Accent);
            runButton.ForeColor = Color.White;
            runButton.Font = Theme.Bold;

            algorithmBox.FlatStyle = FlatStyle.Flat;
            algorithmBox.BackColor = Theme.Panel;
            algorithmBox.ForeColor = Theme.Text;
            quantumBox.BackColor = Theme.Panel;
            quantumBox.ForeColor = Theme.Text;
            quantumBox.BorderStyle = BorderStyle.FixedSingle;

            StyleGrid(inputGrid);
            StyleGrid(resultGrid);

            ganttPanel.BackColor = Theme.Panel;
            ganttPanel.BorderStyle = BorderStyle.None;
            summaryLabel.ForeColor = Theme.Accent;
            summaryLabel.BackColor = Theme.Background;
        }

        private static void StyleButton(Button b, Color back)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = back;
            b.ForeColor = Theme.Text;
            b.Cursor = Cursors.Hand;
        }

        private static void StyleGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;           // needed, otherwise Windows ignores our header colors
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Theme.Panel;
            g.GridColor = Theme.Grid;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Theme.Button;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Accent;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Button;
            g.ColumnHeadersDefaultCellStyle.Font = Theme.Bold;
            g.DefaultCellStyle.BackColor = Theme.Panel;
            g.DefaultCellStyle.ForeColor = Theme.Text;
            g.DefaultCellStyle.SelectionBackColor = Theme.Accent;
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Theme.PanelAlt;
        }

        // The Scheduler currently selected in the drop-down.
        private Scheduler SelectedAlgorithm()
        {
            return algorithms[algorithmBox.SelectedIndex];
        }

        // ---------------------------------------------------------------
        // Events
        // ---------------------------------------------------------------

        // When the algorithm changes, show only the inputs it needs.
        private void OnAlgorithmChanged(object sender, EventArgs e)
        {
            Scheduler algo = SelectedAlgorithm();
            quantumLabel.Visible = algo.NeedsQuantum;
            quantumBox.Visible = algo.NeedsQuantum;
            inputGrid.Columns["Priority"].Visible = algo.NeedsPriority;
            resultGrid.Columns["Priority"].Visible = algo.NeedsPriority;
        }

        private void OnAddClicked(object sender, EventArgs e)
        {
            // Next PID name: P1, P2, P3, ...
            string pid = "P" + (inputGrid.Rows.Count + 1);
            inputGrid.Rows.Add(pid, "0", "1", "1");
        }

        private void OnRemoveClicked(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in inputGrid.SelectedRows)
                inputGrid.Rows.Remove(row);
        }

        // Fills the table with a sample so the user can press Run right away.
        private void LoadExample()
        {
            inputGrid.Rows.Clear();
            inputGrid.Rows.Add("P1", "0", "7", "3");
            inputGrid.Rows.Add("P2", "2", "4", "1");
            inputGrid.Rows.Add("P3", "4", "1", "4");
            inputGrid.Rows.Add("P4", "5", "4", "2");
        }

        // Step 3: read the input, run the algorithm, show the results.
        private void OnRunClicked(object sender, EventArgs e)
        {
            List<Process> processes = ReadProcesses();
            if (processes == null) return;   // input was invalid, a message was already shown

            Scheduler algo = SelectedAlgorithm();
            ScheduleResult result = algo.Run(processes, (int)quantumBox.Value);

            ShowResult(result);
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        // Reads and checks the input table. Returns null (after showing a message) if something is wrong.
        private List<Process> ReadProcesses()
        {
            inputGrid.EndEdit();   // finish editing the cell the user is typing in

            if (inputGrid.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one process.");
                return null;
            }

            List<Process> list = new List<Process>();
            HashSet<string> usedPids = new HashSet<string>();

            foreach (DataGridViewRow row in inputGrid.Rows)
            {
                string pid = Convert.ToString(row.Cells["Pid"].Value).Trim();
                int arrival, burst, priority = 0;

                if (pid == "" || !usedPids.Add(pid))
                {
                    MessageBox.Show("Every process needs a different, non-empty PID.");
                    return null;
                }
                if (!int.TryParse(Convert.ToString(row.Cells["Arrival"].Value), out arrival) || arrival < 0)
                {
                    MessageBox.Show("Arrival Time of " + pid + " must be a whole number (0 or more).");
                    return null;
                }
                if (!int.TryParse(Convert.ToString(row.Cells["Burst"].Value), out burst) || burst <= 0)
                {
                    MessageBox.Show("Burst Time of " + pid + " must be a whole number greater than 0.");
                    return null;
                }
                if (SelectedAlgorithm().NeedsPriority &&
                    !int.TryParse(Convert.ToString(row.Cells["Priority"].Value), out priority))
                {
                    MessageBox.Show("Priority of " + pid + " must be a whole number.");
                    return null;
                }

                list.Add(new Process(pid, arrival, burst, priority));
            }
            return list;
        }

        // Shows the Gantt chart, the results table and the averages.
        private void ShowResult(ScheduleResult result)
        {
            ganttPanel.ShowChart(result.Gantt);

            resultGrid.Rows.Clear();
            foreach (Process p in result.Processes)
                resultGrid.Rows.Add(p.Pid, p.Arrival, p.Burst, p.Priority, p.Completion, p.Turnaround, p.Waiting);

            summaryLabel.Text =
                "Average Turnaround Time = " + result.AverageTurnaround.ToString("0.00") +
                "     Average Waiting Time = " + result.AverageWaiting.ToString("0.00") + "\r\n" +
                "CPU Utilization = " + result.CpuUtilization.ToString("0.00") + " %";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private ListBox lstWorking;
        private ListBox lstWaiting;
        private ListBox lstCreated;
        private Button btnCreate;
        private NumericUpDown numSemaphore;
        private Label lblWorking;
        private Label lblWaiting;
        private Label lblCreated;
        private Label lblPlaces;

        private int threadCount = 0;
        private Semaphore semaphore;
        private List<Thread> allThreads = new List<Thread>();

        public Form1()
        {
            InitializeComponent();
            InitializeUI();
            semaphore = new Semaphore((int)numSemaphore.Value, (int)numSemaphore.Value);
        }

        private void InitializeUI()
        {
            this.Size = new Size(750, 400);
            this.Text = "Threads & Semaphore";

            lstWorking = new ListBox() { Location = new Point(20, 50), Size = new Size(200, 200) };
            this.Controls.Add(lstWorking);

            lstWaiting = new ListBox() { Location = new Point(260, 50), Size = new Size(200, 200) };
            this.Controls.Add(lstWaiting);

            lstCreated = new ListBox() { Location = new Point(500, 50), Size = new Size(200, 200) };
            lstCreated.MouseDoubleClick += lstCreated_DoubleClick;
            this.Controls.Add(lstCreated);

            btnCreate = new Button() { Text = "Create New", Location = new Point(590, 270), Size = new Size(110, 30) };
            btnCreate.Click += btnCreate_Click;
            this.Controls.Add(btnCreate);

            numSemaphore = new NumericUpDown() { Location = new Point(140, 270), Size = new Size(60, 30), Minimum = 1, Maximum = 10, Value = 2 };
            numSemaphore.ValueChanged += numSemaphore_ValueChanged;
            this.Controls.Add(numSemaphore);

            lblWorking = new Label() { Text = "Working Threads", Location = new Point(20, 25), AutoSize = true };
            this.Controls.Add(lblWorking);

            lblWaiting = new Label() { Text = "Waiting Threads", Location = new Point(260, 25), AutoSize = true };
            this.Controls.Add(lblWaiting);

            lblCreated = new Label() { Text = "Created Threads", Location = new Point(500, 25), AutoSize = true };
            this.Controls.Add(lblCreated);

            lblPlaces = new Label() { Text = "Places in Semaphore:", Location = new Point(20, 275), AutoSize = true };
            this.Controls.Add(lblPlaces);
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            threadCount++;
            string threadName = $"Thread {threadCount}";

            lstCreated.Items.Add(threadName);

            Thread thread = new Thread(() => ThreadWork(threadName));
            thread.Name = threadName;
            allThreads.Add(thread);

            thread.Start();


            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 3000;
            timer.Tick += (s, ev) =>
            {
                lstCreated.Items.Remove(threadName);
                lstWaiting.Items.Add(threadName);
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        private void lstCreated_DoubleClick(object sender, EventArgs e)
        {
            if (lstCreated.SelectedItem == null) return;

            string threadName = lstCreated.SelectedItem.ToString();
            Thread thread = allThreads.Find(t => t.Name == threadName);
            if (thread != null && !thread.IsAlive)
            {
                thread.Name = threadName;
                thread.Start();

                lstCreated.Items.Remove(threadName);
                lstWaiting.Items.Add(threadName);
            }
        }


        private void numSemaphore_ValueChanged(object sender, EventArgs e)
        {
            int value = (int)numSemaphore.Value;
            semaphore = new Semaphore(value, value);
        }

        private void ThreadWork(string name)
        {
            this.Invoke(new Action(() => lstWaiting.Items.Add(name)));

            semaphore.WaitOne();

            this.Invoke(new Action(() => lstWaiting.Items.Remove(name)));
            this.Invoke(new Action(() => lstWorking.Items.Add(name)));

            Thread.Sleep(3000);

            this.Invoke(new Action(() => lstWorking.Items.Remove(name)));

            semaphore.Release();
        }
    }
}
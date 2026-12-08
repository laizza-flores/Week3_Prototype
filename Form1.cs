using System;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Connect button events
            btnJoin.Click -= btnJoin_Click;
            btnJoin.Click += btnJoin_Click;

            btnRemove.Click -= btnRemove_Click;
            btnRemove.Click += btnRemove_Click;

            // Initial state
            lstQueue.Items.Clear();
            txtName.Clear();
            lblStatus.Text = "Status: Ready";

            UpdateCount();

            Shown += (s, e) => txtName.Focus();
        }

        private void btnJoin_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            // Reject blank input
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Please enter a student name.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                lblStatus.Text = "Status: Name is required.";
                txtName.Focus();
                return;
            }

            // Reject invalid characters
            if (!Regex.IsMatch(name, @"^[\p{L}][\p{L} .'\u2019-]*$"))
            {
                MessageBox.Show(
                    "Please enter a valid student name.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                lblStatus.Text = "Status: Invalid student name.";
                txtName.Focus();
                return;
            }

            // Add student to the queue
            lstQueue.Items.Add(name);

            lblStatus.Text = "Status: " + name + " joined the queue.";

            txtName.Clear();
            UpdateCount();
            txtName.Focus();
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            // Check if a student is selected
            if (lstQueue.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a student to remove.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                lblStatus.Text = "Status: No student selected.";
                return;
            }

            string name = lstQueue.SelectedItem?.ToString() ?? "";

            // Confirm removal
            DialogResult result = MessageBox.Show(
                "Remove " + name + " from the queue?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);

                lblStatus.Text = "Status: " + name + " was removed.";

                UpdateCount();
            }
            else
            {
                lblStatus.Text = "Status: Removal canceled.";
            }
        }

        // Update queue counter
        private void UpdateCount()
        {
            lblCount.Text = lstQueue.Items.Count.ToString("D2");
        }

        // Existing Designer events
        private void lblHeading_Click(object? sender, EventArgs e)
        {
        }

        private void lblEntryTitle_Click(object? sender, EventArgs e)
        {
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            txtName.Focus();
        }
    }
}
namespace Week3_Prototype
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCategory = new Label();
            lblHeading = new Label();
            lblSubtitle = new Label();
            pnlCounter = new Panel();
            lblCount = new Label();
            lblCounterTitle = new Label();
            pnlQueue = new Panel();
            lstQueue = new ListBox();
            lblQueueTitle = new Label();
            pnlEntry = new Panel();
            lblHint = new Label();
            lblEntryDescription = new Label();
            lblName = new Label();
            txtName = new TextBox();
            btnJoin = new Button();
            lblEntryTitle = new Label();
            pnlBottom = new Panel();
            lblStatus = new Label();
            btnRemove = new Button();
            pnlCounter.SuspendLayout();
            pnlQueue.SuspendLayout();
            pnlEntry.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.ForeColor = Color.FromArgb(173, 99, 75);
            lblCategory.Location = new Point(30, 20);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(156, 23);
            lblCategory.TabIndex = 0;
            lblCategory.Text = "CAMPUS SERVICES";
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 25.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.FromArgb(64, 60, 51);
            lblHeading.Location = new Point(25, 43);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(319, 57);
            lblHeading.TabIndex = 1;
            lblHeading.Text = "Student Queue";
            lblHeading.Click += lblHeading_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(133, 122, 110);
            lblSubtitle.Location = new Point(30, 100);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(337, 23);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "A simpler way to manage waiting students.";
            // 
            // pnlCounter
            // 
            pnlCounter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlCounter.BackColor = Color.FromArgb(238, 231, 219);
            pnlCounter.Controls.Add(lblCount);
            pnlCounter.Controls.Add(lblCounterTitle);
            pnlCounter.Location = new Point(690, 25);
            pnlCounter.Name = "pnlCounter";
            pnlCounter.Size = new Size(180, 100);
            pnlCounter.TabIndex = 4;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 28F);
            lblCount.ForeColor = Color.FromArgb(173, 99, 75);
            lblCount.Location = new Point(9, 31);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(77, 62);
            lblCount.TabIndex = 4;
            lblCount.Text = "00";
            // 
            // lblCounterTitle
            // 
            lblCounterTitle.AutoSize = true;
            lblCounterTitle.BackColor = Color.Transparent;
            lblCounterTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCounterTitle.ForeColor = Color.FromArgb(117, 107, 96);
            lblCounterTitle.Location = new Point(9, 8);
            lblCounterTitle.Name = "lblCounterTitle";
            lblCounterTitle.Size = new Size(88, 23);
            lblCounterTitle.TabIndex = 4;
            lblCounterTitle.Text = "IN QUEUE";
            // 
            // pnlQueue
            // 
            pnlQueue.BackColor = Color.White;
            pnlQueue.BorderStyle = BorderStyle.FixedSingle;
            pnlQueue.Controls.Add(lstQueue);
            pnlQueue.Controls.Add(lblQueueTitle);
            pnlQueue.Location = new Point(30, 150);
            pnlQueue.Name = "pnlQueue";
            pnlQueue.Size = new Size(480, 327);
            pnlQueue.TabIndex = 2;
            // 
            // lstQueue
            // 
            lstQueue.BackColor = Color.FromArgb(249, 246, 239);
            lstQueue.BorderStyle = BorderStyle.None;
            lstQueue.Font = new Font("Segoe UI", 12F);
            lstQueue.ForeColor = Color.FromArgb(64, 60, 51);
            lstQueue.FormattingEnabled = true;
            lstQueue.IntegralHeight = false;
            lstQueue.Location = new Point(15, 55);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(448, 256);
            lstQueue.TabIndex = 0;
            // 
            // lblQueueTitle
            // 
            lblQueueTitle.AutoSize = true;
            lblQueueTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQueueTitle.ForeColor = Color.FromArgb(64, 60, 51);
            lblQueueTitle.Location = new Point(15, 15);
            lblQueueTitle.Name = "lblQueueTitle";
            lblQueueTitle.Size = new Size(143, 31);
            lblQueueTitle.TabIndex = 0;
            lblQueueTitle.Text = "Waiting List";
            // 
            // pnlEntry
            // 
            pnlEntry.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlEntry.BackColor = Color.FromArgb(238, 231, 219);
            pnlEntry.Controls.Add(lblHint);
            pnlEntry.Controls.Add(lblEntryDescription);
            pnlEntry.Location = new Point(522, 150);
            pnlEntry.Name = "pnlEntry";
            pnlEntry.Size = new Size(348, 327);
            pnlEntry.TabIndex = 5;
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.BackColor = Color.FromArgb(238, 231, 219);
            lblHint.Font = new Font("Segoe UI", 9F);
            lblHint.ForeColor = Color.FromArgb(133, 122, 110);
            lblHint.Location = new Point(22, 292);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(234, 20);
            lblHint.TabIndex = 5;
            lblHint.Text = "Please enter a valid student name.";
            // 
            // lblEntryDescription
            // 
            lblEntryDescription.AutoSize = true;
            lblEntryDescription.ForeColor = Color.FromArgb(133, 122, 110);
            lblEntryDescription.Location = new Point(20, 56);
            lblEntryDescription.Name = "lblEntryDescription";
            lblEntryDescription.Size = new Size(254, 23);
            lblEntryDescription.TabIndex = 3;
            lblEntryDescription.Text = "\tRegister a student in the queue.";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.FromArgb(238, 231, 219);
            lblName.Font = new Font("Segoe UI", 11F);
            lblName.ForeColor = Color.FromArgb(64, 60, 51);
            lblName.Location = new Point(543, 273);
            lblName.Name = "lblName";
            lblName.Size = new Size(131, 25);
            lblName.TabIndex = 4;
            lblName.Text = "Student Name";
            // 
            // txtName
            // 
            txtName.BackColor = Color.White;
            txtName.Font = new Font("Segoe UI", 12F);
            txtName.Location = new Point(543, 309);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Enter student name...";
            txtName.Size = new Size(300, 34);
            txtName.TabIndex = 0;
            // 
            // btnJoin
            // 
            btnJoin.BackColor = Color.FromArgb(173, 99, 75);
            btnJoin.Cursor = Cursors.Hand;
            btnJoin.FlatStyle = FlatStyle.Flat;
            btnJoin.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnJoin.ForeColor = Color.White;
            btnJoin.Location = new Point(543, 365);
            btnJoin.Name = "btnJoin";
            btnJoin.Size = new Size(300, 45);
            btnJoin.TabIndex = 1;
            btnJoin.Text = "+ Join Queue";
            btnJoin.UseVisualStyleBackColor = false;
            // 
            // lblEntryTitle
            // 
            lblEntryTitle.AutoSize = true;
            lblEntryTitle.BackColor = Color.FromArgb(238, 231, 219);
            lblEntryTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEntryTitle.ForeColor = Color.FromArgb(64, 60, 51);
            lblEntryTitle.Location = new Point(539, 151);
            lblEntryTitle.Name = "lblEntryTitle";
            lblEntryTitle.Size = new Size(165, 41);
            lblEntryTitle.TabIndex = 3;
            lblEntryTitle.Text = "New Entry";
            lblEntryTitle.Click += lblEntryTitle_Click;
            // 
            // pnlBottom
            // 
            pnlBottom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlBottom.BackColor = Color.FromArgb(232, 224, 211);
            pnlBottom.Controls.Add(lblStatus);
            pnlBottom.Controls.Add(btnRemove);
            pnlBottom.Location = new Point(0, 496);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(900, 80);
            pnlBottom.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(81, 75, 64);
            lblStatus.Location = new Point(46, 27);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(119, 23);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status: Ready";
            // 
            // btnRemove
            // 
            btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRemove.BackColor = Color.FromArgb(64, 60, 51);
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(629, 18);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(250, 45);
            btnRemove.TabIndex = 0;
            btnRemove.TabStop = false;
            btnRemove.Text = "Remove Selected";
            btnRemove.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 246, 239);
            ClientSize = new Size(900, 584);
            Controls.Add(pnlBottom);
            Controls.Add(lblEntryTitle);
            Controls.Add(btnJoin);
            Controls.Add(txtName);
            Controls.Add(pnlCounter);
            Controls.Add(lblName);
            Controls.Add(lblSubtitle);
            Controls.Add(lblHeading);
            Controls.Add(lblCategory);
            Controls.Add(pnlQueue);
            Controls.Add(pnlEntry);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Campus Queue Manager";
            Load += Form1_Load;
            pnlCounter.ResumeLayout(false);
            pnlCounter.PerformLayout();
            pnlQueue.ResumeLayout(false);
            pnlQueue.PerformLayout();
            pnlEntry.ResumeLayout(false);
            pnlEntry.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCategory;
        private Label lblHeading;
        private Label lblSubtitle;
        private Panel pnlCounter;
        private Label lblCounterTitle;
        private Label lblCount;
        private Panel pnlQueue;
        private Label lblQueueTitle;
        private Panel pnlEntry;
        private ListBox lstQueue;
        private Label lblHint;
        private Button btnJoin;
        private TextBox txtName;
        private Label lblName;
        private Label lblEntryDescription;
        private Label lblEntryTitle;
        private Button btnRemove;
        private Label lblStatus;
        private Panel pnlBottom;
    }
}

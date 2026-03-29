using System;
using System.Drawing;
using System.Windows.Forms;

namespace NoterAppGUI
{
    public partial class NoteForm : Form
    {
        public Note Note { get; private set; }

        public NoteForm()
        {
            InitializeComponent();
            Note = new Note();
            Text = "New Note";
            SetupPlaceholders();
        }

        public NoteForm(Note note) : this()
        {
            Note = note;
            Text = "Edit Note";
            txtTitle.Text = note.Title;
            txtTitle.ForeColor = Color.Black;
            txtContent.Text = note.Content;
            txtContent.ForeColor = Color.Black;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string title = GetRealText(txtTitle, "Enter title...");
            string content = GetRealText(txtContent, "Enter your note here...");

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a title for the note.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            Note.Title = title;
            Note.Content = content;
            DialogResult = DialogResult.OK;
            Close();
        }

        private string GetRealText(TextBox box, string placeholder)
        {
            return box.Text == placeholder ? string.Empty : box.Text.Trim();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                BtnCancel_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == (Keys.Control | Keys.Enter))
            {
                BtnSave_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private TextBox txtTitle;
        private TextBox txtContent;
        private Button btnSave;
        private Button btnCancel;
        private Label lblTitle;
        private Label lblContent;
        private Label lblHint;

        private void InitializeComponent()
        {
            txtTitle = new TextBox();
            txtContent = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblTitle = new Label();
            lblContent = new Label();
            lblHint = new Label();
            SuspendLayout();

            lblTitle.Text = "Title";
            lblTitle.Location = new Point(20, 16);
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtTitle.Location = new Point(20, 36);
            txtTitle.Size = new Size(400, 26);
            txtTitle.TabIndex = 0;
            txtTitle.Font = new Font("Segoe UI", 10F);

            lblContent.Text = "Content";
            lblContent.Location = new Point(20, 78);
            lblContent.AutoSize = true;
            lblContent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtContent.Location = new Point(20, 98);
            txtContent.Multiline = true;
            txtContent.ScrollBars = ScrollBars.Vertical;
            txtContent.Size = new Size(400, 210);
            txtContent.TabIndex = 1;
            txtContent.Font = new Font("Segoe UI", 10F);
            txtContent.AcceptsReturn = true;
            txtContent.AcceptsTab = true;

            lblHint.Text = "Ctrl+Enter to save  ·  Esc to cancel";
            lblHint.Location = new Point(20, 318);
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 8F);
            lblHint.ForeColor = Color.Gray;

            btnSave.BackColor = Color.FromArgb(0, 120, 212);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Location = new Point(320, 346);
            btnSave.Size = new Size(100, 32);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.Font = new Font("Segoe UI", 9F);
            btnSave.Click += new EventHandler(BtnSave_Click);

            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(210, 346);
            btnCancel.Size = new Size(100, 32);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.Font = new Font("Segoe UI", 9F);
            btnCancel.Click += new EventHandler(BtnCancel_Click);

            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(440, 396);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(lblTitle);
            Controls.Add(txtTitle);
            Controls.Add(lblContent);
            Controls.Add(txtContent);
            Controls.Add(lblHint);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "NoteForm";
            Text = "New Note";
            ResumeLayout(false);
            PerformLayout();
        }

        private void SetupPlaceholders()
        {
            SetupPlaceholder(txtTitle, "Enter title...");
            SetupPlaceholder(txtContent, "Enter your note here...");
        }

        private void SetupPlaceholder(TextBox box, string placeholder)
        {
            box.Text = placeholder;
            box.ForeColor = Color.Gray;

            box.GotFocus += (s, e) =>
            {
                if (box.Text == placeholder)
                {
                    box.Text = "";
                    box.ForeColor = Color.Black;
                }
            };
            box.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(box.Text))
                {
                    box.Text = placeholder;
                    box.ForeColor = Color.Gray;
                }
            };
        }
    }
}

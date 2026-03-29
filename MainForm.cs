using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NoterAppGUI
{
    public partial class MainForm : Form
    {
        private NoteManager noteManager;
        private ListBox listBoxNotes;
        private Button btnCreate;
        private Button btnEdit;
        private Button btnDelete;
        private TextBox txtSearch;
        private Label lblSearch;
        private Label lblStatus;

        public MainForm()
        {
            InitializeComponent();
            noteManager = new NoteManager();
            LoadNotes();
        }

        private void LoadNotes(string filter = "")
        {
            listBoxNotes.Items.Clear();
            var notes = noteManager.GetNotes()
                .OrderByDescending(n => n.UpdatedAt ?? n.CreatedAt);

            foreach (var note in notes)
            {
                if (string.IsNullOrEmpty(filter) ||
                    note.Title.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    note.Content.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    listBoxNotes.Items.Add(note);
                }
            }

            UpdateStatus();
        }

        private void UpdateStatus()
        {
            int total = noteManager.GetNotes().Count;
            int shown = listBoxNotes.Items.Count;
            lblStatus.Text = total == shown
                ? $"{total} note{(total != 1 ? "s" : "")}"
                : $"Showing {shown} of {total} note{(total != 1 ? "s" : "")}";
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            NoteForm noteForm = new NoteForm();
            if (noteForm.ShowDialog() == DialogResult.OK)
            {
                noteManager.AddNote(noteForm.Note);
                LoadNotes(txtSearch.Text);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (listBoxNotes.SelectedItem is Note selectedNote)
            {
                NoteForm noteForm = new NoteForm(selectedNote);
                if (noteForm.ShowDialog() == DialogResult.OK)
                {
                    noteManager.UpdateNote(noteForm.Note);
                    LoadNotes(txtSearch.Text);
                }
            }
            else
            {
                MessageBox.Show("Please select a note to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxNotes.SelectedItem is Note selectedNote)
            {
                var result = MessageBox.Show(
                    $"Delete \"{selectedNote.Title}\"?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    noteManager.DeleteNote(selectedNote.Id);
                    LoadNotes(txtSearch.Text);
                }
            }
            else
            {
                MessageBox.Show("Please select a note to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ListBoxNotes_DoubleClick(object sender, EventArgs e)
        {
            BtnEdit_Click(sender, e);
        }

        private void ListBoxNotes_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            var note = (Note)listBoxNotes.Items[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            // Background
            Color backColor = selected
                ? Color.FromArgb(0, 120, 212)
                : (e.Index % 2 == 0 ? Color.White : Color.FromArgb(248, 249, 252));
            using (var backBrush = new SolidBrush(backColor))
                e.Graphics.FillRectangle(backBrush, e.Bounds);

            // Left accent bar
            Color accentColor = selected ? Color.FromArgb(0, 80, 160) : Color.FromArgb(0, 120, 212);
            using (var accentBrush = new SolidBrush(accentColor))
                e.Graphics.FillRectangle(accentBrush, e.Bounds.X, e.Bounds.Y, 4, e.Bounds.Height);

            // Bottom separator
            if (!selected)
                using (var sepPen = new Pen(Color.FromArgb(230, 230, 235)))
                    e.Graphics.DrawLine(sepPen, e.Bounds.Left + 4, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            // Date string (draw first to measure width)
            var date = note.UpdatedAt ?? note.CreatedAt;
            string dateStr = date.ToString("MMM d, yyyy");
            using (var dateFont = new Font("Segoe UI", 8.5F))
            {
                Color dateColor = selected ? Color.FromArgb(180, 220, 255) : Color.Gray;
                SizeF dateSize = e.Graphics.MeasureString(dateStr, dateFont);
                float dateX = e.Bounds.Right - dateSize.Width - 12;
                float dateY = e.Bounds.Y + (e.Bounds.Height - dateSize.Height) / 2f;
                using (var dateBrush = new SolidBrush(dateColor))
                    e.Graphics.DrawString(dateStr, dateFont, dateBrush, dateX, dateY);

                // Title (bold, left side, doesn't overlap date)
                using (var titleFont = new Font("Segoe UI", 9.5F, FontStyle.Regular))
                {
                    Color titleColor = selected ? Color.White : Color.FromArgb(30, 30, 30);
                    var titleRect = new RectangleF(e.Bounds.X + 14, e.Bounds.Y + 4,
                        dateX - e.Bounds.X - 20, e.Bounds.Height - 8);
                    using (var titleBrush = new SolidBrush(titleColor))
                    using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                        e.Graphics.DrawString(note.Title, titleFont, titleBrush, titleRect, sf);
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadNotes(txtSearch.Text);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.N))
            {
                BtnCreate_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == (Keys.Control | Keys.E))
            {
                BtnEdit_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.Delete && listBoxNotes.Focused)
            {
                BtnDelete_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void InitializeComponent()
        {
            txtSearch = new TextBox();
            lblSearch = new Label();
            listBoxNotes = new ListBox();
            btnCreate = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            lblStatus = new Label();
            SuspendLayout();

            lblSearch.Text = "Search:";
            lblSearch.Location = new Point(12, 15);
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F);

            txtSearch.Location = new Point(68, 12);
            txtSearch.Size = new Size(620, 26);
            txtSearch.TabIndex = 0;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.TextChanged += new EventHandler(TxtSearch_TextChanged);

            listBoxNotes.FormattingEnabled = true;
            listBoxNotes.DrawMode = DrawMode.OwnerDrawFixed;
            listBoxNotes.ItemHeight = 42;
            listBoxNotes.Location = new Point(12, 48);
            listBoxNotes.Size = new Size(676, 374);
            listBoxNotes.TabIndex = 1;
            listBoxNotes.Font = new Font("Segoe UI", 9.5F);
            listBoxNotes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            listBoxNotes.DoubleClick += new EventHandler(ListBoxNotes_DoubleClick);
            listBoxNotes.DrawItem += new DrawItemEventHandler(ListBoxNotes_DrawItem);

            lblStatus.Text = "0 notes";
            lblStatus.Location = new Point(12, 438);
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 8.5F);
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnCreate.Location = new Point(202, 433);
            btnCreate.Size = new Size(110, 32);
            btnCreate.TabIndex = 2;
            btnCreate.Text = "New Note";
            btnCreate.Font = new Font("Segoe UI", 9F);
            btnCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCreate.Click += new EventHandler(BtnCreate_Click);

            btnEdit.Location = new Point(320, 433);
            btnEdit.Size = new Size(110, 32);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit Note";
            btnEdit.Font = new Font("Segoe UI", 9F);
            btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEdit.Click += new EventHandler(BtnEdit_Click);

            btnDelete.ForeColor = Color.Red;
            btnDelete.Location = new Point(438, 433);
            btnDelete.Size = new Size(110, 32);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete Note";
            btnDelete.Font = new Font("Segoe UI", 9F);
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.Click += new EventHandler(BtnDelete_Click);

            ClientSize = new Size(700, 480);
            MinimumSize = new Size(500, 380);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(listBoxNotes);
            Controls.Add(lblStatus);
            Controls.Add(btnCreate);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Text = "NoterApp";
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Load += new EventHandler(MainForm_Load);
            ResumeLayout(false);
        }

        private void MainForm_Load(object sender, EventArgs e) { }
    }
}

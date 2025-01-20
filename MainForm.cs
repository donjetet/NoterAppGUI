using System;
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
        private Button btnRefresh;

        public MainForm()
        {
            InitializeComponent();
            noteManager = new NoteManager();
            LoadNotes();
        }

        private void LoadNotes()
        {
            listBoxNotes.Items.Clear();
            foreach (var note in noteManager.GetNotes())
            {
                listBoxNotes.Items.Add(note);
            }
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            NoteForm noteForm = new NoteForm();
            if (noteForm.ShowDialog() == DialogResult.OK)
            {
                noteManager.AddNote(noteForm.Note);
                LoadNotes();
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
                    LoadNotes();
                }
            }
            else
            {
                MessageBox.Show("Please select a note to edit.");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxNotes.SelectedItem is Note selectedNote)
            {
                var confirmResult = MessageBox.Show("Are you sure you want to delete this note?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    noteManager.DeleteNote(selectedNote.Id);
                    LoadNotes();
                }
            }
            else
            {
                MessageBox.Show("Please select a note to delete.");
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadNotes();
        }

        private void InitializeComponent()
        {
            listBoxNotes = new ListBox();
            btnCreate = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            SuspendLayout();
        
            listBoxNotes.FormattingEnabled = true;
            listBoxNotes.ItemHeight = 16;
            listBoxNotes.Location = new System.Drawing.Point(12, 12);
            listBoxNotes.Name = "listBoxNotes";
            listBoxNotes.Size = new System.Drawing.Size(570, 292);
            listBoxNotes.TabIndex = 0;
    
            btnCreate.Location = new System.Drawing.Point(12, 332);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new System.Drawing.Size(100, 30);
            btnCreate.TabIndex = 1;
            btnCreate.Text = "Create Note";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += new EventHandler(BtnCreate_Click);

            btnEdit.Location = new System.Drawing.Point(159, 332);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new System.Drawing.Size(100, 30);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Edit Note";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += new EventHandler(BtnEdit_Click);

            btnDelete.ForeColor = System.Drawing.Color.Red;
            btnDelete.Location = new System.Drawing.Point(319, 332);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(100, 30);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete Note";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += new EventHandler(BtnDelete_Click);
      
            btnRefresh.Location = new System.Drawing.Point(468, 332);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(100, 30);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += new EventHandler(BtnRefresh_Click);
    
            ClientSize = new System.Drawing.Size(594, 420);
            Controls.Add(listBoxNotes);
            Controls.Add(btnCreate);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Name = "MainForm";
            Load += new EventHandler(MainForm_Load);
            ResumeLayout(false);

        }

        private void MainForm_Load(object sender, EventArgs e) { }
    }
}

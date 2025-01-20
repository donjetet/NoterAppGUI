using System;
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
            AddEventHandlers();
        }

        public NoteForm(Note note) : this()
        {
            Note = note;
            txtTitle.Text = note.Title;
            txtContent.Text = note.Content;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Note.Title = txtTitle.Text;
            Note.Content = txtContent.Text;

            MessageBox.Show("Do you want to save this note?");

            DialogResult = DialogResult.OK;

            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private TextBox txtTitle;
        private TextBox txtContent;
        private Button btnSave;
        private Button btnCancel;

        private void InitializeComponent()
        {
            txtTitle = new TextBox();
            txtContent = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            txtTitle.ForeColor = System.Drawing.Color.Gray;
            txtTitle.Location = new System.Drawing.Point(20, 20);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new System.Drawing.Size(300, 22);
            txtTitle.TabIndex = 0;
            txtTitle.Text = "Enter Title";

            txtContent.ForeColor = System.Drawing.Color.Gray;
            txtContent.Location = new System.Drawing.Point(20, 60);
            txtContent.Multiline = true;
            txtContent.Name = "txtContent";
            txtContent.Size = new System.Drawing.Size(300, 150);
            txtContent.TabIndex = 1;
            txtContent.Text = "Enter Content";


            btnSave.ForeColor = System.Drawing.Color.Green;
            btnSave.Location = new System.Drawing.Point(220, 225);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(100, 30);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += new EventHandler(BtnSave_Click);

            btnCancel.ForeColor = System.Drawing.Color.Red;
            btnCancel.Location = new System.Drawing.Point(110, 225);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(100, 30);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += new EventHandler(BtnCancel_Click);
 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(341, 296);
            Controls.Add(txtTitle);
            Controls.Add(txtContent);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "NoteForm";
            Text = "Note Form";
            ResumeLayout(false);
            PerformLayout();
        }

        private void AddEventHandlers()
        {
            txtTitle.GotFocus += (sender, e) =>
            {
                if (txtTitle.Text == "Enter Title")
                {
                    txtTitle.Text = "";
                    txtTitle.ForeColor = System.Drawing.Color.Black;
                }
            };
            txtTitle.LostFocus += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    txtTitle.Text = "Enter Title";
                    txtTitle.ForeColor = System.Drawing.Color.Gray;
                }
            };

            txtContent.GotFocus += (sender, e) =>
            {
                if (txtContent.Text == "Enter Content")
                {
                    txtContent.Text = "";
                    txtContent.ForeColor = System.Drawing.Color.Black;
                }
            };
            txtContent.LostFocus += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtContent.Text))
                {
                    txtContent.Text = "Enter Content";
                    txtContent.ForeColor = System.Drawing.Color.Gray;
                }
            };
        }
    }
}

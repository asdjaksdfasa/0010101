#nullable disable
namespace DarkEditor
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            editorTabs = new EditorTabControl();
            bottomPanel = new Panel();
            buttonRow = new FlowLayoutPanel();
            Button1 = new Button();
            Button2 = new Button();
            Button3 = new Button();
            button4 = new Button();
            bottomPanel.SuspendLayout();
            buttonRow.SuspendLayout();
            SuspendLayout();
            // 
            // editorTabs
            // 
            editorTabs.BackColor = Color.FromArgb(30, 30, 30);
            editorTabs.Dock = DockStyle.Fill;
            editorTabs.Location = new Point(0, 0);
            editorTabs.Name = "editorTabs";
            editorTabs.Size = new Size(1000, 590);
            editorTabs.TabIndex = 0;
            editorTabs.Click += editorTabs_Click;
            // 
            // bottomPanel
            // 
            bottomPanel.BackColor = Color.FromArgb(24, 24, 26);
            bottomPanel.Controls.Add(buttonRow);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 590);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Padding = new Padding(12);
            bottomPanel.Size = new Size(1000, 60);
            bottomPanel.TabIndex = 1;
            bottomPanel.Paint += BottomPanel_Paint;
            // 
            // buttonRow
            // 
            buttonRow.BackColor = Color.FromArgb(24, 24, 26);
            buttonRow.Controls.Add(Button1);
            buttonRow.Controls.Add(Button2);
            buttonRow.Controls.Add(Button3);
            buttonRow.Controls.Add(button4);
            buttonRow.Dock = DockStyle.Fill;
            buttonRow.Location = new Point(12, 12);
            buttonRow.Name = "buttonRow";
            buttonRow.Size = new Size(976, 36);
            buttonRow.TabIndex = 0;
            buttonRow.WrapContents = false;
            // 
            // Button1
            // 
            Button1.BackColor = Color.FromArgb(51, 51, 55);
            Button1.Cursor = Cursors.Hand;
            Button1.FlatAppearance.BorderColor = Color.FromArgb(62, 62, 66);
            Button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(38, 38, 42);
            Button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(66, 66, 72);
            Button1.FlatStyle = FlatStyle.Flat;
            Button1.Font = new Font("Segoe UI", 9F);
            Button1.ForeColor = Color.FromArgb(212, 212, 212);
            Button1.Location = new Point(0, 0);
            Button1.Margin = new Padding(0, 0, 10, 0);
            Button1.Name = "Button1";
            Button1.Size = new Size(130, 36);
            Button1.TabIndex = 0;
            Button1.Text = "Inject";
            Button1.UseVisualStyleBackColor = false;
            Button1.Click += Button1_Click;
            // 
            // Button2
            // 
            Button2.BackColor = Color.FromArgb(51, 51, 55);
            Button2.Cursor = Cursors.Hand;
            Button2.FlatAppearance.BorderColor = Color.FromArgb(62, 62, 66);
            Button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(38, 38, 42);
            Button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(66, 66, 72);
            Button2.FlatStyle = FlatStyle.Flat;
            Button2.Font = new Font("Segoe UI", 9F);
            Button2.ForeColor = Color.FromArgb(212, 212, 212);
            Button2.Location = new Point(140, 0);
            Button2.Margin = new Padding(0, 0, 10, 0);
            Button2.Name = "Button2";
            Button2.Size = new Size(130, 36);
            Button2.TabIndex = 1;
            Button2.Text = "Execute";
            Button2.UseVisualStyleBackColor = false;
            Button2.Click += Button2_Click;
            // 
            // Button3
            // 
            Button3.BackColor = Color.FromArgb(51, 51, 55);
            Button3.Cursor = Cursors.Hand;
            Button3.FlatAppearance.BorderColor = Color.FromArgb(62, 62, 66);
            Button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(38, 38, 42);
            Button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(66, 66, 72);
            Button3.FlatStyle = FlatStyle.Flat;
            Button3.Font = new Font("Segoe UI", 9F);
            Button3.ForeColor = Color.FromArgb(212, 212, 212);
            Button3.Location = new Point(280, 0);
            Button3.Margin = new Padding(0, 0, 10, 0);
            Button3.Name = "Button3";
            Button3.Size = new Size(130, 36);
            Button3.TabIndex = 2;
            Button3.Text = "Clear";
            Button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(51, 51, 55);
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderColor = Color.FromArgb(62, 62, 66);
            button4.FlatAppearance.MouseDownBackColor = Color.FromArgb(38, 38, 42);
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(66, 66, 72);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 9F);
            button4.ForeColor = Color.FromArgb(212, 212, 212);
            button4.Location = new Point(420, 0);
            button4.Margin = new Padding(0, 0, 10, 0);
            button4.Name = "button4";
            button4.Size = new Size(130, 36);
            button4.TabIndex = 3;
            button4.Text = "Kill Roblox";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 24, 26);
            ClientSize = new Size(1000, 650);
            Controls.Add(editorTabs);
            Controls.Add(bottomPanel);
            ForeColor = Color.FromArgb(212, 212, 212);
            MinimumSize = new Size(640, 400);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Editor";
            bottomPanel.ResumeLayout(false);
            buttonRow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private EditorTabControl editorTabs;
        private System.Windows.Forms.Panel bottomPanel;
        private System.Windows.Forms.FlowLayoutPanel buttonRow;
        private System.Windows.Forms.Button Button1;
        private System.Windows.Forms.Button Button2;
        private System.Windows.Forms.Button Button3;
        private Button button4;
    }
}

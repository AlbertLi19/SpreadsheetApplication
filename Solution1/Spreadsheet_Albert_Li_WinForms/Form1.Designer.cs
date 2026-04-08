namespace Spreadsheet_Albert_Li_WinForms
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
            dataGridView1 = new DataGridView();
            ChangeColor = new Button();
            colorDialog1 = new ColorDialog();
            button2 = new Button();
            Redo = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(2, 48);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1383, 760);
            dataGridView1.TabIndex = 0;
            // 
            // ChangeColor
            // 
            ChangeColor.Location = new Point(2, 2);
            ChangeColor.Name = "ChangeColor";
            ChangeColor.Size = new Size(211, 40);
            ChangeColor.TabIndex = 1;
            ChangeColor.Text = "Change Color";
            ChangeColor.UseVisualStyleBackColor = true;
            ChangeColor.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(219, 2);
            button2.Name = "button2";
            button2.Size = new Size(115, 40);
            button2.TabIndex = 2;
            button2.Text = "Undo";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Redo
            // 
            Redo.Location = new Point(366, 10);
            Redo.Name = "Redo";
            Redo.Size = new Size(105, 35);
            Redo.TabIndex = 3;
            Redo.Text = "Redo";
            Redo.UseVisualStyleBackColor = true;
            Redo.Click += Redo_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1385, 809);
            Controls.Add(Redo);
            Controls.Add(button2);
            Controls.Add(ChangeColor);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button ChangeColor;
        private ColorDialog colorDialog1;
        private Button button2;
        private Button Redo;
    }
}

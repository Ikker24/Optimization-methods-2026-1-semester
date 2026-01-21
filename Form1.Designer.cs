
namespace Ship
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnCalculate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnCalculate = new Button();
            dataGridView1 = new DataGridView();
            numericUpDown1 = new NumericUpDown();
            tableLayoutPanel1 = new TableLayoutPanel();
            progressBar1 = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(3, 3);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(260, 40);
            btnCalculate.TabIndex = 0;
            btnCalculate.Text = "Рассчитать оптимальную загрузку";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 83);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(885, 487);
            dataGridView1.TabIndex = 1;
           // dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(894, 3);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(150, 27);
            numericUpDown1.TabIndex = 2;
           // numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 73.05864F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26.9413624F));
            tableLayoutPanel1.Controls.Add(dataGridView1, 0, 1);
            tableLayoutPanel1.Controls.Add(btnCalculate, 0, 0);
            tableLayoutPanel1.Controls.Add(progressBar1, 1, 1);
            tableLayoutPanel1.Controls.Add(numericUpDown1, 1, 0);
            tableLayoutPanel1.Location = new Point(0, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.1263943F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 85.8736038F));
            tableLayoutPanel1.Size = new Size(1220, 573);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(894, 83);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(323, 29);
            progressBar1.TabIndex = 3;
            // 
            // Form1
            // 
            ClientSize = new Size(1219, 584);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Оптимизация загрузки лихтеровоза";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }


        private DataGridView dataGridView1;
        private NumericUpDown numericUpDown1;
        private TableLayoutPanel tableLayoutPanel1;
        private ProgressBar progressBar1;
    }
}

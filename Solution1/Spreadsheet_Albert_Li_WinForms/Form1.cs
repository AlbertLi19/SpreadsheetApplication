using SpreadsheetEngine;

namespace Spreadsheet_Albert_Li_WinForms
{
    public partial class Form1 : Form
    {
        public Spreadsheet spreadsheet;

        public Form1()
        {
            InitializeComponent();

            spreadsheet = new Spreadsheet(50, 26);
            InitializeDataGrid();
            spreadsheet.PropertyChanged += EventHandler;
            dataGridView1.CellBeginEdit += dataGridView1_CellBeginEdit;
            dataGridView1.CellEndEdit += dataGridView1_CellEndEdit;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void InitializeDataGrid()
        {
            // Set the number of columns and rows
            dataGridView1.ColumnCount = 26;
            dataGridView1.RowCount = 50;
            // Set column headers (A, B, C, ...)
            for (int i = 0; i < dataGridView1.ColumnCount; i++)
            {
                dataGridView1.Columns[i].HeaderText = ((char)('A' + i)).ToString();
            }
            // Optionally, set row headers (1, 2, 3, ...)
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                dataGridView1.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                for (int j = 0; j < dataGridView1.ColumnCount; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = spreadsheet.GetCell(i, j).Value;
                }
            }
        }

        // sender is cell
        private void EventHandler(object sender, EventArgs e)
        {
            if (sender is Cell)
            {
                dataGridView1.Rows[((Cell)sender).RowIndex].Cells[((Cell)sender).ColumnIndex].Value = ((Cell)sender).Value;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            for (int i = 0; i < 50; i++)
            {
                int row = rand.Next(0, 50);
                int column = rand.Next(0, 26);
                this.spreadsheet.GetCell(row, column).Text = "Hello World!";
            }

            for (int i = 0; i < 50; i++)
            {
                this.spreadsheet.GetCell(i, 1).Text = (i + 1).ToString();
            }

            for (int i = 0; i < 50; i++)
            {
                this.spreadsheet.GetCell(i, 0).Text = "=B" + (i + 1).ToString() + "*2";
            }
        }

        private void dataGridView1_CellBeginEdit(object sender,
    DataGridViewCellCancelEventArgs e)
        {
            dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = this.spreadsheet.GetCell(e.RowIndex, e.ColumnIndex).Text;
        }

        private void dataGridView1_CellEndEdit(object sender,
            DataGridViewCellEventArgs e)
        {
            this.spreadsheet.GetCell(e.RowIndex, e.ColumnIndex).Text = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
            //dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = this.spreadsheet.GetCell(e.RowIndex, e.ColumnIndex).Text;
        }
    }
}
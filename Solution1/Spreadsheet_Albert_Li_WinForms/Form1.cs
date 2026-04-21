// <copyright file="Form1.cs" company="Albert Li 11871844">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Spreadsheet_Albert_Li_WinForms
{
    using SpreadsheetEngine;
    using static System.Net.Mime.MediaTypeNames;

    /// <summary>
    /// Represents the main form for the spreadsheet application, providing a user interface for viewing and editing
    /// spreadsheet data.
    /// </summary>
    /// <remarks>This form initializes and manages the spreadsheet model and synchronizes its state with a
    /// DataGridView control. It handles user interactions such as editing cell values and updates the display in
    /// response to changes in the underlying spreadsheet data. The form is intended to be used as the primary window of
    /// the application.</remarks>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Represents the spreadsheet associated with this instance.
        /// </summary>
        private Spreadsheet spreadsheet;

        private bool isLoading = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="Form1"/> class and sets up the spreadsheet and data grid event handlers.
        /// </summary>
        /// <remarks>This constructor configures the form's components, creates a spreadsheet with 50 rows
        /// and 26 columns, and attaches event handlers for property changes and cell editing events. This ensures the
        /// form is ready for user interaction upon creation.</remarks>
        public Form1()
        {
            this.InitializeComponent();

            this.spreadsheet = new Spreadsheet(50, 26);
            this.InitializeDataGrid();
            this.spreadsheet.PropertyChanged += this.EventHandler;
            this.dataGridView1.CellBeginEdit += this.CellBeginEdit;
            this.dataGridView1.CellEndEdit += this.CellEndEdit;
            this.Undo.Enabled = false;
            this.Redo.Enabled = false;
        }

        /// <summary>
        /// Handles the event that occurs when the form is loaded.
        /// </summary>
        /// <param name="sender">The source of the event, typically the form being loaded.</param>
        /// <param name="e">An EventArgs object that contains the event data.</param>
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// Initializes the data grid with predefined columns, rows, and headers, and populates it with values from the
        /// spreadsheet.
        /// </summary>
        /// <remarks>This method configures the data grid to display a spreadsheet-like layout, setting
        /// column headers to letters (A–Z) and row headers to numbers (1–50). It also fills each cell with the
        /// corresponding value from the underlying spreadsheet data source. Call this method to reset or refresh the
        /// grid's structure and content.</remarks>
        private void InitializeDataGrid()
        {
            this.dataGridView1.ColumnCount = 26;
            this.dataGridView1.RowCount = 50;
            for (int i = 0; i < this.dataGridView1.ColumnCount; i++)
            {
                this.dataGridView1.Columns[i].HeaderText = ((char)('A' + i)).ToString();
            }

            for (int i = 0; i < this.dataGridView1.RowCount; i++)
            {
                this.dataGridView1.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }

            for (int i = 0; i < this.dataGridView1.RowCount; i++)
            {
                for (int j = 0; j < this.dataGridView1.ColumnCount; j++)
                {
                    this.dataGridView1.Rows[i].Cells[j].Value = this.spreadsheet.GetCell(i, j).Value;
                }
            }
        }

        /// <summary>
        /// Handles cell-related events and updates the corresponding cell value in the data grid view.
        /// </summary>
        /// <remarks>This handler updates the value of a cell in the data grid view when the event is
        /// raised by a Cell instance. If the sender is not a Cell, the method performs no action.</remarks>
        /// <param name="sender">The source of the event. Must be a Cell instance to update the data grid view.</param>
        /// <param name="e">An EventArgs object that contains the event data.</param>
        private void EventHandler(object sender, EventArgs e)
        {
            if (this.isLoading)
            {
                return;
            }

            var originalCell = this.dataGridView1.Rows[((Cell)sender).RowIndex].Cells[((Cell)sender).ColumnIndex];
            this.dataGridView1.CurrentCell = originalCell;
            this.dataGridView1.Rows[((Cell)sender).RowIndex].Cells[((Cell)sender).ColumnIndex].Value = string.Empty;
            this.dataGridView1.Rows[((Cell)sender).RowIndex].Cells[((Cell)sender).ColumnIndex].Value = ((Cell)sender).Value;
            this.dataGridView1.Rows[((Cell)sender).RowIndex].Cells[((Cell)sender).ColumnIndex].Style.BackColor = System.Drawing.Color.FromArgb((int)((Cell)sender).BGColor);
            this.dataGridView1.UpdateCellValue(((Cell)sender).ColumnIndex, ((Cell)sender).RowIndex);
            this.dataGridView1.InvalidateCell(originalCell);
        }

        /// <summary>
        /// Handles the event that occurs when a cell enters edit mode in the DataGridView.
        /// </summary>
        /// <remarks>This method synchronizes the cell's display value with the underlying spreadsheet
        /// data when editing begins.</remarks>
        /// <param name="sender">The source of the event, typically the DataGridView control.</param>
        /// <param name="e">A DataGridViewCellCancelEventArgs that contains the event data, including the row and column indexes of the
        /// cell being edited.</param>
        private void CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            this.dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = this.spreadsheet.GetCell(e.RowIndex, e.ColumnIndex).Text;
            this.dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = System.Drawing.Color.FromArgb(Color.White.ToArgb());
        }

        /// <summary>
        /// Handles the completion of cell editing in the data grid and updates the corresponding cell in the
        /// spreadsheet model.
        /// </summary>
        /// <remarks>This method should be attached to the CellEndEdit event of a DataGridView to
        /// synchronize user edits with the underlying spreadsheet data model.</remarks>
        /// <param name="sender">The source of the event, typically the data grid view control.</param>
        /// <param name="e">A DataGridViewCellEventArgs that contains the row and column indexes of the edited cell.</param>
        private void CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var newText = this.dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
            var command = new ChangeCellTextCommand(this.spreadsheet.GetCell(e.RowIndex, e.ColumnIndex), newText);
            this.dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = System.Drawing.Color.FromArgb((int)this.spreadsheet.GetCell(e.RowIndex, e.ColumnIndex).BGColor);
            this.spreadsheet.CommandManager.Execute(command);
            this.UpdateUndoRedo();
            this.dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = this.spreadsheet.GetCell(e.RowIndex, e.ColumnIndex).Value;
        }

        // Change Color of selected cells
        private void ChangeColor_Click(object sender, EventArgs e)
        {
            int selectedCellCount = this.dataGridView1.GetCellCount(DataGridViewElementStates.Selected);
            if (selectedCellCount > 0)
            {
                ColorDialog dialog = new ColorDialog();
                dialog.AllowFullOpen = false;
                dialog.ShowHelp = true;
                if (this.colorDialog1.ShowDialog() == DialogResult.OK)
                {
                    var selectedCells = this.dataGridView1.SelectedCells;
                    var commands = new List<ICommand>();
                    for (int i = 0; i < selectedCellCount; i++)
                    {
                        int row = selectedCells[i].RowIndex;
                        int column = selectedCells[i].ColumnIndex;
                        var cell = this.spreadsheet.GetCell(row, column);
                        var changeColorCommand = new ChangeCellColorCommand(cell, (uint)this.colorDialog1.Color.ToArgb());
                        commands.Add(changeColorCommand);
                    }

                    var compositeCommand = new CompositeCommand(commands);
                    this.spreadsheet.CommandManager.Execute(compositeCommand);
                    this.UpdateUndoRedo();
                }
            }
        }

        // Undo button.
        private void Undo_Click(object sender, EventArgs e)
        {
            this.spreadsheet.CommandManager.Undo();
            this.UpdateUndoRedo();
        }

        // Helper method to update the enabled state of the Undo and Redo buttons based on the current state of the command manager.
        private void UpdateUndoRedo()
        {
            this.Undo.Enabled = this.spreadsheet.CommandManager.CanUndo;
            this.Redo.Enabled = this.spreadsheet.CommandManager.CanRedo;
        }

        /// <summary>
        /// Redo button click event handler that re-applies the most recently undone command in the spreadsheet's command manager
        /// and updates the enabled state of the Undo and Redo buttons accordingly.
        /// </summary>
        /// <param name="sender">The source of the event, typically the redo button.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        private void Redo_Click(object sender, EventArgs e)
        {
            this.spreadsheet.CommandManager.Redo();
            this.UpdateUndoRedo();
        }

        /// <summary>
        /// Saves the current state of the spreadsheet to a file selected by the user through a SaveFileDialog,
        /// allowing the user to specify the location and name of the file. The spreadsheet data is written to
        /// the file in a format defined by the Save method of the Spreadsheet class. If the user cancels the save operation, no action is taken.
        /// This method should be attached to a button or menu item for saving functionality in the user interface.
        /// </summary>
        /// <param name="sender">The source of the event, typically the save button.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        private void Save_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                var stream = File.OpenWrite(saveFileDialog.FileName);
                this.spreadsheet.Save(stream);
                stream.Close();
            }
        }

        /// <summary>
        /// Loads a spreadsheet from a file selected by the user through an OpenFileDialog, allowing the user to choose a file
        /// containing spreadsheet data. The method reads the data from the selected file and populates the spreadsheet model accordingly.
        /// After loading, it refreshes the data grid view to reflect the newly loaded data. If an error occurs during loading (e.g., file format issues),
        /// an error message is displayed to the user.
        /// This method should be attached to a button or menu item for loading functionality in the user interface.
        /// </summary>
        /// <param name="sender">The source of the event, typically the load button.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        private void Load_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var stream = File.OpenRead(openFileDialog.FileName);
                    this.isLoading = true;
                    this.spreadsheet.Load(stream);
                    this.isLoading = false;
                    this.RefreshGrid();
                    stream.Close();
                    // this.RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        
        /// <summary>
        /// Refreshes the data grid view to reflect the current state of the spreadsheet model.
        /// This method iterates through all cells in the data grid view and updates their values and background colors.
        /// </summary>
        private void RefreshGrid()
        {
            for (int i = 0; i < this.dataGridView1.Rows.Count; i++)
            {
                for (int j = 0; j < this.dataGridView1.Columns.Count; j++)
                {
                    this.dataGridView1.Rows[i].Cells[j].Value = this.spreadsheet.GetCell(i, j).Value;
                    this.dataGridView1.Rows[i].Cells[j].Style.BackColor = System.Drawing.Color.FromArgb((int)this.spreadsheet.GetCell(i, j).BGColor);
                }
            }
        }
        
    }
}
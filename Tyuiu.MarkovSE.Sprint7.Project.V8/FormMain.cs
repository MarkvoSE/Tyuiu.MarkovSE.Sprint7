using Tyuiu.MarkovSE.Sprint7.Project.V8.Lib;

namespace Tyuiu.MarkovSE.Sprint7.Project.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogProject_MSE.Filter = "Значения, разделенные запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialogInfo_MSE.Filter = "Значения, разделенные запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";

        }
        //Общая функция поиска
        public void Search(DataGridView dataGrid, string searchValue, int searchableValue)
        {
            dataGrid.ClearSelection();
            foreach (DataGridViewRow row in dataGrid.Rows)
            {
                if (row.Cells[searchableValue].Value.ToString().ToUpper() == searchValue)
                {
                    dataGrid.FirstDisplayedScrollingRowIndex = row.Index;

                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        cell.Selected = true;
                    }
                }
            }
        }
        //Общее сокрытие рядов
        public void InvisibleRowsByColors(DataGridView dataGrid, Color color, bool rowVisibility)
        {
            foreach (DataGridViewRow row in dataGrid.Rows)
            {
                if (row.Cells[0].Style.BackColor == color)
                {
                    row.Visible = rowVisibility;
                }
            }
        }
        DataService ds = new DataService();
        public string? openFilePath;
        public bool fileOpened = false;
        AutoCompleteStringCollection driverNumComplete = new AutoCompleteStringCollection();
        AutoCompleteStringCollection autoNumComplete = new AutoCompleteStringCollection();

        //Содержит прошлые значения ячеек(до редактирования)
        public int cellInt = 0;
        public string? cellString = String.Empty;
        private void infoToolStripMenuItem_MSE_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void exitToolStripMenuItem_MSE_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void statsToolStripMenuItem_MSE_Click(object sender, EventArgs e)
        {
            FormStatistics formStatistics = new FormStatistics(dataGridViewChanged_MSE);
            formStatistics.ShowDialog();
        }

        private void guideToolStripMenuItem_MSE_Click(object sender, EventArgs e)
        {
            FormGuide formGuide = new FormGuide();
            formGuide.ShowDialog();
        }

        //Загрузка файла в таблицы, активация кнопок
        private void buttonLoad_MSE_Click(object sender, EventArgs e)
        {
            try
            {
                this.openFileDialogProject_MSE.ShowDialog();
                openFilePath = openFileDialogProject_MSE.FileName;
                List<string[]> gridInfo = ds.LoadDataFromFile(openFilePath);
                this.dataGridViewAuto_MSE.Rows.Clear();
                this.dataGridViewAuto_MSE.RowCount = gridInfo.Count;
                this.dataGridViewChanged_MSE.Rows.Clear();
                this.dataGridViewChanged_MSE.RowCount = gridInfo.Count;
                this.dataGridViewAuto_MSE.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                this.dataGridViewChanged_MSE.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                for (int i = 0; i < gridInfo.Count; i++)
                {
                    for (int j = 0; j < gridInfo[0].Length; j++)
                    {
                        if (j == 0 || j > 4)
                        {
                            this.dataGridViewAuto_MSE.Rows[i].Cells[j].Value = Convert.ToInt32(gridInfo[i][j]);
                            this.dataGridViewChanged_MSE.Rows[i].Cells[j].Value = Convert.ToInt32(gridInfo[i][j]);
                            //Для забивания типов данных столбцов(Понадобится больше)
                            this.dataGridViewAuto_MSE.Columns[j].ValueType = typeof(int);
                            this.dataGridViewChanged_MSE.Columns[j].ValueType = typeof(int);

                        }
                        else
                        {
                            this.dataGridViewAuto_MSE.Rows[i].Cells[j].Value = gridInfo[i][j].ToString().ToUpper();
                            this.dataGridViewChanged_MSE.Rows[i].Cells[j].Value = gridInfo[i][j].ToString().ToUpper();
                            this.dataGridViewAuto_MSE.Columns[j].ValueType = typeof(string);
                            this.dataGridViewChanged_MSE.Columns[j].ValueType = typeof(string);
                        }
                    }
                }

                for (int i = 0; i < dataGridViewAuto_MSE.RowCount; i++)
                {
                    driverNumComplete.Add(this.dataGridViewAuto_MSE.Rows[i].Cells[0].Value.ToString());
                    autoNumComplete.Add(this.dataGridViewAuto_MSE.Rows[i].Cells[1].Value.ToString());
                }
                this.textBoxSearchDriverNum_MSE.AutoCompleteCustomSource = driverNumComplete;
                this.textBoxSearchDriverNum_MSE.AutoCompleteMode = AutoCompleteMode.Suggest;
                this.textBoxSearchDriverNum_MSE.AutoCompleteSource = AutoCompleteSource.CustomSource;
                this.textBoxAutoNumSearch_MSE.AutoCompleteCustomSource = autoNumComplete;
                this.textBoxAutoNumSearch_MSE.AutoCompleteMode = AutoCompleteMode.Suggest;
                this.textBoxAutoNumSearch_MSE.AutoCompleteSource = AutoCompleteSource.CustomSource;
                fileOpened = true;
                this.buttonSave_MSE.Enabled = true;
                this.statsToolStripMenuItem_MSE.Enabled = true;
                this.tabControlSearch_MSE.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Выберите файл", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        //Поиск в зависимости от выбранной таблицы
        private void buttonSearchDriverNum_MSE_Click(object sender, EventArgs e)
        {
            //if (this.dataGridViewChanged_MSE.Rows[0].Cells[1].ValueType == typeof(string))
            //{
            //    MessageBox.Show("Это ???");
            //}
            this.textBoxAutoNumSearch_MSE.AutoCompleteMode = AutoCompleteMode.Suggest;
            string searchValue = this.textBoxSearchDriverNum_MSE.Text;
            try
            {
                switch (this.tabControlData_MSE
                    .SelectedIndex)
                {
                    case 0:
                        Search(this.dataGridViewAuto_MSE, searchValue, 0);
                        break;
                    case 1:
                        Search(this.dataGridViewChanged_MSE, searchValue, 0);
                        break;
                }
            }
            catch
            {
                MessageBox.Show("Данный ряд скрыт", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSearchAutoNum_MSE_Click(object sender, EventArgs e)
        {
            string searchValue = this.textBoxAutoNumSearch_MSE.Text;
            try
            {
                switch (this.tabControlData_MSE
                    .SelectedIndex)
                {
                    case 0:
                        Search(this.dataGridViewAuto_MSE, searchValue, 1);
                        break;
                    case 1:
                        Search(this.dataGridViewChanged_MSE, searchValue, 1);
                        break;
                }
            }
            catch
            {
                MessageBox.Show("Данный ряд скрыт", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //Сохранение файла(без помеченных строк)
        private void buttonSave_MSE_Click(object sender, EventArgs e)
        {
            this.saveFileDialogInfo_MSE.FileName = "OutPutAuto.csv";
            this.saveFileDialogInfo_MSE.InitialDirectory = @"C:\DataSprint7";

            string path = @$"C:\DataSprint7\{saveFileDialogInfo_MSE.FileName}";
            if (File.Exists(path)) { File.Delete(path); }

            int row = this.dataGridViewChanged_MSE.RowCount;
            int column = this.dataGridViewChanged_MSE.ColumnCount;
            string str = "";
            if (this.saveFileDialogInfo_MSE.ShowDialog() == DialogResult.OK)
            {
                for (int i = 0; i < row; i++)
                {
                    for (int j = 0; j < column; j++)
                    {
                        if (this.dataGridViewChanged_MSE.Rows[i].Cells[j].Style.BackColor == Color.OrangeRed) break;

                        if (j == column - 1)
                        {
                            str += this.dataGridViewChanged_MSE.Rows[i].Cells[j].Value.ToString();
                        }
                        else
                        {
                            str += this.dataGridViewChanged_MSE.Rows[i].Cells[j].Value.ToString() + ";";
                        }
                    }
                    if (i == row - 1)
                    {
                        File.AppendAllText(path, str);
                    }
                    else
                    {
                        File.AppendAllText(path, str + Environment.NewLine);
                    }
                    str = "";
                }
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            //Задание максимальной длины элементов в столбцах
            ((DataGridViewTextBoxColumn)dataGridViewChanged_MSE.Columns[1]).MaxInputLength = 6;
            ((DataGridViewTextBoxColumn)dataGridViewChanged_MSE.Columns[2]).MaxInputLength = 20;
            ((DataGridViewTextBoxColumn)dataGridViewChanged_MSE.Columns[3]).MaxInputLength = 30;
            ((DataGridViewTextBoxColumn)dataGridViewChanged_MSE.Columns[4]).MaxInputLength = 30;
            ((DataGridViewTextBoxColumn)dataGridViewChanged_MSE.Columns[5]).MaxInputLength = 5;
            ((DataGridViewTextBoxColumn)dataGridViewChanged_MSE.Columns[6]).MaxInputLength = 5;
            ((DataGridViewTextBoxColumn)dataGridViewChanged_MSE.Columns[7]).MaxInputLength = 5;



            this.BeginInvoke(new Action(() =>
            {
                buttonLoad_MSE.Focus();
            }));
        }
        //Проверяет значение с тем, что было раньше и не отмечает ячейку если они сходятся
        //Также проверяет, чтобы ячейки не были пустыми
        private void dataGridViewChanged_MSE_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            bool isInt = cellInt != 0;
            bool isString = !isInt;
            try
            {
                if (!String.IsNullOrEmpty(this.dataGridViewChanged_MSE.CurrentCell.Value.ToString()) && !Convert.IsDBNull(this.dataGridViewChanged_MSE.CurrentCell.Value) && this.dataGridViewChanged_MSE.CurrentCell.Style.BackColor != Color.Aqua)
                {
                    if ((isInt && Convert.ToInt32(this.dataGridViewChanged_MSE.CurrentCell.Value) != cellInt) || (isString && this.dataGridViewChanged_MSE.CurrentCell.Value.ToString() != cellString))
                    {
                        this.dataGridViewChanged_MSE.CurrentCell.Style.BackColor = Color.Green;
                        if (e.ColumnIndex == 0)
                        {
                            driverNumComplete.Remove(cellInt.ToString());
                            driverNumComplete.Add(this.dataGridViewChanged_MSE.CurrentCell.Value.ToString());
                        }
                        if (e.ColumnIndex == 1)
                        {
                            autoNumComplete.Remove(cellString);
                            autoNumComplete.Add(this.dataGridViewChanged_MSE.CurrentCell.Value.ToString());
                        }
                    }
                }

            }
            catch (NullReferenceException)
            {
                this.dataGridViewChanged_MSE.CurrentCell.Value = cellString;
                cellString = string.Empty;
            }
            finally
            {
                if (Convert.IsDBNull(this.dataGridViewChanged_MSE.CurrentCell.Value))
                {
                    if (cellInt != 0)
                    {
                        this.dataGridViewChanged_MSE.CurrentCell.Value = cellInt;
                        cellInt = 0;
                    }
                }
            }

        }



        private void NumInput(object? sender, KeyPressEventArgs e)
        {
            if (!((e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == 8))
            {
                e.Handled = true;
            }
        }

        private void StringInput(object? sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar == '-' || (e.KeyChar >= 'A' && e.KeyChar <= 'Z') || (e.KeyChar >= 'a' && e.KeyChar <= 'z') || (e.KeyChar >= 'А' && e.KeyChar <= 'Я') || (e.KeyChar >= 'а' && e.KeyChar <= 'я') || e.KeyChar == 8))
            {
                e.Handled = true;
            }
        }

        //Ограничение на ввод некоторых символов в зависимости от типа ячейки
        private void dataGridViewChanged_MSE_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            bool isCellString = (this.dataGridViewChanged_MSE.CurrentCell.ValueType == typeof(string));
            bool isAutoNum = (this.dataGridViewChanged_MSE.CurrentCell.ColumnIndex == 1);
            if (e.Control is DataGridViewTextBoxEditingControl textBoxEditingControl)
            {
                textBoxEditingControl.KeyPress -= NumInput;
                textBoxEditingControl.KeyPress -= StringInput;
                if (isCellString && !isAutoNum)
                {
                    textBoxEditingControl.KeyPress += StringInput;
                }
                else if (!isCellString && !isAutoNum)
                {
                    textBoxEditingControl.KeyPress += NumInput;
                }

            }
        }
        //Выключение кнопок при переходе на первую таблмцу
        private void tabControlData_MSE_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.tabControlData_MSE.SelectedIndex == 1 && fileOpened)
            {
                this.buttonAdd_MSE.Enabled = true;
                this.buttonRemove_MSE.Enabled = true;

            }
            else
            {
                this.buttonAdd_MSE.Enabled = false;
                this.buttonRemove_MSE.Enabled = false;
                this.buttonMarkDelete_MSE.Enabled = false;
                this.buttonMarkDelete_MSE.Visible = false;
                this.buttonUnMarkDelete_MSE.Enabled = false;
                this.buttonUnMarkDelete_MSE.Visible = false;
                this.buttonTrueDelete_MSE.Enabled = false;
                this.buttonTrueDelete_MSE.Visible = false;
                this.dataGridViewChanged_MSE.SelectionMode = DataGridViewSelectionMode.CellSelect;
            }
        }
        #region ToolTipChange
        private void buttonTrueDelete_MSE_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_MSE.ToolTipTitle = "Удалить";
            toolTipInfo_MSE.ToolTipIcon = ToolTipIcon.Info;
        }
        private void buttonAdd_MSE_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_MSE.ToolTipTitle = "Добавить";
            toolTipInfo_MSE.ToolTipIcon = ToolTipIcon.Info;
        }

        private void buttonSave_MSE_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_MSE.ToolTipTitle = "Сохранить";
            toolTipInfo_MSE.ToolTipIcon = ToolTipIcon.Info;
        }
        private void buttonLoad_MSE_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_MSE.ToolTipTitle = "Загрузить";
            toolTipInfo_MSE.ToolTipIcon = ToolTipIcon.Info;

        }
        private void buttonRemove_MSE_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_MSE.ToolTipTitle = "Удалить";
            toolTipInfo_MSE.ToolTipIcon = ToolTipIcon.Info;
        }
        private void buttonSearchDriverNum_MSE_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_MSE.ToolTipTitle = "Поиск";
            toolTipInfo_MSE.ToolTipIcon = ToolTipIcon.Info;
        }
        private void buttonSearchAutoNum_MSE_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_MSE.ToolTipTitle = "Поиск";
            toolTipInfo_MSE.ToolTipIcon = ToolTipIcon.Info;
        }

        private void buttonMarkDelete_MSE_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_MSE.ToolTipTitle = "Удалить";
            toolTipInfo_MSE.ToolTipIcon = ToolTipIcon.Info;
        }

        private void buttonUnMarkDelete_MSE_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_MSE.ToolTipTitle = "Убрать из удаленных";
            toolTipInfo_MSE.ToolTipIcon = ToolTipIcon.Info;
        }
        #endregion


        private void buttonRemove_MSE_Click(object sender, EventArgs e)
        {
            if (this.dataGridViewChanged_MSE.SelectionMode == DataGridViewSelectionMode.FullRowSelect)
            {
                this.dataGridViewChanged_MSE.SelectionMode = DataGridViewSelectionMode.CellSelect;
                this.buttonMarkDelete_MSE.Enabled = false;
                this.buttonMarkDelete_MSE.Visible = false;
                this.buttonUnMarkDelete_MSE.Enabled = false;
                this.buttonUnMarkDelete_MSE.Visible = false;
                this.buttonTrueDelete_MSE.Enabled = false;
                this.buttonTrueDelete_MSE.Visible = false;
            }
            else
            {
                this.dataGridViewChanged_MSE.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.buttonMarkDelete_MSE.Enabled = true;
                this.buttonMarkDelete_MSE.Visible = true;
                this.buttonUnMarkDelete_MSE.Enabled = true;
                this.buttonUnMarkDelete_MSE.Visible = true;
                this.buttonTrueDelete_MSE.Enabled = true;
                this.buttonTrueDelete_MSE.Visible = true;
            }


        }
        //Покраска выделенных ячеек на удаление
        private void buttonMarkDelete_MSE_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in this.dataGridViewChanged_MSE.SelectedRows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = Color.OrangeRed;
                }
            }
        }
        //Убирание покраски удаления
        private void buttonUnMarkDelete_MSE_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in this.dataGridViewChanged_MSE.SelectedRows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Style.BackColor == Color.OrangeRed)
                    {
                        cell.Style.BackColor = Color.FromKnownColor(KnownColor.ControlLightLight);
                    }
                }
            }
        }
        //Сохраняет предыдущие значения
        private void dataGridViewChanged_MSE_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            cellInt = this.dataGridViewChanged_MSE.CurrentCell.ValueType == typeof(int) ? Convert.ToInt32(this.dataGridViewChanged_MSE.CurrentCell.Value) : 0;
            cellString = this.dataGridViewChanged_MSE.CurrentCell.ValueType == typeof(string) ? this.dataGridViewChanged_MSE.CurrentCell.Value.ToString() : String.Empty;
        }
        //Покраска новых строк
        private void buttonAdd_MSE_Click(object sender, EventArgs e)
        {
            this.dataGridViewChanged_MSE.Rows.Add(0, "######", "НЕИЗВЕСТНО", "НЕИЗВЕСТНО", "НЕИЗВЕСТНО", 0, 0, 0);
            foreach (DataGridViewCell cell in this.dataGridViewChanged_MSE.Rows[^1].Cells)
            {
                cell.Style.BackColor = Color.Aqua;
            }
        }
        //Фильтры
        private void redRowsToolStripMenuItem_MSE_Click(object sender, EventArgs e)
        {

            if (!this.redRowsToolStripMenuItem_MSE.Checked)
            {
                this.redRowsToolStripMenuItem_MSE.Checked = true;
                InvisibleRowsByColors(this.dataGridViewChanged_MSE, Color.OrangeRed, true);
            }
            else
            {
                this.redRowsToolStripMenuItem_MSE.Checked = false;
                InvisibleRowsByColors(this.dataGridViewChanged_MSE, Color.OrangeRed, false);
            }
        }

        private void aquaRowsToolStripMenuItem_MSE_Click(object sender, EventArgs e)
        {
            if (!this.aquaRowsToolStripMenuItem_MSE.Checked)
            {
                this.aquaRowsToolStripMenuItem_MSE.Checked = true;
                InvisibleRowsByColors(this.dataGridViewChanged_MSE, Color.Aqua, true);
            }
            else
            {
                this.aquaRowsToolStripMenuItem_MSE.Checked = false;
                InvisibleRowsByColors(this.dataGridViewChanged_MSE, Color.Aqua, false);
            }
        }

        private void filterToolStripMenuItem_MSE_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in this.dataGridViewChanged_MSE.Rows)
            {
                if (row.Cells[0].Style.BackColor == Color.OrangeRed)
                {
                    this.redRowsToolStripMenuItem_MSE.Enabled = true;
                }
                if (row.Cells[0].Style.BackColor == Color.Aqua)
                {
                    this.aquaRowsToolStripMenuItem_MSE.Enabled = true;
                }
            }
        }
        //Окончательное удаление строк(и)
        private void buttonTrueDelete_MSE_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show("Вы ДЕЙСТВИТЕЛЬНО уверены, что хотите удалить данный ряд? Это действие необратимо.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                foreach (DataGridViewRow row in dataGridViewChanged_MSE.SelectedRows)
                {
                    this.dataGridViewChanged_MSE.Rows.RemoveAt(row.Index);
                }
            }
        }
    }
}
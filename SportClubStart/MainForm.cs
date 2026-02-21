using System;
using System.Data;
using System.Windows.Forms;
using SportClubStart.Data;

namespace SportClubStart
{
    // Главное окно
    public partial class MainForm : Form
    {
        // Работа с БД
        private readonly SportClubDatabase _db;

        // Создание
        public MainForm() : this(new SportClubDatabase())
        {
        }

        // Инициализация
        public MainForm(SportClubDatabase db)
        {
            InitializeComponent();

            // Заголовки
            btnChildActivity.Text = "Активность детей";
            Text = "Спортклуб (отчёты)";

            // База
            _db = db;
            _db.EnsureDatabase();

            // Период по умолчанию
            dtpStart.Value = DateTime.Now.AddMonths(-1);
            dtpEnd.Value = DateTime.Now;
        }

        // Прогульщики
        private void btnTruants_Click(object sender, EventArgs e)
        {
            DataTable table = _db.GetTruantsReport(dtpStart.Value, dtpEnd.Value);
            ShowTable(table);
        }

        // Статистика тренеров
        private void btnCoachStats_Click(object sender, EventArgs e)
        {
            DataTable table = _db.GetCoachStatsReport(dtpStart.Value, dtpEnd.Value);
            ShowTable(table);
        }

        // Активность детей
        private void btnChildActivity_Click(object sender, EventArgs e)
        {
            DataTable table = _db.GetChildrenActivityReport(dtpStart.Value, dtpEnd.Value);
            ShowTable(table);
        }

        // Добавить посещение
        private void btnAddAttendance_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddAttendanceForm(_db))
            {
                addForm.ShowDialog();
            }
        }

        // Добавить спортсмена
        private void btnAddSportsman_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddSportsmanForm(_db))
            {
                addForm.ShowDialog();
            }
        }

        // Добавить тренера
        private void btnAddCoach_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddCoachForm(_db))
            {
                addForm.ShowDialog();
            }
        }

        // Показ отчёта
        private void ShowTable(DataTable table)
        {
            dgvReport.DataSource = table;
            dgvReport.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dgvReport.ReadOnly = true;
        }
    }
}

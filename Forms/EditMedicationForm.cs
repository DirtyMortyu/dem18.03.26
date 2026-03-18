using OceanZdrav.Models;
using Microsoft.EntityFrameworkCore;

namespace OceanZdrav.Forms
{
    /// <summary>
    /// Форма добавления или редактирования препарата
    /// </summary>
    public class EditMedicationForm : Form
    {
        private Medication? editingMedication;

        private TextBox nameTextBox = null!;
        private TextBox priceTextBox = null!;
        private TextBox discountTextBox = null!;
        private TextBox stockTextBox = null!;
        private TextBox batchTextBox = null!;
        private ComboBox supplierComboBox = null!;
        private ComboBox dispensingComboBox = null!;
        private CheckBox analogCheckBox = null!;
        private Button saveButton = null!;
        private Button cancelButton = null!;

        private List<Supplier> suppliers = new();
        private List<DispensingStatus> statuses = new();

        public EditMedicationForm(Medication? medication)
        {
            editingMedication = medication;
            InitializeComponent();
            LoadComboBoxes();
            if (editingMedication != null) FillFields();
        }

        private void InitializeComponent()
        {
            this.Text = editingMedication == null
                ? "ОкеанЗдрав - Добавление препарата"
                : "ОкеанЗдрав - Редактирование препарата";
            this.Size = new Size(500, 520);
            this.MinimumSize = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Comic Sans MS", 10);

            string iconPath = Path.Combine(Application.StartupPath, "Resources", "icon.ico");
            if (File.Exists(iconPath))
                this.Icon = new Icon(iconPath);

            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = Color.FromArgb(176, 253, 161),
                Padding = new Padding(10)
            };
            var headerLabel = new Label
            {
                Text = editingMedication == null ? "Новый препарат" : "Редактирование препарата",
                Font = new Font("Comic Sans MS", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(91, 209, 45),
                AutoSize = true,
                Location = new Point(10, 10)
            };
            headerPanel.Controls.Add(headerLabel);

            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            int y = 10;
            int labelW = 140;
            int inputX = 160;
            int inputW = 280;

            void AddRow(string text, Control control)
            {
                var label = new Label { Text = text, Location = new Point(10, y + 3), AutoSize = true };
                control.Location = new Point(inputX, y);
                control.Size = new Size(inputW, 25);
                mainPanel.Controls.Add(label);
                mainPanel.Controls.Add(control);
                y += 38;
            }

            nameTextBox = new TextBox { Font = new Font("Comic Sans MS", 10) };
            AddRow("Название:", nameTextBox);

            priceTextBox = new TextBox { Font = new Font("Comic Sans MS", 10) };
            AddRow("Цена:", priceTextBox);

            discountTextBox = new TextBox { Font = new Font("Comic Sans MS", 10), Text = "0" };
            AddRow("Скидка %:", discountTextBox);

            stockTextBox = new TextBox { Font = new Font("Comic Sans MS", 10), Text = "0" };
            AddRow("Количество:", stockTextBox);

            batchTextBox = new TextBox { Font = new Font("Comic Sans MS", 10) };
            AddRow("Номер партии:", batchTextBox);

            supplierComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Comic Sans MS", 9) };
            AddRow("Поставщик:", supplierComboBox);

            dispensingComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Comic Sans MS", 9) };
            AddRow("Вид отпуска:", dispensingComboBox);

            analogCheckBox = new CheckBox { Text = "Есть аналог", Font = new Font("Comic Sans MS", 10) };
            analogCheckBox.Location = new Point(inputX, y);
            mainPanel.Controls.Add(analogCheckBox);
            y += 40;

            saveButton = new Button
            {
                Text = "Сохранить",
                Font = new Font("Comic Sans MS", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(91, 209, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = new Point(inputX, y),
                Cursor = Cursors.Hand
            };
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += SaveButton_Click;

            cancelButton = new Button
            {
                Text = "Отмена",
                Font = new Font("Comic Sans MS", 10),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 40),
                Location = new Point(inputX + 160, y),
                Cursor = Cursors.Hand
            };
            cancelButton.Click += (s, e) => this.Close();

            mainPanel.Controls.Add(saveButton);
            mainPanel.Controls.Add(cancelButton);

            this.Controls.Add(mainPanel);
            this.Controls.Add(headerPanel);
        }

        /// <summary>
        /// Загрузка списков поставщиков и видов отпуска
        /// </summary>
        private void LoadComboBoxes()
        {
            try
            {
                using var context = new AppDbContext();
                suppliers = context.Suppliers.OrderBy(s => s.SupplierName).ToList();
                statuses = context.DispensingStatuses.ToList();

                supplierComboBox.Items.Clear();
                supplierComboBox.Items.Add("— Не выбрано —");
                foreach (var s in suppliers)
                    supplierComboBox.Items.Add(s.SupplierName);
                supplierComboBox.SelectedIndex = 0;

                dispensingComboBox.Items.Clear();
                dispensingComboBox.Items.Add("— Не выбрано —");
                foreach (var s in statuses)
                    dispensingComboBox.Items.Add(s.StatusName);
                dispensingComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Заполнение полей при редактировании существующего препарата
        /// </summary>
        private void FillFields()
        {
            if (editingMedication == null) return;
            nameTextBox.Text = editingMedication.MedicationName;
            priceTextBox.Text = editingMedication.Price.ToString();
            discountTextBox.Text = editingMedication.DiscountPercent.ToString();
            stockTextBox.Text = editingMedication.StockQuantity.ToString();
            batchTextBox.Text = editingMedication.BatchNumber ?? "";
            analogCheckBox.Checked = editingMedication.HasAnalog == true;

            if (editingMedication.SupplierId != null)
            {
                var idx = suppliers.FindIndex(s => s.Id == editingMedication.SupplierId);
                if (idx >= 0) supplierComboBox.SelectedIndex = idx + 1;
            }
            if (editingMedication.DispensingStatusId != null)
            {
                var idx = statuses.FindIndex(s => s.Id == editingMedication.DispensingStatusId);
                if (idx >= 0) dispensingComboBox.SelectedIndex = idx + 1;
            }
        }

        /// <summary>
        /// Сохранение препарата в базу данных
        /// </summary>
        private void SaveButton_Click(object? sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Введите название препарата!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(priceTextBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(discountTextBox.Text, out decimal discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(stockTextBox.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Введите корректное количество!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var context = new AppDbContext();

                Medication med;
                if (editingMedication != null)
                {
                    med = context.Medications.Find(editingMedication.Id)!;
                }
                else
                {
                    med = new Medication();
                    context.Medications.Add(med);
                }

                med.MedicationName = nameTextBox.Text.Trim();
                med.Price = price;
                med.DiscountPercent = discount;
                med.StockQuantity = stock;
                med.BatchNumber = string.IsNullOrWhiteSpace(batchTextBox.Text) ? null : batchTextBox.Text.Trim();
                med.HasAnalog = analogCheckBox.Checked;

                if (supplierComboBox.SelectedIndex > 0)
                    med.SupplierId = suppliers[supplierComboBox.SelectedIndex - 1].Id;
                else
                    med.SupplierId = null;

                if (dispensingComboBox.SelectedIndex > 0)
                    med.DispensingStatusId = statuses[dispensingComboBox.SelectedIndex - 1].Id;
                else
                    med.DispensingStatusId = null;

                context.SaveChanges();
                MessageBox.Show("Препарат сохранён!", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

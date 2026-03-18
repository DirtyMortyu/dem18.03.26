using OceanZdrav.Models;
using Microsoft.EntityFrameworkCore;

namespace OceanZdrav.Forms
{
    /// <summary>
    /// Основная форма приложения - список лекарственных препаратов с поиском, сортировкой и фильтрацией
    /// </summary>
    public class MedicationsForm : Form
    {
        private Employee? currentEmployee;
        private List<Medication> allMedications = new();
        private List<Medication> filteredMedications = new();

        private Panel headerPanel = null!;
        private Label userInfoLabel = null!;
        private Button logoutButton = null!;
        private PictureBox logoBox = null!;

        private TextBox searchTextBox = null!;
        private ComboBox sortComboBox = null!;
        private ComboBox dispensingFilterCombo = null!;
        private ComboBox supplierFilterCombo = null!;
        private ComboBox analogFilterCombo = null!;

        private FlowLayoutPanel medicationsPanel = null!;
        private Label countLabel = null!;

        private Button addOrderButton = null!;
        private Button addMedicationButton = null!;
        private Button deleteMedicationButton = null!;

        private List<Medication> selectedMedications = new();
        private Dictionary<int, Panel> medicationPanels = new();

        public MedicationsForm(Employee? employee)
        {
            currentEmployee = employee;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "ОкеанЗдрав - Препараты";
            this.Size = new Size(1100, 750);
            this.MinimumSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Comic Sans MS", 10);

            string iconPath = Path.Combine(Application.StartupPath, "Resources", "icon.ico");
            if (File.Exists(iconPath))
                this.Icon = new Icon(iconPath);

            // ===== Верхняя панель с логотипом, инфо о пользователе и кнопкой выхода =====
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(176, 253, 161),
                Padding = new Padding(10, 5, 10, 5)
            };

            logoBox = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(120, 50),
                Location = new Point(10, 5)
            };
            string logoPath = Path.Combine(Application.StartupPath, "Resources", "logo.png");
            if (File.Exists(logoPath))
                logoBox.Image = Image.FromFile(logoPath);

            string roleName = currentEmployee == null ? "Гость" : currentEmployee.Position.PositionName;
            string userName = currentEmployee == null ? "" : $" | {currentEmployee.FullName}";

            userInfoLabel = new Label
            {
                Text = $"{roleName}{userName}",
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight
            };

            logoutButton = new Button
            {
                Text = "Выход",
                Font = new Font("Comic Sans MS", 9),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(80, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            logoutButton.Click += (s, e) => this.Close();

            headerPanel.Controls.Add(logoBox);
            headerPanel.Controls.Add(userInfoLabel);
            headerPanel.Controls.Add(logoutButton);

            headerPanel.Resize += (s, e) =>
            {
                logoutButton.Location = new Point(headerPanel.Width - 100, 15);
                userInfoLabel.Location = new Point(headerPanel.Width - userInfoLabel.Width - 110, 20);
            };

            // ===== Панель фильтров =====
            var filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                Padding = new Padding(10, 5, 10, 5),
                BackColor = Color.White
            };

            var searchLabel = new Label { Text = "Поиск:", Location = new Point(10, 10), AutoSize = true };
            searchTextBox = new TextBox
            {
                Location = new Point(70, 8),
                Size = new Size(250, 25),
                Font = new Font("Comic Sans MS", 10)
            };
            searchTextBox.TextChanged += (s, e) => ApplyFilters();

            var sortLabel = new Label { Text = "Сортировка:", Location = new Point(340, 10), AutoSize = true };
            sortComboBox = new ComboBox
            {
                Location = new Point(450, 8),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Comic Sans MS", 9)
            };
            sortComboBox.Items.AddRange(new string[]
            {
                "Без сортировки",
                "Название (А-Я)",
                "Название (Я-А)",
                "Цена (по возрастанию)",
                "Цена (по убыванию)"
            });
            sortComboBox.SelectedIndex = 0;
            sortComboBox.SelectedIndexChanged += (s, e) => ApplyFilters();

            var dispensingLabel = new Label { Text = "Отпуск:", Location = new Point(10, 50), AutoSize = true };
            dispensingFilterCombo = new ComboBox
            {
                Location = new Point(80, 48),
                Size = new Size(170, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Comic Sans MS", 9)
            };
            dispensingFilterCombo.SelectedIndexChanged += (s, e) => ApplyFilters();

            var supplierLabel = new Label { Text = "Поставщик:", Location = new Point(260, 50), AutoSize = true };
            supplierFilterCombo = new ComboBox
            {
                Location = new Point(370, 48),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Comic Sans MS", 9)
            };
            supplierFilterCombo.SelectedIndexChanged += (s, e) => ApplyFilters();

            var analogLabel = new Label { Text = "Аналог:", Location = new Point(580, 50), AutoSize = true };
            analogFilterCombo = new ComboBox
            {
                Location = new Point(650, 48),
                Size = new Size(140, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Comic Sans MS", 9)
            };
            analogFilterCombo.Items.AddRange(new string[] { "Сбросить фильтрацию", "Есть аналог", "Нет аналога" });
            analogFilterCombo.SelectedIndex = 0;
            analogFilterCombo.SelectedIndexChanged += (s, e) => ApplyFilters();

            filterPanel.Controls.AddRange(new Control[]
            {
                searchLabel, searchTextBox, sortLabel, sortComboBox,
                dispensingLabel, dispensingFilterCombo,
                supplierLabel, supplierFilterCombo,
                analogLabel, analogFilterCombo
            });

            // ===== Нижняя панель с кнопками и счётчиком =====
            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10, 5, 10, 5),
                BackColor = Color.FromArgb(176, 253, 161)
            };

            countLabel = new Label
            {
                Text = "0 из 0",
                Font = new Font("Comic Sans MS", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 15)
            };

            addOrderButton = new Button
            {
                Text = "Оформить заказ",
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(91, 209, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(170, 35),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                // Видна только фармацевту
                Visible = currentEmployee != null && currentEmployee.Position.PositionName == "Фармацевт"
            };
            addOrderButton.FlatAppearance.BorderSize = 0;
            addOrderButton.Click += AddOrderButton_Click;

            addMedicationButton = new Button
            {
                Text = "Добавить препарат",
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(91, 209, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(190, 35),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                // Видна только главному фармацевту (администратору)
                Visible = currentEmployee != null && currentEmployee.Position.PositionName == "Главный фармацевт"
            };
            addMedicationButton.FlatAppearance.BorderSize = 0;
            addMedicationButton.Click += AddMedicationButton_Click;

            deleteMedicationButton = new Button
            {
                Text = "Удалить препарат",
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold),
                BackColor = Color.Tomato,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 35),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                Visible = currentEmployee != null && currentEmployee.Position.PositionName == "Главный фармацевт"
            };
            deleteMedicationButton.FlatAppearance.BorderSize = 0;
            deleteMedicationButton.Click += DeleteMedicationButton_Click;

            bottomPanel.Controls.Add(countLabel);
            bottomPanel.Controls.Add(addOrderButton);
            bottomPanel.Controls.Add(addMedicationButton);
            bottomPanel.Controls.Add(deleteMedicationButton);

            bottomPanel.Resize += (s, e) =>
            {
                int right = bottomPanel.Width - 20;
                if (addOrderButton.Visible) { addOrderButton.Location = new Point(right - addOrderButton.Width, 8); right -= addOrderButton.Width + 10; }
                if (deleteMedicationButton.Visible) { deleteMedicationButton.Location = new Point(right - deleteMedicationButton.Width, 8); right -= deleteMedicationButton.Width + 10; }
                if (addMedicationButton.Visible) { addMedicationButton.Location = new Point(right - addMedicationButton.Width, 8); }
            };

            // ===== Панель со списком препаратов =====
            medicationsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10)
            };

            this.Controls.Add(medicationsPanel);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(filterPanel);
            this.Controls.Add(headerPanel);
        }

        /// <summary>
        /// Загрузка данных из базы и заполнение фильтров
        /// </summary>
        private void LoadData()
        {
            try
            {
                using var context = new AppDbContext();
                allMedications = context.Medications
                    .Include(m => m.Supplier)
                    .Include(m => m.DispensingStatus)
                    .Include(m => m.PurchaseMedications)
                    .Include(m => m.PrescriptionMedications)
                    .ToList();

                // Заполняем выпадающие списки фильтров
                dispensingFilterCombo.Items.Clear();
                dispensingFilterCombo.Items.Add("Сбросить фильтрацию");
                var statuses = context.DispensingStatuses.ToList();
                foreach (var s in statuses)
                    dispensingFilterCombo.Items.Add(s.StatusName);
                dispensingFilterCombo.SelectedIndex = 0;

                supplierFilterCombo.Items.Clear();
                supplierFilterCombo.Items.Add("Сбросить фильтрацию");
                var suppliers = context.Suppliers.OrderBy(s => s.SupplierName).ToList();
                foreach (var s in suppliers)
                    supplierFilterCombo.Items.Add(s.SupplierName);
                supplierFilterCombo.SelectedIndex = 0;

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Применение фильтрации, поиска и сортировки к списку препаратов
        /// </summary>
        private void ApplyFilters()
        {
            var result = allMedications.AsEnumerable();

            // Поиск по всем полям
            string search = searchTextBox.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                result = result.Where(m =>
                    m.MedicationName.ToLower().Contains(search) ||
                    m.Price.ToString().Contains(search) ||
                    (m.BatchNumber ?? "").ToLower().Contains(search) ||
                    (m.Supplier?.SupplierName ?? "").ToLower().Contains(search) ||
                    (m.DispensingStatus?.StatusName ?? "").ToLower().Contains(search) ||
                    m.DiscountPercent.ToString().Contains(search) ||
                    m.StockQuantity.ToString().Contains(search)
                );
            }

            // Фильтр по виду отпуска
            if (dispensingFilterCombo.SelectedIndex > 0)
            {
                string statusFilter = dispensingFilterCombo.SelectedItem?.ToString() ?? "";
                result = result.Where(m => m.DispensingStatus?.StatusName == statusFilter);
            }

            // Фильтр по поставщику
            if (supplierFilterCombo.SelectedIndex > 0)
            {
                string supplierFilter = supplierFilterCombo.SelectedItem?.ToString() ?? "";
                result = result.Where(m => m.Supplier?.SupplierName == supplierFilter);
            }

            // Фильтр по наличию аналога
            if (analogFilterCombo.SelectedIndex == 1)
                result = result.Where(m => m.HasAnalog == true);
            else if (analogFilterCombo.SelectedIndex == 2)
                result = result.Where(m => m.HasAnalog != true);

            // Сортировка
            result = sortComboBox.SelectedIndex switch
            {
                1 => result.OrderBy(m => m.MedicationName),
                2 => result.OrderByDescending(m => m.MedicationName),
                3 => result.OrderBy(m => m.Price),
                4 => result.OrderByDescending(m => m.Price),
                _ => result
            };

            filteredMedications = result.ToList();
            countLabel.Text = $"{filteredMedications.Count} из {allMedications.Count}";
            DisplayMedications();
        }

        /// <summary>
        /// Отрисовка карточек препаратов в панели
        /// </summary>
        private void DisplayMedications()
        {
            medicationsPanel.SuspendLayout();
            medicationsPanel.Controls.Clear();
            medicationPanels.Clear();

            foreach (var med in filteredMedications)
            {
                var card = CreateMedicationCard(med);
                medicationsPanel.Controls.Add(card);
                medicationPanels[med.Id] = card;
            }

            medicationsPanel.ResumeLayout();
        }

        /// <summary>
        /// Создание визуальной карточки для одного препарата
        /// </summary>
        /// <param name="med">Объект препарата</param>
        /// <returns>Панель с информацией о препарате</returns>
        private Panel CreateMedicationCard(Medication med)
        {
            var card = new Panel
            {
                Width = medicationsPanel.Width - 40,
                Height = 130,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5),
                Margin = new Padding(3),
                BackColor = med.StockQuantity < 10 ? Color.LightGray : Color.White,
                Cursor = Cursors.Hand,
                Tag = med
            };

            // Подписка на изменение размера для адаптивной ширины
            medicationsPanel.Resize += (s, e) =>
            {
                if (!card.IsDisposed)
                    card.Width = medicationsPanel.Width - 40;
            };

            // Картинка препарата
            var pictureBox = new PictureBox
            {
                Size = new Size(100, 110),
                Location = new Point(5, 5),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            string imagePath = "";
            if (!string.IsNullOrEmpty(med.ImageFilename))
            {
                imagePath = Path.Combine(Application.StartupPath, "Resources", "MedicationImages", med.ImageFilename);
            }

            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                pictureBox.Image = Image.FromFile(imagePath);
            else
            {
                string placeholder = Path.Combine(Application.StartupPath, "Resources", "picture.png");
                if (File.Exists(placeholder))
                    pictureBox.Image = Image.FromFile(placeholder);
            }

            // Вычисляем цену со скидкой
            decimal discountedPrice = med.Price * (1 - med.DiscountPercent / 100);
            string priceText = med.DiscountPercent > 0
                ? $"Цена: {discountedPrice:F2} ₽  ({med.Price:F2} ₽, скидка {med.DiscountPercent}%)"
                : $"Цена: {med.Price:F2} ₽";

            var nameLabel = new Label
            {
                Text = med.MedicationName,
                Font = new Font("Comic Sans MS", 12, FontStyle.Bold),
                Location = new Point(115, 5),
                AutoSize = true
            };

            var priceLabel = new Label
            {
                Text = priceText,
                Font = new Font("Comic Sans MS", 9),
                Location = new Point(115, 30),
                AutoSize = true
            };

            var stockLabel = new Label
            {
                Text = $"Количество: {med.StockQuantity}",
                Font = new Font("Comic Sans MS", 9),
                Location = new Point(115, 50),
                AutoSize = true
            };

            var dispensingLabel = new Label
            {
                Text = $"Отпуск: {med.DispensingStatus?.StatusName ?? "Не указан"}",
                Font = new Font("Comic Sans MS", 9),
                Location = new Point(115, 70),
                AutoSize = true
            };

            var batchLabel = new Label
            {
                Text = $"Номер партии: {med.BatchNumber ?? "—"}",
                Font = new Font("Comic Sans MS", 9),
                Location = new Point(400, 50),
                AutoSize = true
            };

            var supplierLabel = new Label
            {
                Text = $"Поставщик: {med.Supplier?.SupplierName ?? "—"}",
                Font = new Font("Comic Sans MS", 9),
                Location = new Point(400, 70),
                AutoSize = true
            };

            var analogLabel = new Label
            {
                Text = $"Наличие аналога: {(med.HasAnalog == true ? "Да" : "Нет")}",
                Font = new Font("Comic Sans MS", 9),
                Location = new Point(400, 30),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[]
            {
                pictureBox, nameLabel, priceLabel, stockLabel,
                dispensingLabel, batchLabel, supplierLabel, analogLabel
            });

            // Выбор карточки по клику (для заказа)
            card.Click += (s, e) => ToggleCardSelection(card, med);
            foreach (Control ctrl in card.Controls)
            {
                if (ctrl is not PictureBox)
                    ctrl.Click += (s, e) => ToggleCardSelection(card, med);
            }

            // Подсветка выбранных
            if (selectedMedications.Any(m => m.Id == med.Id))
                card.BackColor = Color.FromArgb(200, 255, 200);

            return card;
        }

        /// <summary>
        /// Переключение выделения карточки препарата
        /// </summary>
        private void ToggleCardSelection(Panel card, Medication med)
        {
            if (currentEmployee == null) return; // Гость не может выбирать

            if (selectedMedications.Any(m => m.Id == med.Id))
            {
                selectedMedications.RemoveAll(m => m.Id == med.Id);
                card.BackColor = med.StockQuantity < 10 ? Color.LightGray : Color.White;
            }
            else
            {
                selectedMedications.Add(med);
                card.BackColor = Color.FromArgb(200, 255, 200);
            }
        }

        /// <summary>
        /// Переход на форму оформления заказа с выбранными препаратами
        /// </summary>
        private void AddOrderButton_Click(object? sender, EventArgs e)
        {
            if (selectedMedications.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один препарат для заказа!",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка что количество на складе > 0
            var unavailable = selectedMedications.Where(m => m.StockQuantity <= 0).ToList();
            if (unavailable.Count > 0)
            {
                MessageBox.Show($"Препарат \"{unavailable[0].MedicationName}\" отсутствует на складе!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var orderForm = new AddOrderForm(currentEmployee!, selectedMedications.ToList());
            orderForm.FormClosed += (s, args) =>
            {
                selectedMedications.Clear();
                LoadData();
            };
            orderForm.ShowDialog();
        }

        /// <summary>
        /// Открытие формы добавления нового препарата (для администратора)
        /// </summary>
        private void AddMedicationButton_Click(object? sender, EventArgs e)
        {
            var editForm = new EditMedicationForm(null);
            editForm.FormClosed += (s, args) => LoadData();
            editForm.ShowDialog();
        }

        /// <summary>
        /// Удаление выбранного препарата (для администратора)
        /// </summary>
        private void DeleteMedicationButton_Click(object? sender, EventArgs e)
        {
            if (selectedMedications.Count == 0)
            {
                MessageBox.Show("Выберите препарат для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedMedications.Count > 1)
            {
                MessageBox.Show("Выберите только один препарат для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var med = selectedMedications[0];

            // Проверка: нельзя удалить если в заказе
            if (med.PurchaseMedications.Count > 0)
            {
                MessageBox.Show("Невозможно удалить препарат, который присутствует в заказе!",
                    "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка: нельзя удалить рецептурный
            if (med.DispensingStatus?.StatusName == "По рецепту")
            {
                MessageBox.Show("Невозможно удалить препарат, который отпускается только по рецепту!",
                    "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить препарат \"{med.MedicationName}\"?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using var context = new AppDbContext();
                    var toDelete = context.Medications.Find(med.Id);
                    if (toDelete != null)
                    {
                        context.Medications.Remove(toDelete);
                        context.SaveChanges();
                        selectedMedications.Clear();
                        MessageBox.Show("Препарат успешно удалён!", "Готово",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении:\n{ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

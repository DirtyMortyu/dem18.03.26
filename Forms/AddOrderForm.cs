using OceanZdrav.Models;
using Microsoft.EntityFrameworkCore;

namespace OceanZdrav.Forms
{
    /// <summary>
    /// Форма оформления нового заказа на препараты
    /// </summary>
    public class AddOrderForm : Form
    {
        private static AddOrderForm? openInstance = null;

        private Employee currentEmployee;
        private List<Medication> orderMedications;

        private Label employeeLabel = null!;
        private ComboBox clientComboBox = null!;
        private Label discountInfoLabel = null!;
        private DataGridView orderGrid = null!;
        private Label totalLabel = null!;
        private Label itemCountLabel = null!;
        private Label dateLabel = null!;
        private TextBox prescriptionTextBox = null!;
        private Label prescriptionLabel = null!;
        private Panel prescriptionPanel = null!;
        private Button saveButton = null!;
        private Button cancelButton = null!;

        private List<Client> clients = new();
        private bool needsPrescription = false;

        public AddOrderForm(Employee employee, List<Medication> medications)
        {
            // Запрет открытия нескольких окон
            if (openInstance != null && !openInstance.IsDisposed)
            {
                openInstance.BringToFront();
                this.Load += (s, e) => this.Close();
                return;
            }
            openInstance = this;

            currentEmployee = employee;
            orderMedications = medications;
            InitializeComponent();
            LoadOrderData();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (openInstance == this) openInstance = null;
            base.OnFormClosed(e);
        }

        private void InitializeComponent()
        {
            this.Text = "ОкеанЗдрав - Оформление заказа";
            this.Size = new Size(800, 650);
            this.MinimumSize = new Size(700, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Comic Sans MS", 10);

            string iconPath = Path.Combine(Application.StartupPath, "Resources", "icon.ico");
            if (File.Exists(iconPath))
                this.Icon = new Icon(iconPath);

            // ===== Верхняя панель =====
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(176, 253, 161),
                Padding = new Padding(10)
            };
            var headerLabel = new Label
            {
                Text = "Оформление заказа",
                Font = new Font("Comic Sans MS", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(91, 209, 45),
                AutoSize = true,
                Location = new Point(10, 12)
            };
            headerPanel.Controls.Add(headerLabel);

            // ===== Нижняя панель с итого + кнопками =====
            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 100,
                BackColor = Color.FromArgb(176, 253, 161),
                Padding = new Padding(10)
            };

            itemCountLabel = new Label
            {
                Text = "Позиций в заказе: 0",
                Location = new Point(15, 10),
                AutoSize = true,
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold)
            };

            totalLabel = new Label
            {
                Text = "Итого: 0.00 ₽",
                Location = new Point(15, 38),
                AutoSize = true,
                Font = new Font("Comic Sans MS", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 100, 0)
            };

            saveButton = new Button
            {
                Text = "Сохранить заказ",
                Font = new Font("Comic Sans MS", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(91, 209, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 45),
                Cursor = Cursors.Hand
            };
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += SaveButton_Click;

            cancelButton = new Button
            {
                Text = "Отмена",
                Font = new Font("Comic Sans MS", 11),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 45),
                Cursor = Cursors.Hand
            };
            cancelButton.Click += (s, e) => this.Close();

            bottomPanel.Controls.Add(itemCountLabel);
            bottomPanel.Controls.Add(totalLabel);
            bottomPanel.Controls.Add(saveButton);
            bottomPanel.Controls.Add(cancelButton);

            bottomPanel.Resize += (s, e) =>
            {
                cancelButton.Location = new Point(bottomPanel.Width - cancelButton.Width - 15, 28);
                saveButton.Location = new Point(cancelButton.Left - saveButton.Width - 10, 28);
            };

            // ===== Панель полей ввода (сверху, под header) =====
            var topFieldsPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 170,
                Padding = new Padding(15, 10, 15, 5)
            };

            int y = 5;

            var empTitleLabel = new Label
            {
                Text = "Сотрудник:",
                Location = new Point(10, y),
                AutoSize = true,
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold)
            };
            employeeLabel = new Label
            {
                Text = currentEmployee.FullName,
                Location = new Point(170, y),
                AutoSize = true
            };
            y += 28;

            var dateTitleLabel = new Label
            {
                Text = "Дата заказа:",
                Location = new Point(10, y),
                AutoSize = true,
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold)
            };
            dateLabel = new Label
            {
                Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                Location = new Point(170, y),
                AutoSize = true
            };
            y += 28;

            var clientTitleLabel = new Label
            {
                Text = "Клиент:",
                Location = new Point(10, y),
                AutoSize = true,
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold)
            };
            clientComboBox = new ComboBox
            {
                Location = new Point(170, y - 3),
                Size = new Size(350, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Comic Sans MS", 10)
            };
            clientComboBox.SelectedIndexChanged += ClientComboBox_Changed;
            y += 28;

            discountInfoLabel = new Label
            {
                Text = "",
                Location = new Point(170, y),
                AutoSize = true,
                ForeColor = Color.Green
            };
            y += 25;

            prescriptionPanel = new Panel
            {
                Location = new Point(0, y),
                Size = new Size(750, 30),
                Visible = false
            };
            prescriptionLabel = new Label
            {
                Text = "Номер рецепта:",
                Location = new Point(10, 5),
                AutoSize = true,
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold),
                ForeColor = Color.Red
            };
            prescriptionTextBox = new TextBox
            {
                Location = new Point(170, 2),
                Size = new Size(200, 25),
                Font = new Font("Comic Sans MS", 10)
            };
            prescriptionPanel.Controls.Add(prescriptionLabel);
            prescriptionPanel.Controls.Add(prescriptionTextBox);

            topFieldsPanel.Controls.AddRange(new Control[]
            {
                empTitleLabel, employeeLabel,
                dateTitleLabel, dateLabel,
                clientTitleLabel, clientComboBox,
                discountInfoLabel, prescriptionPanel
            });

            // ===== Таблица заказа — Dock.Fill, занимает всё оставшееся =====
            orderGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Comic Sans MS", 9),
                BackgroundColor = Color.White,
                ReadOnly = false
            };
            orderGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Наименование", ReadOnly = true });
            orderGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Цена", ReadOnly = true });
            orderGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Discount", HeaderText = "Скидка %", ReadOnly = true });
            orderGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Количество" });
            orderGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Subtotal", HeaderText = "Сумма", ReadOnly = true });
            orderGrid.CellValueChanged += OrderGrid_CellValueChanged;
            orderGrid.CellValidating += OrderGrid_CellValidating;

            // Порядок добавления важен для Dock!
            this.Controls.Add(orderGrid);       // Fill — центр
            this.Controls.Add(topFieldsPanel);  // Top — под header
            this.Controls.Add(bottomPanel);     // Bottom
            this.Controls.Add(headerPanel);     // Top — самый верх
        }

        /// <summary>
        /// Загрузка данных заказа: клиенты, заполнение таблицы препаратов
        /// </summary>
        private void LoadOrderData()
        {
            try
            {
                using var context = new AppDbContext();
                clients = context.Clients
                    .Include(c => c.DiscountCard)
                    .OrderBy(c => c.FullName)
                    .ToList();

                clientComboBox.Items.Clear();
                clientComboBox.Items.Add("— Без карты —");
                foreach (var c in clients)
                    clientComboBox.Items.Add(c.FullName);
                clientComboBox.SelectedIndex = 0;

                needsPrescription = orderMedications.Any(m => m.DispensingStatus?.StatusName == "По рецепту");
                prescriptionPanel.Visible = needsPrescription;

                orderGrid.Rows.Clear();
                foreach (var med in orderMedications)
                {
                    int idx = orderGrid.Rows.Add();
                    var row = orderGrid.Rows[idx];
                    row.Cells["Name"].Value = med.MedicationName;
                    row.Cells["Price"].Value = med.Price.ToString("F2");
                    row.Cells["Discount"].Value = med.DiscountPercent.ToString("F0");
                    row.Cells["Quantity"].Value = 1;
                    row.Tag = med;
                    RecalcRow(row);
                }

                RecalcTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClientComboBox_Changed(object? sender, EventArgs e)
        {
            if (clientComboBox.SelectedIndex > 0)
            {
                var client = clients[clientComboBox.SelectedIndex - 1];
                decimal discount = client.DiscountCard?.DiscountPercentage ?? 0;
                discountInfoLabel.Text = discount > 0
                    ? $"Скидка по бонусной карте: {discount}%"
                    : "Бонусная карта без скидки";
            }
            else
            {
                discountInfoLabel.Text = "";
            }
            RecalcTotal();
        }

        private void OrderGrid_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (orderGrid.Columns[e.ColumnIndex].Name == "Quantity")
            {
                if (!int.TryParse(e.FormattedValue?.ToString(), out int qty) || qty < 1)
                {
                    MessageBox.Show("Количество должно быть положительным числом!",
                        "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
                else
                {
                    var med = orderGrid.Rows[e.RowIndex].Tag as Medication;
                    if (med != null && qty > med.StockQuantity)
                    {
                        MessageBox.Show($"На складе доступно только {med.StockQuantity} шт.!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        e.Cancel = true;
                    }
                }
            }
        }

        private void OrderGrid_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && orderGrid.Columns[e.ColumnIndex].Name == "Quantity")
            {
                RecalcRow(orderGrid.Rows[e.RowIndex]);
                RecalcTotal();
            }
        }

        private void RecalcRow(DataGridViewRow row)
        {
            if (decimal.TryParse(row.Cells["Price"].Value?.ToString(), out decimal price) &&
                decimal.TryParse(row.Cells["Discount"].Value?.ToString(), out decimal discount) &&
                int.TryParse(row.Cells["Quantity"].Value?.ToString(), out int qty))
            {
                decimal subtotal = price * (1 - discount / 100) * qty;
                row.Cells["Subtotal"].Value = subtotal.ToString("F2");
            }
        }

        private void RecalcTotal()
        {
            decimal total = 0;
            int count = 0;
            foreach (DataGridViewRow row in orderGrid.Rows)
            {
                if (decimal.TryParse(row.Cells["Subtotal"].Value?.ToString(), out decimal sub))
                    total += sub;
                count++;
            }

            decimal clientDiscount = 0;
            if (clientComboBox.SelectedIndex > 0)
            {
                var client = clients[clientComboBox.SelectedIndex - 1];
                clientDiscount = client.DiscountCard?.DiscountPercentage ?? 0;
            }

            decimal finalTotal = total * (1 - clientDiscount / 100);

            itemCountLabel.Text = $"Позиций в заказе: {count}";
            totalLabel.Text = clientDiscount > 0
                ? $"Итого: {finalTotal:F2} ₽ (скидка клиента {clientDiscount}%)"
                : $"Итого: {finalTotal:F2} ₽";
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (needsPrescription && string.IsNullOrWhiteSpace(prescriptionTextBox.Text))
            {
                MessageBox.Show("В заказе присутствуют рецептурные препараты!\nВведите номер рецепта.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using var context = new AppDbContext();

                Prescription? prescription = null;
                if (needsPrescription)
                {
                    string prescNum = prescriptionTextBox.Text.Trim();
                    prescription = context.Prescriptions
                        .FirstOrDefault(p => p.PrescriptionNumber == prescNum);

                    if (prescription == null)
                    {
                        MessageBox.Show("Рецепт с таким номером не найден в базе данных!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (prescription.ValidUntil.HasValue &&
                        prescription.ValidUntil.Value < DateOnly.FromDateTime(DateTime.Now))
                    {
                        MessageBox.Show("Срок действия рецепта истёк!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                int? clientId = null;
                if (clientComboBox.SelectedIndex > 0)
                    clientId = clients[clientComboBox.SelectedIndex - 1].Id;

                var purchase = new Purchase
                {
                    PurchaseDate = DateOnly.FromDateTime(DateTime.Now),
                    ClientId = clientId,
                    PrescriptionId = prescription?.Id
                };
                context.Purchases.Add(purchase);
                context.SaveChanges();

                foreach (DataGridViewRow row in orderGrid.Rows)
                {
                    var med = row.Tag as Medication;
                    if (med == null) continue;
                    int qty = int.Parse(row.Cells["Quantity"].Value?.ToString() ?? "1");

                    context.PurchaseMedications.Add(new PurchaseMedication
                    {
                        PurchaseId = purchase.Id,
                        MedicationId = med.Id,
                        Quantity = qty
                    });

                    var dbMed = context.Medications.Find(med.Id);
                    if (dbMed != null)
                        dbMed.StockQuantity -= qty;
                }

                context.SaveChanges();

                MessageBox.Show("Заказ успешно оформлен!", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении заказа:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

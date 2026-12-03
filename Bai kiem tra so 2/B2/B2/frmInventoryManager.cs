using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;


namespace B2
{

    public partial class frmInventoryManager : Form
    {
        private BindingList<Product> productList;
        private BindingSource bindingSource;
        private int productIdCounter = 1;

        public frmInventoryManager()
        {
            InitializeComponent();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            lblTime.Text = "Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void UpdateStatusStrip()
        {
            int totalQuantity = productList.Sum(p => p.Quantity);
            decimal totalValue = productList.Sum(p => p.Price * p.Quantity);

            lblTotalQuantity.Text = "Tổng SP: " + totalQuantity;
            lblTotalValue.Text = "Tổng giá trị: " + totalValue.ToString("C0");
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialize ComboBox data
            cboCategory.Items.AddRange(new string[] { "Điện thoại", "Laptop", "Máy tính bảng", "Phụ kiện" });

            // Setup Binding
            productList = new BindingList<Product>();
            bindingSource = new BindingSource();
            bindingSource.DataSource = productList;

            // Setup DataGridView
            SetupDataGridView();
            dgvProducts.DataSource = bindingSource;

            // Event Handlers
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
            this.FormClosing += Form1_FormClosing;

            // Initialize Timer for real-time clock
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer(); timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();

            UpdateStatusStrip();
        }
        private void SetupDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Loại", Width = 100 });

            DataGridViewTextBoxColumn priceCol = new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Đơn giá", Width = 100 };
            priceCol.DefaultCellStyle.Format = "C0";
            dgvProducts.Columns.Add(priceCol);

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Số lượng", Width = 80 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ImagePath", HeaderText = "Đường dẫn ảnh", Width = 150 });
        }

        private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            ofdImage.Filter = "Image Files (*.bmp;*.jpg;*.png)|*.bmp;*.jpg;*.png";
            if (ofdImage.ShowDialog() == DialogResult.OK)
            {
                picProductImage.Image = Image.FromFile(ofdImage.FileName);
                picProductImage.Tag = ofdImage.FileName; // Store path temporarily
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            Product newProduct = new Product
            {
                ProductId = "SP" + productIdCounter.ToString("D3"),
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = decimal.Parse(txtPrice.Text),
                Quantity = (int)numQuantity.Value,
                ImagePath = picProductImage.Tag?.ToString() ?? ""
            };

            productIdCounter++;
            productList.Add(newProduct);
            UpdateStatusStrip();
            btnClear_Click(sender, e);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null || !ValidateInput()) return;

            Product selectedProduct = (Product)dgvProducts.CurrentRow.DataBoundItem;
            selectedProduct.ProductName = txtProductName.Text.Trim();
            selectedProduct.Category = cboCategory.SelectedItem.ToString();
            selectedProduct.Price = decimal.Parse(txtPrice.Text);
            selectedProduct.Quantity = (int)numQuantity.Value;
            selectedProduct.ImagePath = picProductImage.Tag?.ToString() ?? selectedProduct.ImagePath;

            bindingSource.ResetBindings(false);
            UpdateStatusStrip();
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;

            Product selectedProduct = (Product)dgvProducts.CurrentRow.DataBoundItem;
            if (MessageBox.Show($"Bạn có chắc muốn xóa '{selectedProduct.ProductName}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                productList.Remove(selectedProduct);
                UpdateStatusStrip();
                btnClear_Click(sender, e);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtProductId.Clear();
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            picProductImage.Image = null;
            picProductImage.Tag = null;
            errorProvider1.Clear();
            dgvProducts.ClearSelection();
        }
        private void DgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null && dgvProducts.CurrentRow.DataBoundItem != null)
            {
                Product selectedProduct = (Product)dgvProducts.CurrentRow.DataBoundItem;
                text.Text = selectedProduct.ProductId;
                txtProductName.Text = selectedProduct.ProductName;
                cboCategory.SelectedItem = selectedProduct.Category;
                txtPrice.Text = selectedProduct.Price.ToString();
                numQuantity.Value = selectedProduct.Quantity;

                if (!string.IsNullOrEmpty(selectedProduct.ImagePath) && File.Exists(selectedProduct.ImagePath))
                {
                    picProductImage.Image = Image.FromFile(selectedProduct.ImagePath);
                    picProductImage.Tag = selectedProduct.ImagePath;
                }
                else
                {
                    picProductImage.Image = null;
                    picProductImage.Tag = null;
                }
            }
        }

        private bool ValidateInput()
        {
            errorProvider1.Clear();
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Tên sản phẩm không được để trống.");
                isValid = false;
            }
            if (cboCategory.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn loại sản phẩm.");
                isValid = false;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal p) || p < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá không hợp lệ hoặc nhỏ hơn 0.");
                isValid = false;
            }
            return isValid;
        }

        // CSV Export/Import Methods
        private void ExportCSV_Click(object sender, EventArgs e)
        {
            sfdExportCSV.Filter = "CSV files (*.csv)|*.csv";
            if (sfdExportCSV.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfdExportCSV.FileName, false, System.Text.Encoding.UTF8))
                {
                    sw.WriteLine("sep=;");
                    sw.WriteLine("ProductId;ProductName;Category;Price;Quantity;ImagePath");
                    foreach (var p in productList)
                    {
                        sw.WriteLine($"{p.ProductId};{p.ProductName};{p.Category};{p.Price};{p.Quantity};{p.ImagePath}");
                    }
                }
                MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ImportCSV_Click(object sender, EventArgs e)
        {
            ofdImportCSV.Filter = "Supported files (*.csv;*.xlsx)|*.csv;*.xlsx|CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx";
            if (ofdImportCSV.ShowDialog() == DialogResult.OK)
            {
                string filePath = ofdImportCSV.FileName;
                string ext = System.IO.Path.GetExtension(filePath).ToLower();

                productList.Clear();

                if (ext == ".xlsx")
                {
                    ImportFromXlsx(filePath);
                }
                else
                {
                    ImportFromCsv(filePath);
                }

                bindingSource.ResetBindings(false);
                UpdateStatusStrip();
                MessageBox.Show("Nhập file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ImportFromCsv(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                if (lines[i].StartsWith("sep=") || lines[i].StartsWith("ProductId")) continue;

                string[] parts = lines[i].Split(new char[] { ',', ';' });

                if (parts.Length >= 5)
                {
                    productList.Add(new Product
                    {
                        ProductId = parts[0].Trim(),
                        ProductName = parts[1].Trim(),
                        Category = parts[2].Trim(),
                        Price = decimal.TryParse(parts[3].Trim(), out decimal price) ? price : 0,
                        Quantity = int.TryParse(parts[4].Trim(), out int qty) ? qty : 0,
                        ImagePath = parts.Length >= 6 ? parts[5].Trim() : ""
                    });
                }
            }
        }

        private void ImportFromXlsx(string filePath)
        {
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var workbook = new ClosedXML.Excel.XLWorkbook(fs))
            {
                var sheet = workbook.Worksheet(1);
                var rows = sheet.RowsUsed().ToList();
                if (rows.Count == 0) return;

                // Kiểm tra dòng đầu có phải tiêu đề không
                // Nếu cột 1 là "ProductId" hoặc "Mã SP" thì bỏ qua, còn lại đọc từ dòng 1
                string firstCell = rows[0].Cell(1).GetString().Trim().ToLower();
                int startRow = (firstCell == "productid" || firstCell == "mã sp" || firstCell == "ma sp") ? 1 : 0;

                for (int i = startRow; i < rows.Count; i++)
                {
                    var row = rows[i];
                    string productId   = row.Cell(1).GetString().Trim();
                    string productName = row.Cell(2).GetString().Trim();
                    string category    = row.Cell(3).GetString().Trim();
                    string priceStr    = row.Cell(4).GetString().Trim();
                    string qtyStr      = row.Cell(5).GetString().Trim();
                    string imagePath   = row.Cell(6).GetString().Trim();

                    if (string.IsNullOrEmpty(productId)) continue;

                    productList.Add(new Product
                    {
                        ProductId   = productId,
                        ProductName = productName,
                        Category    = category,
                        Price       = decimal.TryParse(priceStr, out decimal price) ? price : 0,
                        Quantity    = int.TryParse(qtyStr, out int qty) ? qty : 0,
                        ImagePath   = imagePath
                    });
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close(); // This will trigger Form1_FormClosing
        }

        private void sfdExportCSV_FileOk(object sender, CancelEventArgs e)
        {
            // Export đã được xử lý đầy đủ trong ExportCSV_Click.
            // Handler này để trống để tránh mở dialog lần thứ hai.
        }
    }
}

using PharmaManagement.Data.Models;
using PharmaManagement.Data.Repositeries;
using PharmaManagement.Properties;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PharmaManagement.Forms
{


    public partial class CashierSaleForm : Form
    {

        private readonly ProductRepository _productRepo = new ProductRepository();
        private readonly SalesRepository _saleRepo = new SalesRepository();
        //private DataTable _cartTable;
        //ivate DataTable _cartTable;p

        public CashierSaleForm()
        {
            //nitializeComponent; ()
            //InitializateComponent();
            InitializeComponent();

            // ﻲﻓ مﻣﺻﻣﻟا دﻛﺄﺗ نأ :كﯾدﻟ flpProducts, txtSearch, dgvCart, lblTotal, btnComplete, 
            //btnRemoveSelected, btnClearCart, cmbCategory(optional( 
        }


        private void CashierSaleForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            //InitCartTable();
            //txtSearch.TextChanged += txtSearch_TextChanged;

        }



        //        private void InitCartTable()
        //        {
        //            _cartTable = new DataTable();
        //            _cartTable.Columns.Add("ProductId", typeof(int));
        //            _cartTable.Columns.Add("ProductName", typeof(string));
        //            _cartTable.Columns.Add("Qty", typeof(decimal));
        //            _cartTable.Columns.Add("UnitPrice", typeof(decimal));
        //            _cartTable.Columns.Add("Total", typeof(decimal));
        //            dgvCart.AutoGenerateColumns = false;
        //            dgvCart.Columns.Clear();
        //            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
        //            { Name = "ProductId", DataPropertyName = "ProductId", Visible = false });
        //            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "مونتاج", Name = "ProductName", DataPropertyName = "ProductName", Width = 20 });
        //            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الكمية", Name = "Qty", DataPropertyName = "Qty", Width = 80 });
        //            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "السعر", Name = "UnitPrice", DataPropertyName = "UnitPrice", Width = 50 });
        //            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "المجموع", Name = "Total", DataPropertyName = "Total", DividerWidth = 70 });
        //            var btnCol = new DataGridViewButtonColumn { HeaderText = "", Text = "حذف", UseColumnTextForButtonValue = true, DataPropertyName = "btnRemove", Width = 70 };
        //            dgvCart.Columns.Add(btnCol);
        //            dgvCart.DataSource = _cartTable;
        //            dgvCart.CellClick += dgvCart_CellClick;
        //            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
        ////}
        private void LoadProducts()
        {

            flpProducts.Controls.Clear();
            DataTable dt;
            //if (string.IsNullOrWhiteSpace(query))
            dt = _productRepo.GetAll();
            //else
            //    dt = _productRepo.Search(query);
            foreach (DataRow row in dt.Rows)
            {
                Panel tile = BuildProductTile(row);
                flpProducts.Controls.Add(tile);

            }
        }

        private Panel BuildProductTile(DataRow row)
        {
            var panel = new Panel
            {
                Width = 140,
                Height = 170,
                Margin = new Padding(6),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };





            var pic = new PictureBox
            {
                Width = 120,
                Height = 100,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = Properties.Resources.mdical,
                //Left = 8,
                //Top = 6,
                Cursor = Cursors.Hand

            };
            //pic.Image = Properties.Resources.Image1;


            // Load image 
            //try
            //{
            //    //var path = row["ImagePath"]?.ToString() ?? "";
            //    //if (!string.IsNullOrEmpty(path) && File.Exists(path)) ;
            //    //pic.Image = Image.FromFile(path);
            //    //else
            //    pic.Image = Properties.Resources.mdical;


            //    // ﻊﺿ ةروﺻ no_image ﻲﻓ 
            //    //Resources
            //}

            //catch
            //{
            //    pic.Image = Properties.Resources.Image1;
            //}
            var lblName = new Label
            {
                Text = row["Name"].ToString(),
                TextAlign = ContentAlignment.MiddleCenter,
                //Left = 6,
                //Top = 110,
                Width = 128,
                Height = 28,
            };
            var lblPrice = new Label
            {

                Text = $"{Convert.ToDecimal(row["SellingPrice"])}",
                //Left = 6,
                //Top = 135,
                Width = 128,
                Height = 20,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkGreen
            };
            panel.Controls.Add(pic);
            panel.Controls.Add(lblName);
            panel.Controls.Add(lblPrice);
            panel.Tag = row;

            //// click handlers (tile + children ( 
            //panel.Click += ProductTile_Click;
            //pic.Click += ProductTile_Click;
            //lblName.Click += ProductTile_Click;
            //lblPrice.Click += ProductTile_Click;

            return panel;
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {
            //dgvCart.AutoGenerateColumns = false;
            //dgvCart.Columns.Clear();
            //dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            //{ Name = "ProductId", DataPropertyName = "ProductId", Visible = false });
            //dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "مونتاج", Name = "ProductName", DataPropertyName = "ProductName", Width = 220 });
            //dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الكمية", Name = "Qty", DataPropertyName = "Qty", Width = 80 });
            //dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "السعر", Name = "UnitPrice", DataPropertyName = "UnitPrice", Width = 100 });
            //dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "المجموع", Name = "Total", DataPropertyName = "Total", DividerWidth = 120 });
            //var btnCol = new DataGridViewButtonColumn { HeaderText = "", Text = "حذف", UseColumnTextForButtonValue = true, DataPropertyName = "btnRemove", Width = 70 };
            //dgvCart.Columns.Add(btnCol);
            //dgvCart.DataSource = _cartTable;
            //dgvCart.CellClick += dgvCart_CellClick;
            //dgvCart.CellEndEdit += dgvCart_CellEndEdit;
        }


        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

            //_cartTable.Columns.Add("ProductId", typeof(int));
            //_cartTable.Columns.Add("ProductName", typeof(string));
            //_cartTable.Columns.Add("Qty", typeof(decimal));
            //_cartTable.Columns.Add("UnitPrice", typeof(decima/l));
            //_cartTable.Columns.Add("Total", typeof(decimal));
            //dgvCart.AutoGenerateColumns = false;
            //dgvCart.Columns.Clear();
            //dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            //{ Name = "ProductId", DataPropertyName = "ProductId", Visible = false });
            //dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "مونتاج", Name = "ProductName", DataPropertyName = "ProductName", Width = 220 });
            //dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الكمية", Name = "Qty", DataPropertyName = "Qty", Width = 80 });
            //dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "السعر", Name = "UnitPrice", DataPropertyName = "UnitPrice", Width = 100 });
            //dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "المجموع", Name = "Total", DataPropertyName = "Total", DividerWidth = 120 });
            //var btnCol = new DataGridViewButtonColumn { HeaderText = "", Text = "حذف", UseColumnTextForButtonValue = true, DataPropertyName = "btnRemove", Width = 70 };
            //dgvCart.Columns.Add(btnCol);
            //dgvCart.DataSource = _cartTable;
            //dgvCart.CellClick += dgvCart_CellClick;
            //dgvCart.CellEndEdit += dgvCart_CellEndEdit;

        }
        private void dgvCart_CellClick(object sender,DataGridViewCellEventArgs e)
        {

        }
        private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void btnComplete_Click(object sender, EventArgs e)
        {
        }



        //}





            /*{
             * if (e.RowIndex < 0) return ; 
                if (dgvCart.Columns[e.ColumnIndex].Name == "btnRemove")
                {
                    _cartTable.Rows.RemoveAt(e.RowIndex);
                    UpdateTotal();
                }

            }


            private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
            {
                //if (e.RowIndex < 0) return;
                //if (dgvCart.Columns[e.ColumnIndex].Name == "Qty" ||
                //dgvCart.Columns[e.ColumnIndex].Name == "UnitPrice")
                //{
                //    var row = _cartTable.Rows[e.RowIndex];
                //    decimal qty = Convert.ToDecimal(row["Qty"]);
                //    decimal up = Convert.ToDecimal(row["UnitPrice"]);
                //    row["Total"] = qty * up;
                //    UpdateTotal();



                //}
            }


            private void ProductTile_Click(object sender, EventArgs e)
            {
                //Control ctrl = sender as Control;
                //Panel panel = (ctrl is Panel) ? (Panel)ctrl : ctrl.Parent as Panel;
                //var row = panel.Tag as DataRow;
                //int productId = Convert.ToInt32(row["ProductId"]);
                //string name = row["Name"].ToString();
                //decimal price = Convert.ToDecimal(row["SellingPrice"]);
                //AddToCart(productId, name, price);
            }




            //private void AddToCart(int productId, string name, decimal price)
            //{
            //    foreach (DataRow r in _cartTable.Rows)
            //    {
            //        if ((int) r["ProductId"] == productId)
            //        {
            //            r["Qty"] = Convert.ToDecimal(r["Qty"]) + 1;
            //            r["Total"] = Convert.ToDecimal(r["Qty"])* Convert.ToDecimal(r["UnitPrice"]);
            //UpdateTotal();
            //            return;
            //        }
            //    }
            //}


            //private void UpdateTotal()
            //{
            //    decimal total = 0m;
            //    foreach (DataRow r in _cartTable.Rows)
            //        total += Convert.ToDecimal(r["Total"]);
            //    lblTotal.Text = $"الاجمالي {total:0.00}";


            //}

            private void btnComplete_Click(object sender, EventArgs e)
            {
                //    if (_cartTable.Rows.Count == 0)
                //    {
                //        MessageBox.Show("السلة فارغة ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //        return;
                //    }




                //    decimal total = _cartTable.AsEnumerable().Sum(r => r.Field<decimal>("Total"));


                //    var sale = new Sale
                //    {
                //        CustomerId = null,
                //        SaleDate = DateTime.Now,
                //        TotalAmount = total,
                //        PaymentMethod = "Cash",
                //        Notes = "POS Sale",
                //        CreatedBy = null,
                //        CreatedAt = DateTime.Now,
                //        Status = "Completed"
                //    };
                //    try
                //    {

                //        _saleRepo.Add(sale, _cartTable);
                //        MessageBox.Show("تم حفظ الفاتورة", "النجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //        _cartTable.Rows.Clear();
                //        UpdateTotal();
                //    }
                //    catch (Exception ex)
                //    {
                //        MessageBox.Show("لم  تحفظ الفاتورو", "خطا" + ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);

                //    }
            }*/

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            //    _cartTable.Rows.Clear();
            //    UpdateTotal();

        }

        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
//}
//*/

//           
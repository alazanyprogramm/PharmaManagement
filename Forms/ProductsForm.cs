using PharmaManagement.Data.Models;
using PharmaManagement.Data.Repositeries;
using PharmaManagement.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmaManagement.Forms
{
    public partial class ProductsForm : Form
    {

        private ProductRepository _productRepo = new ProductRepository();

        public ProductsForm()
        {
            InitializeComponent();
            //_ productRepo = new ProductRepository ;()
            LoadProducts();
            ClearForm();

        }



        private void LoadProducts()
        {

            try
            {

                DataTable dt = _productRepo.GetAll();
                dgvProducts.DataSource = dt;  // dgvProducts: DataGridView 
            }

            catch (Exception ex)
            {
                //MessageBox.Show ﺄطﺧ") ﻲﻓ لﯾﻣﺣﺗ :تﺎﺟﺗﻧﻣﻟا " + ex.Message);
                MessageBox.Show("Error Loading Product:" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            textCode.Text = string.Empty;
            textName.Text = string.Empty;
            textGenericName.Text = string.Empty;
            //nuitCost.Text = string.Empty;
            nudUnitCost.Value = 0;
            nudSellingPrice.Value = 0;
            nudReorderLevel.Value = 0;
            
            //textSellingPrice.Text = string.Empty;
            //textReorderLevel.Text = string.Empty;
            IsActive.Checked = true; // ةدﺎﻋ ﺎﻣ نوﻛﯾ ﺞﺗﻧﻣﻟا دﯾدﺟﻟا ﺎ ًطﺷﻧ 
            //_selectedProductId = 0; // ﻻ دﺟوﯾ ﺞﺗﻧﻣ ددﺣﻣ ﺎًﯾﻟﺎﺣ 
            btnSave.Text = "Save";// رﯾﯾﻐﺗ صﻧ رزﻟا ﻰﻟإ Save دﻧﻋ ﺔﻓﺎﺿﻹا 
            //errorProvider1.Clear();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (var form = new ProductEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadProducts();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //private void btnDelete_Click(object sender, EventArgs 

            if (dgvProducts.CurrentRow != null)
            {
                int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductId"].Value);
                if (MessageBox.Show("هل انت متاكد من حذف المنتج","تاكيد",MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _productRepo.Delete(productId);
                    LoadProducts();
                }
            }
        }

        private void btnEdit_Click(object sender,EventArgs e)
        {
            if (dgvProducts.CurrentRow!=null)
            {
                int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductId"].Value);
                using (var form = new ProductEditForm(productId))
                {
                    if (form.ShowDialog()== DialogResult.OK)
                        LoadProducts();
                }
            }
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }
    }
}
    

    
    
    

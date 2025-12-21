using PharmaManagement.Data.Models;
using PharmaManagement.Data.Repositeries;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace PharmaManagement.Forms
{

    public partial class ProductEditForm : Form
    {
        private ProductRepository _productRepo;
        private int? _productId;

        public ProductEditForm(int? productId = null)
        {
            InitializeComponent();
            _productRepo = new ProductRepository();
            _productId = productId;

            if (_productId.HasValue)
                LoadProduct(_productId.Value);
        }
        private void LoadProduct(int productId)
        {
            var dt = _productRepo.GetById(productId);
            if (dt.Rows.Count > 0)
            {
                textCode.Text = dt.Rows[0]["Code"].ToString();
                textName.Text = dt.Rows[0]["Name"].ToString();
                textGenericName.Text = dt.Rows[0]["GenericName"].ToString();
                nudUnitCost.Value = Convert.ToDecimal(dt.Rows[0]["UnitCost"]);
                nudSellingPrice.Value = Convert.ToDecimal(dt.Rows[0]["SellingPrice"]);
                nudReorderLevel.Value = Convert.ToInt32(dt.Rows[0]["ReorderLevel"]);
                IsActive.Checked = Convert.ToBoolean(dt.Rows[0]["IsActive"]);
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
                
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            var product = new Product
            {
                ProductId = _productId ?? 0,
                Code = textCode.Text,
                Name = textName.Text,
                GenericName = textGenericName.Text,
                UnitCost = Convert.ToDecimal(nudUnitCost.Value),
                SellingPrice = Convert.ToDecimal(nudSellingPrice.Value),
                ReorderLevel = Convert.ToInt32(nudReorderLevel.Value),
                IsActive = IsActive.Checked
            };
            if (_productId.HasValue)
                _productRepo.Update(product);
            else
                _productRepo.Add(product);
            DialogResult = DialogResult.OK ;
            


            }
    }
}
    



using CSharpEgitimKampi501.Dtos;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup;

namespace CSharpEgitimKampi501
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection("Server=DESKTOP-62QMFUD\\SQLEXPRESS;initial Catalog=EgitimKampi501Db;integrated security=true");

        private async void btnList_Click(object sender, EventArgs e)
        {
            string query = "Select * From TblProduct";
            var values = await connection.QueryAsync<ResultProductDto>(query);
            dataGridView1.DataSource = values;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string query = "insert into TblProduct(ProductName, ProductStok, ProductPrice, ProductCategory) values (@productName, @productStok, @productPrice, @productCategory)";
            var parameters = new DynamicParameters();
            parameters.Add("@productName", txtName.Text);
            parameters.Add("@productStok", txtStok.Text);
            parameters.Add("@productPrice", txtPrice.Text);
            parameters.Add("@productCategory", txtCategory.Text);
            await connection.ExecuteAsync(query, parameters);
            MessageBox.Show("yeni kitap ekleme işlemi başarılı");
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "Delete from TblProduct where ProductId=@productId";
            var parameters = new DynamicParameters();
            parameters.Add("@productId", txtID.Text);
            await connection.ExecuteAsync(query, parameters);
            MessageBox.Show(" kitap silme işlemi başarılı");

        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            string query = "Update TblProduct set ProductName=@productName, ProductStok=@productStok, ProductPrice=@productPrice, ProductCategory=@productCategory where ProductId=@productId";
            var parameters = new DynamicParameters();
            parameters.Add("@productName", txtName.Text);
            parameters.Add("@productStok", txtStok.Text);
            parameters.Add("@productPrice", txtPrice.Text);
            parameters.Add("@productCategory", txtCategory.Text);
            parameters.Add("@productId", txtID.Text);
            await connection.ExecuteAsync(query, parameters);
            MessageBox.Show(" kitap güncelleme işlemi başarılı");

        }

        private async void btnGetById_Click(object sender, EventArgs e)
        {
            string query = "Select * From TblProduct where ProductId=@productId";
            var parameters = new DynamicParameters();
            parameters.Add("@productId", txtID.Text);
            var values = await connection.QueryAsync<ResultProductDto>(query, parameters);
            dataGridView1.DataSource = values;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            //toplam kitap sayısı
            string query1 = "Select Count(*) From TblProduct";
            var productTotalCount = await connection.QueryFirstOrDefaultAsync<int>(query1);
            lblProductCount.Text = productTotalCount.ToString();

            //en pahalı kitap
            string query2 = "Select ProductName From TblProduct Where ProductPrice = (Select Max(ProductPrice) From TblProduct)";
            var maxProductName = await connection.QueryFirstOrDefaultAsync<string>(query2);
            lblEnPahalıKitapAdi.Text = maxProductName.ToString();

            //toplam kategori sayısı
            string query3 = "select Count(Distinct(ProductCategory)) from TblProduct";
            var values = await connection.QueryFirstOrDefaultAsync<int>(query3);
            lbltopKatSay.Text = values.ToString();

        }
    }
}

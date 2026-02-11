using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Practica.Datos;

namespace Practica
{
    public partial class Form1 : Form
    {
		Conexion_ProductosEntities db = new Conexion_ProductosEntities();
        public Form1()
        {
            InitializeComponent();
			CargaDato();
		}

        private void button1_Click(object sender, EventArgs e)
        {
			Productos p = new Productos ();
			p.Producto = txtProductos.Text;
			p.Precio = decimal.Parse(txtprecio.Text);
			p.Stock= int.Parse(txtStock.Text);

			db.Productos.Add(p);
			db.SaveChanges();

			MessageBox.Show("Producto agregado");
			CargaDato();


		}
		private void CargaDato()
		{
			dataGridView1.DataSource = db.Productos.ToList();
		}

        private void button2_Click(object sender, EventArgs e)
        {
			int id = int.Parse(txtID.Text);

			var producto = db.Productos.Find(id);

			if (producto != null)
			{
				txtProductos.Text = producto.Producto;
				txtprecio.Text = producto.Precio.ToString();
				txtStock.Text = producto.Stock.ToString();
			}
			else
			{
				MessageBox.Show("Producto no encontrado");
			}
		}

        private void button4_Click(object sender, EventArgs e)
        {
			int id = int.Parse(txtID.Text);

			var producto = db.Productos.Find(id);

			if (producto != null)
			{
				producto.Precio = decimal.Parse(txtprecio.Text);
				producto.Stock = int.Parse(txtStock.Text);

				db.SaveChanges();
				MessageBox.Show("Producto ya actualizado");
				CargaDato();
			}
			else
			{
				MessageBox.Show("Producto no encontrados");
			}
		}

        private void button3_Click(object sender, EventArgs e)
        {
			int id = int.Parse(txtID.Text);

			var producto = db.Productos.Find(id);

			if (producto != null)
			{
				db.Productos.Remove(producto);
				db.SaveChanges();

				MessageBox.Show("Producto ya eliminado");
				CargaDato();
			}
			else
			{
				MessageBox.Show("Producto no encontrados");
			}
		}
    }
    }


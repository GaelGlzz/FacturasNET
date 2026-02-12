using MongoDB.Bson;
using MongoDBApp.Models;
using MongoDBApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MongoDBApp
{
    public partial class Form1 : Form
    {
        ClienteService clienteService = new ClienteService();
        ProductoService productoService = new ProductoService();
        FacturaService facturaService = new FacturaService();

        ObjectId selectedClienteId = ObjectId.Empty;
        ObjectId selectedProductoId = ObjectId.Empty;

        List<Producto> productosFactura = new List<Producto>();

        public Form1()
        {
            InitializeComponent();
            CargarClientes();
            CargarProductos();
            ConfigurarDetalleFactura();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // ===============================
        // CLIENTES
        // ===============================

        private void CargarClientes()
        {
            dgClientes.DataSource = clienteService.GetClientes();
            cmbClientes.DataSource = clienteService.GetClientes();
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Id";
        }

        private void btnClienteGuardar_Click(object sender, EventArgs e)
        {
            clienteService.CrearCliente(txtClienteNombre.Text, txtCRFC.Text);
            LimpiarCliente();
            CargarClientes();
        }

        private void btnClienteActualizar_Click(object sender, EventArgs e)
        {
            if (selectedClienteId != ObjectId.Empty)
            {
                clienteService.ActualizarCliente(selectedClienteId,
                    txtClienteNombre.Text,
                    txtCRFC.Text);

                LimpiarCliente();
                CargarClientes();
            }
        }

        private void btnClienteEliminar_Click(object sender, EventArgs e)
        {
            if (selectedClienteId != ObjectId.Empty)
            {
                clienteService.EliminarCliente(selectedClienteId);
                LimpiarCliente();
                CargarClientes();
            }
        }

        private void dgClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedClienteId = (ObjectId)dgClientes.Rows[e.RowIndex].Cells["Id"].Value;
                txtClienteNombre.Text = dgClientes.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtCRFC.Text = dgClientes.Rows[e.RowIndex].Cells["RFC"].Value.ToString();
            }
        }

        private void LimpiarCliente()
        {
            txtClienteNombre.Clear();
            txtCRFC.Clear();
            selectedClienteId = ObjectId.Empty;
        }

        // ===============================
        // PRODUCTOS
        // ===============================

        private void CargarProductos()
        {
            dgProductos.DataSource = productoService.GetProductos();
            dgProductosDisponibles.DataSource = productoService.GetProductos();
        }

        private void btnProductoGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto.");
                return;
            }

            decimal precio = numericProductoPrecio.Value;

            productoService.CrearProducto(
                txtNombreProducto.Text,
                precio
            );

            MessageBox.Show("Producto guardado correctamente.");

            LimpiarProducto();
            CargarProductos();
        }

        private void btnProductoEliminar_Click(object sender, EventArgs e)
        {
            if (selectedProductoId != ObjectId.Empty)
            {
                productoService.EliminarProducto(selectedProductoId);
                LimpiarProducto();
                CargarProductos();
            }
        }

        private void dgProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedProductoId = (ObjectId)dgProductos.Rows[e.RowIndex].Cells["Id"].Value;
                txtNombreProducto.Text = dgProductos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                // Assign the precio to the numeric control instead of the nombre textbox
                decimal precioVal;
                if (decimal.TryParse(dgProductos.Rows[e.RowIndex].Cells["Precio"].Value.ToString(), out precioVal))
                {
                    numericProductoPrecio.Value = precioVal;
                }
            }
        }

        private void LimpiarProducto()
        {
            txtNombreProducto.Clear();
            numericProductoPrecio.Value = 0;
        }


        // ===============================
        // FACTURACIÓN
        // ===============================

        private void ConfigurarDetalleFactura()
        {
            dgvDetalleFactura.Columns.Add("Nombre", "Producto");
            dgvDetalleFactura.Columns.Add("Precio", "Precio");
            dgvDetalleFactura.Columns.Add("Cantidad", "Cantidad");
            dgvDetalleFactura.Columns.Add("Subtotal", "Subtotal");
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (dgProductosDisponibles.CurrentRow != null)
            {
                string nombre = dgProductosDisponibles.CurrentRow.Cells["Nombre"].Value.ToString();
                decimal precio = Convert.ToDecimal(dgProductosDisponibles.CurrentRow.Cells["Precio"].Value);
                int cantidad = (int)numCantidad.Value;

                decimal subtotal = precio * cantidad;

                dgvDetalleFactura.Rows.Add(nombre, precio, cantidad, subtotal);

                productosFactura.Add(new Producto
                {
                    Nombre = nombre,
                    Precio = precio
                });

                CalcularTotales();
            }
        }

        private void CalcularTotales()
        {
            decimal subtotal = 0;

            foreach (DataGridViewRow row in dgvDetalleFactura.Rows)
            {
                if (row.Cells["Subtotal"].Value != null)
                    subtotal += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }

            decimal iva = subtotal * 0.16m;
            decimal total = subtotal + iva;

            txtSubtotal.Text = subtotal.ToString("0.00");
            txtIVA.Text = iva.ToString("0.00");
            txtTotal.Text = total.ToString("0.00");
        }

        private void btnCrearFactura_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedItem != null && dgvDetalleFactura.Rows.Count > 0)
            {
                facturaService.CrearFactura(
                    cmbClientes.Text,
                    productosFactura
                );

                MessageBox.Show("Factura creada correctamente");

                LimpiarFactura();
            }
        }

        private void LimpiarFactura()
        {
            dgvDetalleFactura.Rows.Clear();
            productosFactura.Clear();
            txtSubtotal.Clear();
            txtIVA.Clear();
            txtTotal.Clear();
            cmbClientes.SelectedIndex = -1;
        }

        private void btnEliminarProductoFactura_Click(object sender, EventArgs e)
        {
            if (dgvDetalleFactura.CurrentRow != null)
            {
                dgvDetalleFactura.Rows.RemoveAt(dgvDetalleFactura.CurrentRow.Index);
                CalcularTotales();
            }
        }

        private void btnCancelarFactura_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
            "¿Seguro que deseas cancelar la factura actual?",
            "Confirmar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                LimpiarFactura();
            }
        }

        private void btnActualizarProducto_Click(object sender, EventArgs e)
        {
            if (selectedProductoId == ObjectId.Empty)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            decimal precio = numericProductoPrecio.Value;

            productoService.ActualizarProducto(
                selectedProductoId,
                txtNombreProducto.Text,
                precio
            );

            MessageBox.Show("Producto actualizado correctamente.");

            LimpiarProducto();
            CargarProductos();
        }

        private void btnProductoLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarProducto();
        }
    }
}

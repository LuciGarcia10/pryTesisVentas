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

namespace pryTesisVentas
{
    public partial class frmLogin : Form
    {
        private bool mostrarContraseña = false;
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            frmIngresar ventanaIngresar = new frmIngresar();
            ventanaIngresar.Show();
        }

        private void btnValidarIngreso_Click(object sender, EventArgs e)
        {
            string usuarioOEmail = txtMail.Text.Trim(); // El textbox donde ingresa su mail o nombre
            string contraIngresada = txtContra.Text.Trim(); // El textbox de la contraseña

            string query = "SELECT id_usuario, nombre, mail, contrasenia, id_rol FROM Usuarios WHERE nombre = @Param OR mail = @Param";

            try
            {
                using (SqlConnection conexion = new SqlConnection(clsConsultas.cadena))
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Param", usuarioOEmail);

                        using (SqlDataReader lector = comando.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                string contraEnBD = lector["contrasenia"].ToString();

                                // Verificamos si la contraseña coincide
                                if (contraEnBD == contraIngresada)
                                {
                                    // 1. CARGAMOS LOS DATOS EN NUESTRA CLASE CLSUSUARIO
                                    ClsUsuario.IdUsuario = Convert.ToInt32(lector["id_usuario"]);
                                    ClsUsuario.UsuarioLogueado = lector["nombre"].ToString();
                                    ClsUsuario.EmailLogueado = lector["mail"].ToString();

                                    // Si querés guardar el rol también, podés traerlo o dejarlo listo

                                    MessageBox.Show("¡Bienvenido/a " + ClsUsuario.UsuarioLogueado + "!", "Acceso exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    // 2. Abrimos el formulario principal o el menú y ocultamos el login
                                    frmInicio principal = new frmInicio();
                                    principal.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Contraseña incorrecta.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("No se encontró una cuenta con ese usuario o correo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSig_Click(object sender, EventArgs e)
        {
            AvanzarPaso2();

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || txtNombre.Text == "Nombre" ||
                string.IsNullOrWhiteSpace(txtApellido.Text) || txtApellido.Text == "Apellido" ||
                string.IsNullOrWhiteSpace(txtMail.Text) || txtMail.Text == "Mail" ||
                string.IsNullOrWhiteSpace(txtContra.Text) || txtContra.Text == "Contraseña")
            {
                MessageBox.Show("Por favor, complete todos los campos.",
                                "Atención",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("¡Registro completado con éxito!");
        }
        private void AvanzarPaso2()
        {
            txtNombre.Visible = false;
            txtApellido.Visible = false;
            txtMail.Visible = false;
            txtContra.Visible = false;
            //lblEstado.Visible = false;
            //progressBarContra.Visible = false;
            pcbContra.Visible = false;

            MessageBox.Show("¡Registro completado con éxito!");
            // 2. Mostrar los nuevos controles del Paso 2 (ej. un cuadro para código de verificación)
            // txtCodigoVerificacion.Visible = true; 

            // 3. Actualizar el indicador de progreso visual
            // Aquí puedes cambiar el color del círculo del PASO 2 en el panel lateral
            //panelPaso1.BackColor = Color.LightGray;
            //panelPaso2.BackColor = Color.FromArgb(0, 168, 132);
        }

        /*private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Esto abrirá el navegador con los términos legales
           // System.Diagnostics.Process.Start("https://tu-sitio-farma.com/terminos");
        }*/

       /* private void txtContra_TextChanged(object sender, EventArgs e)
        {
            int fuerza = txtContra.Text.Length;

            // Usando colores más "vivos" para DigitalFarma
            if (fuerza == 0)
            {
                progressBarContra.Value = 0;
                lblEstado.Text = "";
            }
            else if (fuerza < 4)
            {
                progressBarContra.Value = 30;
                lblEstado.ForeColor = Color.IndianRed;
                lblEstado.Text = "Contraseña insegura";
            }
            else if (fuerza < 8)
            {
                progressBarContra.Value = 60;
                lblEstado.ForeColor = Color.Goldenrod;
                lblEstado.Text = "Contraseña media";
            }
            else
            {
                progressBarContra.Value = 100;
                lblEstado.ForeColor = Color.MediumSeaGreen;
                lblEstado.Text = "Contraseña segura";
            }
        }*/

        private void frmLogin_Load(object sender, EventArgs e)
        {
            // Configuración del PictureBox
            pcbContra.Cursor = Cursors.Hand;
            pcbContra.Click += pcbContra_Click;
            pcbContra.Image = Properties.Resources.show; // ojo abierto

            // Configuración inicial placeholders
            ConfigurarPlaceholder(txtNombre, "Nombre");
            ConfigurarPlaceholder(txtApellido, "Apellido");
            ConfigurarPlaceholder(txtMail, "Mail");
            ConfigurarPlaceholder(txtContra, "Contraseña");
        }
        // Método auxiliar para no repetir código en el Load
        private void ConfigurarPlaceholder(TextBox txt, string texto)
        {
            txt.Text = texto;
            txt.ForeColor = Color.Gray;

            if (texto == "Contraseña")
                txt.UseSystemPasswordChar = false;
        }

        private void txtMail_Enter(object sender, EventArgs e)
        {
            if (txtMail.Text == "Mail")
            {
                txtMail.Text = "";
                txtMail.ForeColor = Color.Black;
            }
        }

        private void txtMail_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMail.Text))
            {
                txtMail.Text = "Mail";
                txtMail.ForeColor = Color.Gray;
            }
        }

        private void txtApellido_Enter(object sender, EventArgs e)
        {
            if (txtApellido.Text == "Apellido")
            {
                txtApellido.Text = "";
                txtApellido.ForeColor = Color.Black;
            }
        }

        private void txtApellido_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                txtApellido.Text = "Apellido";
                txtApellido.ForeColor = Color.Gray;
            }
        }

        private void txtNombre_Enter(object sender, EventArgs e)
        {
            if (txtNombre.Text == "Nombre")
            {
                txtNombre.Text = "";
                txtNombre.ForeColor = Color.Black;
            }
        }

        private void txtNombre_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                txtNombre.Text = "Nombre";
                txtNombre.ForeColor = Color.Gray;
            }
        }

        private void txtContra_Enter(object sender, EventArgs e)
        {
            if (txtContra.Text == "Contraseña")
            {
                txtContra.Text = "";
                txtContra.ForeColor = Color.Black;

                txtContra.UseSystemPasswordChar = true;
                mostrarContraseña = false;
                pcbContra.Image = Properties.Resources.show;
            }
        }

        private void txtContra_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContra.Text))
            {
                txtContra.Text = "Contraseña";
                txtContra.ForeColor = Color.Gray;
                txtContra.UseSystemPasswordChar = false;

                mostrarContraseña = false;
                pcbContra.Image = Properties.Resources.show;
            }
        }

        private void pcbContra_Click(object sender, EventArgs e)
        {
            pcbContra.BackColor = Color.Red; // ← línea de prueba

            if (txtContra.ForeColor == Color.Gray)
                return;

            mostrarContraseña = !mostrarContraseña;

            if (mostrarContraseña)
            {
                txtContra.UseSystemPasswordChar = false;
                pcbContra.Image = Properties.Resources.hide;
            }
            else
            {
                txtContra.UseSystemPasswordChar = true;
                pcbContra.Image = Properties.Resources.show;
            }
        }

        private void frmLogin_Resize(object sender, EventArgs e)
        {
            if (pnlCrearCuenta == null || pnlCreaCuenta == null) return;

            // Asegura que el panel verde quede fijo a la derecha
            pnlCrearCuenta.Dock = DockStyle.Right;

            // Espacio libre a la izquierda del panel verde
            int anchoDisponible = this.ClientSize.Width - pnlCrearCuenta.Width;

            // 1. Centrar el formulario (pnlCreaCuenta) en el área blanca
            pnlCreaCuenta.Left = (anchoDisponible - pnlCreaCuenta.Width) / 2;
            pnlCreaCuenta.Top = (this.ClientSize.Height - pnlCreaCuenta.Height) / 2;

            if (pnlAccesoLogin != null)
            {
                // Se pega al límite izquierdo de pnlCrearCuenta menos su propio ancho y un margen de 20px
                pnlAccesoLogin.Left = pnlCrearCuenta.Left - pnlAccesoLogin.Width - 20;
                pnlAccesoLogin.Top = 20;
            }

            //if (pnlBranding != null && pnlCrearCuenta != null)
            //{
                //pnlBranding.Left = (pnlCrearCuenta.Width - pnlBranding.Width) / 2;
                //pnlBranding.Top = (pnlCrearCuenta.Height - pnlBranding.Height) / 2;
            //}
            
        }

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }









        /* private void txtContra_TextChanged_1(object sender, EventArgs e)
{
    if (txtContra.ForeColor == Color.Gray) return;

    int fuerza = txtContra.Text.Length;

    if (fuerza == 0)
    {
        progressBarContra.Value = 0;
        lblEstado.Text = "";
    }
    else if (fuerza < 4)
    {
        progressBarContra.Value = 30;
        lblEstado.ForeColor = Color.IndianRed;
        lblEstado.Text = "Contraseña insegura";
    }
    else if (fuerza < 8)
    {
        progressBarContra.Value = 60;
        lblEstado.ForeColor = Color.Goldenrod;
        lblEstado.Text = "Contraseña media";
    }
    else
    {
        progressBarContra.Value = 100;
        lblEstado.ForeColor = Color.MediumSeaGreen;
        lblEstado.Text = "Contraseña segura";
    }
}*/
    }
}

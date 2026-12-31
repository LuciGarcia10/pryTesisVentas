using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace pryTesisVentas
{
    public partial class frmIngresar : Form
    {
        public static string RolSesion = "";
        public static string UsuarioSesion = "";
        public static int IdUsuarioSesion { get; set; } = 0;
        public frmIngresar()
        {
            InitializeComponent();
            this.AcceptButton = btnIngresar;

            txtContra.KeyDown -= txtContra_KeyDown;
            txtContra.KeyDown += txtContra_KeyDown;

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string mailIngresado = txtMail.Text.Trim();
            string contraIngresada = txtContra.Text.Trim();

            if (string.IsNullOrWhiteSpace(mailIngresado) || string.IsNullOrWhiteSpace(contraIngresada) ||
                mailIngresado == "Mail" || contraIngresada == "Contraseña")
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }

            int? idUsuarioEncontrado = null;
            string usuarioEncontrado = "";
            string rolEncontrado = "";

            string query = @"SELECT TOP 1 U.id_usuario, U.nombre, R.nombre_rol
                     FROM Usuarios U
                     INNER JOIN Roles R ON U.id_rol = R.id_rol
                     WHERE LOWER(LTRIM(RTRIM(U.mail))) = LOWER(@Mail)
                       AND LTRIM(RTRIM(U.contrasenia)) = @Contra
                       AND U.activo = 1";

            try
            {
                using (SqlConnection conexion = new SqlConnection(clsConsultas.cadena))
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.Add("@Mail", SqlDbType.VarChar, 150).Value = mailIngresado;
                    comando.Parameters.Add("@Contra", SqlDbType.VarChar, 150).Value = contraIngresada;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            if (lector["id_usuario"] != DBNull.Value)
                                idUsuarioEncontrado = Convert.ToInt32(lector["id_usuario"]);

                            usuarioEncontrado = lector["nombre"].ToString().Trim();
                            rolEncontrado = lector["nombre_rol"].ToString().Trim();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar el usuario en la base de datos: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrEmpty(usuarioEncontrado) && !string.IsNullOrEmpty(rolEncontrado))
            {
                ClsSesionActual.IniciarSesion(idUsuarioEncontrado ?? 0, usuarioEncontrado, rolEncontrado);

                frmIngresar.UsuarioSesion = usuarioEncontrado;
                frmIngresar.RolSesion = rolEncontrado;

                ClsAuditoria.Registrar(
                    clsConsultas.cadena,
                    modulo: "Cuenta",
                    accion: "Ingresar",
                    entidad: "Usuario",
                    idRegistro: ClsSesionActual.IdUsuario?.ToString(),
                    detalle: $"Login de usuario {ClsSesionActual.IdUsuario} ({ClsSesionActual.NombreUsuario}) - Rol: {ClsSesionActual.Rol}"
                 );

                if (chkRecordar.Checked)
                {
                    Properties.Settings.Default.UsuarioRecordado = mailIngresado;
                    Properties.Settings.Default.RecordarCredenciales = true;
                }
                else
                {
                    Properties.Settings.Default.UsuarioRecordado = string.Empty;
                    Properties.Settings.Default.RecordarCredenciales = false;
                }
                Properties.Settings.Default.Save();

                frmInicio frm = new frmInicio();
                frm.Show();
                this.Hide();
            }
            else
            {
                ClsAuditoria.Registrar(
                    clsConsultas.cadena,
                    modulo: "Cuenta",
                    accion: "Ingreso fallido",
                    entidad: "Usuario",
                    idRegistro: null,
                    detalle: $"Intento de ingreso fallido para '{mailIngresado}'"
                 );

                MessageBox.Show("Mail o contraseña incorrectos");
            }
        }

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            frmLogin registro = new frmLogin();

            registro.Show();

            this.Hide();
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

        private void txtContra_Enter(object sender, EventArgs e)
        {
            // Cuando el usuario hace clic para escribir, borramos el placeholder
            if (txtContra.Text == "Contraseña")
            {
                txtContra.Text = "";
                txtContra.ForeColor = Color.Black;

                // ACTIVA ENMASCARADO: Muestra los puntitos del sistema al escribir
                txtContra.PasswordChar = '*';
            }
        }

        private void txtContra_Leave(object sender, EventArgs e)
        {
            // Si el usuario sale de la caja de texto y no escribió nada
            if (string.IsNullOrWhiteSpace(txtContra.Text))
            {
                txtContra.Text = "Contraseña";
                txtContra.ForeColor = Color.Gray;

                // DESACTIVA EL ENMASCARADO: Permite que se vuelva a leer la palabra "Contraseña"
                txtContra.PasswordChar = '\0';
            }
        }

        private void frmIngresar_Load(object sender, EventArgs e)
        {
            // Apenas arranca el formulario, le configuramos el asterisco por defecto al cuadro
            // para asegurarnos de que NUNCA muestre texto limpio si se escribe algo.
            txtContra.PasswordChar = '*';
            // Si el sistema recuerda que el usuario tildó el checkbox la última vez:
            if (Properties.Settings.Default.RecordarCredenciales)
            {
                txtMail.Text = Properties.Settings.Default.UsuarioRecordado;
                txtMail.ForeColor = Color.Black; 
                chkRecordar.Checked = true;

                // Le damos el foco directo a la contraseña para que solo tengan que tipear el número
                txtContra.Focus();
                this.AcceptButton = btnIngresar;

                txtContra.KeyDown -= txtContra_KeyDown;
                txtContra.KeyDown += txtContra_KeyDown;

            }
        }

        private void txtContra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnIngresar.PerformClick();
            }
        }


        private void lnkOlvidasteContraseña_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmRecuperarContraseña frmRecuperar = new frmRecuperarContraseña();
            frmRecuperar.ShowDialog();
        }

        private void frmIngresar_Resize(object sender, EventArgs e)
        {
            // Obtiene el límite donde comienza el panel verde de la derecha
            int anchoZonaBlanca = pnlIngresar.Left; 

            // Centra pnlLogin horizontalmente en el área blanca y verticalmente en el formulario
            pnlIngresa.Left = (anchoZonaBlanca - pnlIngresa.Width) / 2;
            pnlIngresa.Top = (this.ClientSize.Height - pnlIngresa.Height) / 2;
        }

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

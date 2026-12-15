using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTesisVentas
{
    public class ClsNavegacion
    {
        public static ClsNavegacion Actual { get; } = new ClsNavegacion();

        private Form _formularioActual;

        public void Ir(Form nuevoFormulario)
        {
            if (nuevoFormulario == null) return;

            if ((nuevoFormulario is FrmAuditorias || nuevoFormulario is frmEstadisticas) &&
                frmIngresar.RolSesion != "Administrador")
            {
                MessageBox.Show(
                    "No tiene los permisos necesarios para acceder a este módulo.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                nuevoFormulario.Dispose();
                return;
            }

            // Si ya hay un formulario activo y no es el mismo, lo cerramos
            if (_formularioActual != null && !_formularioActual.IsDisposed)
            {
                Form anterior = _formularioActual;
                _formularioActual = nuevoFormulario;

                nuevoFormulario.StartPosition = FormStartPosition.CenterScreen;
                nuevoFormulario.Show();

                anterior.Close();
                return;
            }

            _formularioActual = nuevoFormulario;
            nuevoFormulario.StartPosition = FormStartPosition.CenterScreen;
            nuevoFormulario.Show();
        }
        public static void AplicarPermisosMenu(Control pnlEstadisticas, Control pnlAuditoria)
        {
            bool esAdmin = frmIngresar.RolSesion == "Administrador";

            if (pnlEstadisticas != null)
                pnlEstadisticas.Visible = esAdmin;

            if (pnlAuditoria != null)
                pnlAuditoria.Visible = esAdmin;
        }
    }


}

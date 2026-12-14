using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryTesisVentas
{
    public static class ClsSesionActual
    {
        public static int? IdUsuario { get; set; }
        public static string NombreUsuario { get; set; } = "Invitado";
        public static string Rol { get; set; } = string.Empty;

        public static void IniciarSesion(int idUsuario, string nombreUsuario, string rol)
        {
            IdUsuario = idUsuario;
            NombreUsuario = string.IsNullOrWhiteSpace(nombreUsuario) ? "Usuario" : nombreUsuario.Trim();
            Rol = rol ?? string.Empty;
        }

        public static void CerrarSesion()
        {
            IdUsuario = null;
            NombreUsuario = "Invitado";
            Rol = string.Empty;
        }
    }
}

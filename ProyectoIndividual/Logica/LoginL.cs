using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoIndividual.Logica
{
    public class LoginL
    {
        private readonly LoginD loginD = new LoginD();

        public Usuario ValidarLogin(Usuario usuario)
        {
            return loginD.ValidarLogin(usuario);
        }

        public void RegistrarInicioSesion(string email)
        {
            try
            {
                loginD.ActualizarUltimoAcceso(email);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al registrar inicio de sesión: " + ex.Message);
            }
        }
    }
}
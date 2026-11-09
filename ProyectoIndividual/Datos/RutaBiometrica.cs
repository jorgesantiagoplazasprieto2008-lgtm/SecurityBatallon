using System;
using System.Configuration;
using System.IO;
using System.Web;

namespace ProyectoIndividual.Datos
{
    public static class RutaBiometrica
    {
        public static string RutaCapturas
        {
            get
            {
                string configuredPath = ConfigurationManager.AppSettings["CapturasFacialesPath"];
                if (!string.IsNullOrWhiteSpace(configuredPath))
                {
                    string expandedPath = Environment.ExpandEnvironmentVariables(configuredPath.Trim());
                    if (!Path.IsPathRooted(expandedPath))
                    {
                        throw new ConfigurationErrorsException(
                            "CapturasFacialesPath debe ser una ruta absoluta.");
                    }

                    return Path.GetFullPath(expandedPath);
                }

                string applicationRoot = HttpContext.Current?.Server.MapPath("~/")
                    ?? AppDomain.CurrentDomain.BaseDirectory;
                return Path.GetFullPath(Path.Combine(applicationRoot, "CapturasFaciales"));
            }
        }
    }
}

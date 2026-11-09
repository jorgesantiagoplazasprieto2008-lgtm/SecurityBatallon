using System;
using System.IO;
using System.Web;
using System.Web.SessionState;
using ProyectoIndividual.Datos;

namespace ProyectoIndividual.Vista
{
    public sealed class ImagenBiometrica : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable => true;

        public void ProcessRequest(HttpContext context)
        {
            if (context.Session?["Usuario"] == null)
            {
                context.Response.StatusCode = 401;
                context.Response.SuppressContent = true;
                return;
            }

            string identity = context.Request.QueryString["id"];
            string fileName = context.Request.QueryString["file"];
            if (!IsSafeSegment(identity) || !IsSafeImageName(fileName))
            {
                context.Response.StatusCode = 404;
                context.Response.SuppressContent = true;
                return;
            }

            string captureRoot = Path.GetFullPath(RutaBiometrica.RutaCapturas);
            string rootPrefix = captureRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            string imagePath = Path.GetFullPath(Path.Combine(captureRoot, identity, fileName));
            if (!imagePath.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase) || !File.Exists(imagePath))
            {
                context.Response.StatusCode = 404;
                context.Response.SuppressContent = true;
                return;
            }

            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
            context.Response.AppendHeader("X-Content-Type-Options", "nosniff");
            context.Response.ContentType = Path.GetExtension(imagePath).Equals(".png", StringComparison.OrdinalIgnoreCase)
                ? "image/png"
                : "image/jpeg";
            context.Response.TransmitFile(imagePath);
        }

        private static bool IsSafeSegment(string value)
        {
            return !string.IsNullOrWhiteSpace(value)
                && value != "."
                && value != ".."
                && string.Equals(value, Path.GetFileName(value), StringComparison.Ordinal);
        }

        private static bool IsSafeImageName(string value)
        {
            if (string.IsNullOrWhiteSpace(value)
                || !string.Equals(value, Path.GetFileName(value), StringComparison.Ordinal))
            {
                return false;
            }

            string extension = Path.GetExtension(value);
            return extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".png", StringComparison.OrdinalIgnoreCase);
        }
    }
}

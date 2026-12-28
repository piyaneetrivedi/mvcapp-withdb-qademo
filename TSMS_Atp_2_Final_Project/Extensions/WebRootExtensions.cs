using System.IO;
using Microsoft.AspNetCore.Hosting;

namespace TSMS_Atp_2_Final_Project.Extensions
{
    public static class WebRootExtensions
    {
        /// <summary>
        /// Replacement of Server.MapPath / Request.MapPath for "~/..." application paths:
        /// the files the application serves and stores (Content/...) live under wwwroot.
        /// </summary>
        public static string MapPath(this IWebHostEnvironment env, string virtualPath)
        {
            string relative = (virtualPath ?? string.Empty).TrimStart('~').TrimStart('/', '\\');
            return Path.Combine(env.WebRootPath, relative.Replace('/', Path.DirectorySeparatorChar));
        }
    }
}

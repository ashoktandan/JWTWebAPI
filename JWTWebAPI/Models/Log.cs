using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace JWTWebAPI.Models
{
    public class Log
    {
        public static void Write(string message)
        {
            try
            {
                string path = System.Web.Hosting.HostingEnvironment.MapPath("~/Logs/log.txt");
                if (!File.Exists(path))
                {
                    Directory.CreateDirectory(System.Web.Hosting.HostingEnvironment.MapPath("~/Logs"));
                    File.Create(path).Close();
                }
                using (StreamWriter sw = File.AppendText(path))
                {
                    sw.WriteLine(DateTime.Now.ToString() + ": " + message);
                    sw.Close();
                }
            }
            catch (Exception ex)
            {
                // ignored
            }
        }
    }
}

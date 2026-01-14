using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace APIBIBLE.Controllers
{

    public class Mdp
    {

        public static string GetMd5Hash(MD5 md5Hash, string input)
        {
            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }
    }

    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {


        private readonly ILogger<LoginController> _logger;

        public LoginController(ILogger<LoginController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetUser/{pseudo}/{pass}")]
        public bool Get(string pseudo, string pass)
        {
            string source = "2805";

            string hash;
            using (MD5 md5Hash = MD5.Create())
            {
                hash = Mdp.GetMd5Hash(md5Hash, source);

            }



            if (pseudo == "Boinali" && pass == hash)
            {
                return true;
            }

            return false;
        }


    }

}

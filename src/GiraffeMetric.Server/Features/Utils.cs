using System.Text.Json;
using Org.BouncyCastle.Crypto.Digests;

namespace GiraffeMetric.Server.Features
{
    public static class Utils
    {
        public static string GetWhirlpoolHash(string inputString)
        {
            WhirlpoolDigest whirlpool = new WhirlpoolDigest();
            whirlpool.BlockUpdate(System.Text.Encoding.UTF8.GetBytes(inputString));
            var hashOut = new byte[whirlpool.GetDigestSize()];
            whirlpool.DoFinal(hashOut);
            return Convert.ToHexString(hashOut);
        }

        public static T GetRequestObject<T>(HttpContext httpContext)
        {
            return JsonSerializer.Deserialize<T>(Utils.GetRequestObjectAsString(httpContext));
        }

        public static string GetRequestObjectAsString(HttpContext httpContext)
        {
            string bodyBytes = null;

            using (StreamReader streamReader = new StreamReader(httpContext.Request.Body))
            {
                bodyBytes = streamReader.ReadToEndAsync().Result;
            }

            int indexOfLastCloseCurlyBrace = bodyBytes.LastIndexOf('}');
            bodyBytes = indexOfLastCloseCurlyBrace > 0 ? bodyBytes.Substring(0, indexOfLastCloseCurlyBrace + 1) : bodyBytes;
            return bodyBytes;
        }
    }
}
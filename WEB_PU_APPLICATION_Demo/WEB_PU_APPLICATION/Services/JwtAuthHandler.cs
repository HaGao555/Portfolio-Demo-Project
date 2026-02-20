using System;
using System.IdentityModel.Tokens;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Configuration;
using System.ServiceModel.Security.Tokens;
using System.Xml;
using System.Linq;

public class JwtAuthHandler : DelegatingHandler
{
    private static string SecretKey = ConfigurationManager.AppSettings["JwtSecretKey"];
    private XmlReader tokenString;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Headers.Authorization != null && request.Headers.Authorization.Scheme == "Bearer")
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            try
            {
                var keyBytes = Encoding.UTF8.GetBytes(SecretKey);
                var securityToken = new BinarySecretSecurityToken(keyBytes);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    AllowedAudience = null,
                    SigningToken = securityToken
                };

                string tokenString = request.Headers.Authorization.Parameter;
                SecurityToken token = tokenHandler.ReadToken(tokenString);

                var identities = tokenHandler.ValidateToken(token);
                var principal = new ClaimsPrincipal(identities.First());
                Thread.CurrentPrincipal = principal;
                if (HttpContext.Current != null)
                {
                    HttpContext.Current.User = principal;
                }

            }
            catch (Exception ex)
            {
                return request.CreateResponse(System.Net.HttpStatusCode.Unauthorized, "Invalid Token: " + ex.Message);
            }
        }

        return await base.SendAsync(request, cancellationToken);
    }

}

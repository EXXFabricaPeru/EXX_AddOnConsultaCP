using AddOnConsultaCP.Entities;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using RestSharp;

namespace AddOnConsultaCP.Framework
{
    public class SUNAT
    {
        public static string GenerarToken()
        {
            try
            {
                try
                {
                    ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

                    var client = new RestClient("https://api-seguridad.sunat.gob.pe");
                    var request = new RestRequest($"/v1/clientesextranet/{Globals.CONF.UEXXCLID}/oauth2/token/", Method.POST);

                    request.AddHeader("Content-Type", "application/x-www-form-urlencoded");

                    request.AddParameter("grant_type", "client_credentials");
                    request.AddParameter("scope", "https://api.sunat.gob.pe/v1/contribuyente/contribuyentes");
                    request.AddParameter("client_id", Globals.CONF.UEXXCLID);
                    request.AddParameter("client_secret", Globals.CONF.UEXXCLSE);

                    var rsp = client.Execute(request);

                    if (rsp.StatusCode != HttpStatusCode.OK)
                        throw new ApplicationException("Error obteniendo token SUNAT: " + rsp.Content);

                    var tokenResponse = JsonConvert.DeserializeObject<TOKEN_SUNAT>(rsp.Content);
                    return tokenResponse.access_token;
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static T ConsultarDocumento<T>(SEND_SUNAT osunat)
        {
        band:
            try
            {
                if (string.IsNullOrEmpty(Globals.SUNAT_TOKEN)) Globals.SUNAT_TOKEN = GenerarToken();

                string json = JsonConvert.SerializeObject(osunat);
                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

                var client = new RestClient("https://api.sunat.gob.pe");
                var request = new RestRequest($"/v1/contribuyente/contribuyentes/{Globals.CONF.UEXXRUC}/validarcomprobante", Method.POST);

                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Authorization", $"Bearer {Globals.SUNAT_TOKEN}");

                request.AddJsonBody(json);

                var rsp = client.Execute(request);

                if (rsp.StatusCode == HttpStatusCode.NotFound)
                    throw new Exception("No se logró obtener respuesta del servicio de SUNAT.");

                if (rsp.StatusCode == HttpStatusCode.Unauthorized)
                {
                    Globals.SUNAT_TOKEN = GenerarToken();
                    goto band;
                }

                if (rsp.StatusCode != HttpStatusCode.OK)
                    throw new ApplicationException(rsp.Content);

                return JsonConvert.DeserializeObject<T>(rsp.Content);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
    }
}

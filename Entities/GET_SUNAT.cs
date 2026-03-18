using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddOnConsultaCP.Entities
{
    public class GET_SUNAT
    {
        [JsonProperty("success")] public bool success { get; set; }
        [JsonProperty("message")] public string message { get; set; }
        [JsonProperty("data")] public detalle data { get; set; }
    }

    public class detalle
    {
        [JsonProperty("estadoCp")] public string estadoCp { get; set; }
        [JsonProperty("estadoRuc")] public string estadoRuc { get; set; }
        [JsonProperty("condDomiRuc")] public string condDomiRuc { get; set; }
    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddOnConsultaCP.Entities
{
    [SAPEntityName("U_EXX_LOCP_CONF")]
    public class UEXXLOCPCONF
    {
        [JsonProperty("Code"), SAPKey] public string Code { get; set; }
        [JsonProperty("U_EXX_RUC")] public string UEXXRUC { get; set; } //RUC con el que se consulta, a este RUC dene estar inscrito el client y secret
        [JsonProperty("U_EXX_CLID")] public string UEXXCLID { get; set; } //Client id
        [JsonProperty("U_EXX_CLSE")] public string UEXXCLSE { get; set; } //Client secret
    }
}

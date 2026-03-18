using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddOnConsultaCP.Modules.DocumentoCompra
{
    public class Events
    {
        public static void ItemPressed(ref ItemEvent pVal, Form oForm, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                if (pVal.BeforeAction && Globals.existeConf)
                {
                    switch (pVal.ItemUID)
                    {
                        case "BTCONSUNAT":
                            Main.ConsultarEstadoSUNAT(pVal, oForm, out BubbleEvent); break;
                    }
                }
            }
            catch (Exception ex)
            {
                oForm.Freeze(false);
                BubbleEvent = false;
                throw ex;
            }
            finally
            {
                GC.Collect();
            }
        }
    }
}

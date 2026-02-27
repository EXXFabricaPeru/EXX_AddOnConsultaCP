using AddOnConsultaCP.Entities;
using AddOnConsultaCP.Framework;
using SAPbobsCOM;
using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddOnConsultaCP.Modules.Configuracion
{
    public class Main
    {
        public static void LoadForm()
        {
            SAPbouiCOM.Form oForm = default(SAPbouiCOM.Form);
            try
            {
                oForm = Globals.SBO_Application.Forms.Item("EXX_SUNAT_CONF");
                Globals.SBO_Application.MessageBox("El formulario ya se encuentra abierto.");
            }
            catch
            {
                SAPbouiCOM.FormCreationParams fcp = default(SAPbouiCOM.FormCreationParams);
                fcp = (SAPbouiCOM.FormCreationParams)Globals.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_FormCreationParams);
                fcp.BorderStyle = SAPbouiCOM.BoFormBorderStyle.fbs_Sizable;
                fcp.FormType = "EXX_SUNAT_CONF";
                fcp.UniqueID = "EXX_SUNAT_CONF";
                string FormName = "\\SetupFields\\Forms\\SRF_EXX_SUNAT_CONF.srf";
                fcp.XmlData = Globals.LoadFromXML(ref FormName);
                oForm = Globals.SBO_Application.Forms.AddEx(fcp);
                int centerX = (Globals.SBO_Application.Desktop.Width - oForm.Width) / 2;
                int centerY = ((Globals.SBO_Application.Desktop.Height - Convert.ToInt32(Globals.SBO_Application.Desktop.Height * 0.15)) - oForm.Height) / 2;
                oForm.Left = centerX;
                oForm.Top = centerY;

                SAPbouiCOM.Folder oFolder = (SAPbouiCOM.Folder)oForm.Items.Item("Item_1").Specific;
                oFolder.Select();

                bool MultiBranch = false;
                if (Globals.IsHana())
                {
                    Globals.Query = Properties.Resources.HANA_ConsultaRUCxSucursal;
                    Globals.RunQuery(Globals.Query);
                    if (Globals.oRec.RecordCount > 0)
                        MultiBranch = true;

                    if (MultiBranch) Globals.Query = Properties.Resources.HANA_ConsultaRUCxSucursal;
                    else Globals.Query = Properties.Resources.HANA_ConsultaRUC_OADM;
                }
                else
                {
                    Globals.Query = Properties.Resources.HANA_ConsultaRUCxSucursal;
                    Globals.RunQuery(Globals.Query);
                    if (Globals.oRec.RecordCount > 0)
                        MultiBranch = true;

                    if (MultiBranch) Globals.Query = Properties.Resources.SQL_ConsultaRUCxSucursal;
                    else Globals.Query = Properties.Resources.SQL_ConsultaRUC_OADM;
                }
                Globals.LlenarCombo(oForm, "cbRUC", Globals.Query, false, "");
                Globals.Release(Globals.oRec);

                if (Globals.existeConf)
                {
                    if (Globals.IsHana())
                        Globals.Query = Properties.Resources.HANA_ObtenerConfiguracion;
                    else
                        Globals.Query = Properties.Resources.SQL_ObtenerConfiguracion;
                    Globals.RunQuery(Globals.Query);
                    if (Globals.oRec.RecordCount == 0)
                        Globals.existeConf = false;

                    ((SAPbouiCOM.ComboBox)oForm.Items.Item("cbRUC").Specific).Select(Globals.CONF.UEXXRUC, BoSearchKey.psk_ByValue);
                    ((SAPbouiCOM.EditText)oForm.Items.Item("etClient").Specific).Value = Globals.CONF.UEXXCLID;
                    ((SAPbouiCOM.EditText)oForm.Items.Item("etSecret").Specific).Value = Globals.CONF.UEXXCLSE;
                    Modules.Configuracion.Main.ValidaConfig(Globals.CONF);
                }
                else
                {
                    ((SAPbouiCOM.EditText)oForm.Items.Item("etClient").Specific).Value = string.Empty;
                    ((SAPbouiCOM.EditText)oForm.Items.Item("etSecret").Specific).Value = string.Empty;
                }
            }
            oForm.Refresh();
            oForm.Visible = true;
        }

        public static bool ValidaConfig(UEXXLOCPCONF CONF)
        {
            try
            {
                if (string.IsNullOrEmpty(CONF.UEXXRUC)) throw new Exception("Dele seleccionar un RUC con el cual se consultará a SUNAT");
                if (string.IsNullOrEmpty(CONF.UEXXCLID)) throw new Exception("Debe ingresar el ClientId obtenido desde el portal de SUNAT");
                if (string.IsNullOrEmpty(CONF.UEXXCLSE)) throw new Exception("Debe ingresar el ClientSecret obtenido desde el portal de SUNAT");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return true;
        }

        public static void GuardarConfig(ItemEvent pVal, Form oForm, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {

                if (((SAPbouiCOM.ComboBox)oForm.Items.Item("cbRUC").Specific).Selected == null) throw new Exception("Dele seleccionar un RUC con el cual se consultará a SUNAT");

                UEXXLOCPCONF CONFTEMP = new UEXXLOCPCONF();
                CONFTEMP.Code = "01";
                CONFTEMP.UEXXRUC = ((SAPbouiCOM.ComboBox)oForm.Items.Item("cbRUC").Specific).Selected.Value;
                CONFTEMP.UEXXCLID = ((SAPbouiCOM.EditText)oForm.Items.Item("etClient").Specific).Value;
                CONFTEMP.UEXXCLSE = ((SAPbouiCOM.EditText)oForm.Items.Item("etSecret").Specific).Value;
                ValidaConfig(CONFTEMP);

                if (Globals.existeConf) SAPSDK.ActualizarSunatConf(CONFTEMP);
                else SAPSDK.GuardarSunatConf(CONFTEMP);

                Globals.existeConf = true;
                Globals.CONF = CONFTEMP;
                Setup.ValidarVersion();
                Menu.LoadMenu();
                Globals.SuccessMessage("Configuración guardada satisfactoriamente.");
            }
            catch (Exception ex)
            {
                BubbleEvent = false;
                throw ex;
            }
        }

        public static void CerrarFormulario(ItemEvent pVal, Form oForm, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                if (!Globals.existeConf)
                {
                    int seleccion = Globals.SBO_Application.MessageBox($"Si no guarda una configuración el {Globals.AddOnName} no podrá iniciar los módulos principales. ¿Continuar cerrando?", 1, "Si", "No");
                    if (seleccion != 1)
                        BubbleEvent = false;
                }
            }
            catch (Exception ex)
            {
                BubbleEvent = false;
                throw ex;
            }
        }
    }
}

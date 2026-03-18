using AddOnConsultaCP.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application = SAPbouiCOM.Framework.Application;

namespace AddOnConsultaCP
{
    public static class Globals
    {
        public static RevalMain Addon;
        public static String ShortName = "(EXX)";
        public static string AddOnName = "AddOn Consuta Sunat";
        public static string AddOnVersion = "1.0.0.1";
        public static int continuar = -1;
        public static string Query = null;
        public static SAPbobsCOM.Recordset oRec = default(SAPbobsCOM.Recordset);
        public static SAPbouiCOM.Application SBO_Application = Application.SBO_Application;
        public static SAPbobsCOM.Company oCompany;
        public static int sErrCode;
        public static string sErrMsg = null;
        public static bool existeConf = false;
        public static Application oApp;
        public static string configPath = AppDomain.CurrentDomain.BaseDirectory + "/SetupFields/";
        public static UEXXLOCPCONF CONF;
        public static string SUNAT_TOKEN = string.Empty;
        public static List<string> DocumentosValidos = new List<string> {"01", "02", "03", "04","07", "08", "23"};

        public static string LoadFromXML(ref string FileName)
        {
            System.Xml.XmlDocument oXmlDoc = null;
            string sPath = null;
            oXmlDoc = new System.Xml.XmlDocument();
            sPath = System.Windows.Forms.Application.StartupPath;
            oXmlDoc.Load(sPath + FileName);
            return (oXmlDoc.InnerXml);
        }

        public static List<T> ReadJson<T>(string FileName) where T : class, new()
        {
            try
            {
                if (System.IO.File.Exists(configPath + FileName))
                {
                    string jsonContent = System.IO.File.ReadAllText(configPath + FileName);
                    JArray contentArray = JArray.Parse(jsonContent);
                    return contentArray.ToObject<List<T>>();
                }
                else
                    throw new Exception($"Archivo {FileName} no encontrado.");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static SAPbobsCOM.Recordset RunQuery(string query)
        {
            try
            {
                oRec = (SAPbobsCOM.Recordset)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRec.DoQuery(query);

                return oRec;
            }
            catch (Exception ex)
            {
                MessageBox(ex.Message);
                return null;
            }
        }

        public static void StartTransaction()
        {
            try
            {
                oCompany.StartTransaction();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static bool InTransaction()
        {
            try
            {
                return oCompany.InTransaction;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static void CommitTransaction()
        {
            try
            {
                oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static void RollBackTransaction()
        {
            try
            {
                if (oCompany.InTransaction)
                {
                    oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static object Release(object objeto)
        {
            if (objeto != null)
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(objeto);
                Query = null;
                GC.Collect();
            }
            return null;
        }

        public static void ErrorMessage(String msg)
        {
            SBO_Application.SetStatusBarMessage(ShortName + ": " + msg, SAPbouiCOM.BoMessageTime.bmt_Short);
        }

        public static void InformationMessage(String msg)
        {
            SBO_Application.SetStatusBarMessage(ShortName + ": " + msg, SAPbouiCOM.BoMessageTime.bmt_Short, false);
        }

        public static void SuccessMessage(String msg)
        {
            SBO_Application.SetStatusBarMessage(ShortName + ": " + msg, SAPbouiCOM.BoMessageTime.bmt_Short, false);
        }
        public static void SuccessMessage2(String msg)
        {
            SBO_Application.StatusBar.SetText(ShortName + ": " + msg, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
        }

        public static void MessageBox(String msg)
        {
            SBO_Application.MessageBox(msg);
        }

        public static void LoadForm(String Frm)
        {
            SAPbouiCOM.MenuItem menu = SBO_Application.Menus.Item("47616");
            try
            {
                if (menu.SubMenus.Count > 0)
                {
                    for (int i = 0; i < menu.SubMenus.Count; i++)
                    {
                        if (menu.SubMenus.Item(i).String.Contains(Frm))
                        {
                            menu.SubMenus.Item(i).Activate();
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SBO_Application.SetStatusBarMessage("ERROR: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Long, true);
            }
        }

        public static bool IsHana()
        {
            try
            {
                if (Globals.oCompany.DbServerType == (SAPbobsCOM.BoDataServerTypes)9)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                Globals.SBO_Application.MessageBox(ex.Message);
                return false;
            }
        }

        public static void LlenarCombo(SAPbouiCOM.Form oForm, string ncombo, string qcombo, bool optLinea, string valLinea)
        {
            SAPbouiCOM.ComboBox oCombo = (SAPbouiCOM.ComboBox)oForm.Items.Item(ncombo).Specific;
            Globals.RunQuery(qcombo);
            Globals.oRec.MoveFirst();

            while (oCombo.ValidValues.Count > 0)
            {
                oCombo.ValidValues.Remove(0, SAPbouiCOM.BoSearchKey.psk_Index);
            }

            if (optLinea) { oCombo.ValidValues.Add(valLinea, valLinea); }

            while (!Globals.oRec.EoF)
            {
                oCombo.ValidValues.Add(Globals.oRec.Fields.Item(0).Value.ToString(), Globals.oRec.Fields.Item(1).Value.ToString());
                Globals.oRec.MoveNext();
            }
            if (oCombo.ValidValues.Count > 0) oCombo.Select(0, SAPbouiCOM.BoSearchKey.psk_Index);
            Globals.Release(oCombo);
            Globals.Release(Globals.oRec);
        }

        public static DateTime convertStringToDateFormatB1(string date, string format)
        {
            try
            {
                DateTime resultado;
                if (DateTime.TryParseExact(date,
                                           format,
                                           System.Globalization.CultureInfo.InvariantCulture,
                                           System.Globalization.DateTimeStyles.None,
                                           out resultado)) ;

                return resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                GC.Collect();
            }
        }
    }
}

using AddOnConsultaCP.Entities;
using AddOnConsultaCP.Framework;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AddOnConsultaCP
{
    public static class Setup
    {
        public static void CargarConfiguracion()
        {
            try
            {
                Globals.existeConf = false;
                if (Globals.IsHana())
                    Globals.Query = Properties.Resources.HANA_ValidarTabla;
                else
                    Globals.Query = Properties.Resources.SQL_ValidarTabla;

                Globals.Query = string.Format(Globals.Query, Globals.oCompany.CompanyDB, "@EXX_LOCP_CONF");
                Globals.RunQuery(Globals.Query);

                if (Globals.oRec.RecordCount == 0)
                {
                    Globals.Release(Globals.oRec);
                    Globals.InformationMessage($"No existe tabla 'EXX_LOCP_CONF', se creará la tabla para cargar la configuración inicial del {Globals.AddOnName}");
                    CreateTablesConf();
                    CreateFieldsConf();
                    for (int i = Globals.SBO_Application.Forms.Count - 1; i >= 0; i--)
                    {
                        SAPbouiCOM.Form oForm = Globals.SBO_Application.Forms.Item(i);

                        if (oForm.Modal)
                            oForm.Items.Item("1").Click();
                    }
                    Globals.InformationMessage($"Creación de tabla de configuración terminó correctamente, por favor llene la configuración inicial del {Globals.AddOnName} en: Modulos > Gestión > Inicialización sistema > EXX - Configuración Consulta SUNAT");
                }
                else
                {
                    Globals.Release(Globals.oRec);
                    if (Globals.IsHana())
                        Globals.Query = Properties.Resources.HANA_ObtenerConfiguracion;
                    else
                        Globals.Query = Properties.Resources.SQL_ObtenerConfiguracion;
                    Globals.RunQuery(Globals.Query);
                    if (Globals.oRec.RecordCount > 0)
                    {
                        Globals.oRec.MoveFirst();
                        UEXXLOCPCONF CONFTEMP = new Entities.UEXXLOCPCONF();
                        CONFTEMP.Code = Globals.oRec.Fields.Item("Code").Value.ToString();
                        CONFTEMP.UEXXRUC = Globals.oRec.Fields.Item("U_EXX_RUC").Value.ToString();
                        CONFTEMP.UEXXCLID = Globals.oRec.Fields.Item("U_EXX_CLID").Value.ToString();
                        CONFTEMP.UEXXCLSE = Globals.oRec.Fields.Item("U_EXX_CLSE").Value.ToString();
                        if (Modules.Configuracion.Main.ValidaConfig(CONFTEMP))
                        {
                            Globals.CONF = new UEXXLOCPCONF();
                            Globals.CONF = CONFTEMP;
                            Globals.existeConf = true;
                        }
                        return;
                    }
                    Globals.InformationMessage($"Por favor llene la configuración inicial del {Globals.AddOnName} en: Modulos > Gestión > Inicialización sistema > EXX - Configuración Consulta SUNAT");
                }
            }
            catch (Exception ex)
            {
                Globals.MessageBox(ex.Message);
                Globals.existeConf = false;
            }
            finally
            {
                Globals.Release(Globals.oRec);
            }
        }

        public static void ValidarVersion()
        {
            try
            {
                List<UEXXSETUP> SetupList = SAPSDK.ConsultarSetup();

                var setup = SetupList.FirstOrDefault(x => x.U_EXX_ADDN == Assembly.GetEntryAssembly().GetName().Name);
                Version actual = new Version(Assembly.GetEntryAssembly().GetName().Version.ToString());

                if (setup == null)
                {
                    string Code = string.Empty;
                    if (SetupList.Count == 0)
                        Code = "01";
                    else
                        Code = Convert.ToInt32(SetupList.Max(x => Convert.ToInt32(x.Code)) + 1).ToString().PadLeft(2, '0');
                    setup = new UEXXSETUP
                    {
                        Code = Code,
                        Name = Code,
                        U_EXX_ADDN = Assembly.GetEntryAssembly().GetName().Name,
                        U_EXX_VERS = Assembly.GetEntryAssembly().GetName().Version.ToString()
                    };

                    SAPSDK.RegistrarSetup(setup);
                }
                else
                {
                    Version configurado = new Version(setup.U_EXX_VERS);
                    int comparison = actual.CompareTo(configurado);
                    if (comparison != 0)
                    {
                        if (comparison > 0)
                        {
                            setup.U_EXX_VERS = actual.ToString();
                            SAPSDK.ActualizarSETUP(setup);
                        }
                        else
                        {
                            throw new Exception("La versión del servicio que se está ejecutando es inferior a la versión configurada en SAP, no se habilitará los módulos del Addon.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void CreateTablesConf()
        {
            try
            {
                var ContentList = Globals.ReadJson<UserTablesMd>("TablesConf.json");
                foreach (UserTablesMd table in ContentList)
                {
                    if (SAPSDK.CrearTabla(table))
                        Globals.InformationMessage($"TABLA ({table.TableName}): creado correctamente.");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void CreateFieldsConf()
        {
            try
            {
                var ContentList = Globals.ReadJson<UserFieldsMd>("FieldsConf.json");
                foreach (UserFieldsMd field in ContentList)
                {
                    if (SAPSDK.CrearCampo(field))
                        Globals.InformationMessage($"CAMPO ({field.Name}): creado correctamente.");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

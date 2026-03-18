using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddOnConsultaCP
{
    public class RevalMain
    {
        public RevalMain()
        {
            try
            {
                Connect.SetApplication();
                Connect.ConnectToCompany();
                Globals.SBO_Application.AppEvent += new _IApplicationEvents_AppEventEventHandler(SBO_Application_AppEvent);
                Menu.LoadMenu();
                Setup.CargarConfiguracion();

                if (!Globals.existeConf)
                    Setup.ValidarVersion();

                Menu.LoadMenu();
                Globals.SBO_Application.MenuEvent += new _IApplicationEvents_MenuEventEventHandler(SBO_Application_MenuEvent);
                Globals.SBO_Application.ItemEvent += new _IApplicationEvents_ItemEventEventHandler(SBO_Application_ItemEvent);
                Globals.SBO_Application.FormDataEvent += new SAPbouiCOM._IApplicationEvents_FormDataEventEventHandler(SBO_Application_FormDataEvent);
                Globals.SBO_Application.StatusBar.SetText(Globals.AddOnName + " v." + Globals.AddOnVersion + " Conectada con éxito.", SAPbouiCOM.BoMessageTime.bmt_Short, (SAPbouiCOM.BoStatusBarMessageType)SAPbouiCOM.BoStatusBarMessageType.smt_Success);
                Globals.oApp.Run();
            }
            catch (Exception ex)
            {
                Globals.ErrorMessage(ex.Message);
            }
        }

        #region Events Modules
        private void SBO_Application_MenuEvent(ref MenuEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                SAPbouiCOM.Form oForm;
                if (!pVal.BeforeAction)
                {
                    switch (pVal.MenuUID)
                    {
                        case "EXX_SUNAT_CONF":
                            Modules.Configuracion.Main.LoadForm();
                            break;
                        case "1281": //Buscar
                        case "1282": //Nuevo
                            oForm = Globals.SBO_Application.Forms.ActiveForm;
                            switch (oForm.TypeEx)
                            {
                                case "141":     //Factura de compra
                                case "181":     //Nota de credito
                                case "60092":   //Factura de reserva
                                case "65301":   //Factura de Anticipo
                                case "65306":   //Nota de debito
                                    Modules.DocumentoCompra.Main.FormMode(pVal, ref oForm);
                                    break;
                            }
                            break;
                        case "1304": //Actualizar
                            oForm = Globals.SBO_Application.Forms.ActiveForm;
                            switch (oForm.TypeEx)
                            {
                                case "141":     //Factura de compra
                                case "181":     //Nota de credito
                                case "60092":   //Factura de reserva
                                case "65301":   //Factura de Anticipo
                                case "65306":   //Nota de debito
                                    Modules.DocumentoCompra.Main.FormOK(ref oForm);
                                    break;
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Globals.ErrorMessage(ex.Message);
            }
        }

        private void SBO_Application_ItemEvent(string FormUID, ref ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            if (pVal.FormTypeEx != "0")
            {
                try
                {
                    SAPbouiCOM.Form oForm = Globals.SBO_Application.Forms.Item(pVal.FormUID);
                    switch (pVal.FormTypeEx)
                    {
                        case "EXX_SUNAT_CONF":
                            switch (pVal.EventType)
                            {
                                case BoEventTypes.et_ITEM_PRESSED:
                                    Modules.Configuracion.Events.ItemPressed(ref pVal, oForm, out BubbleEvent); break;
                                case BoEventTypes.et_FORM_CLOSE:
                                    Modules.Configuracion.Events.FormClose(ref pVal, oForm, out BubbleEvent); break;
                            }
                            break;
                        case "141":     //Factura de compra
                        case "181":     //Nota de credito
                        case "60092":   //Factura de reserva
                        case "65301":   //Factura de Anticipo
                        case "65306":   //Nota de debito
                            switch (pVal.EventType)
                            {
                                case BoEventTypes.et_FORM_LOAD:
                                    Modules.DocumentoCompra.Main.FormLoad(ref pVal, oForm);
                                    break;
                                case BoEventTypes.et_ITEM_PRESSED:
                                    Modules.DocumentoCompra.Events.ItemPressed(ref pVal, oForm, out BubbleEvent);
                                    break;
                            }
                            break;
                    }
                }
                catch (Exception ex)
                {
                    BubbleEvent = false;
                    if (ex.Message != "Form - Invalid Form" && ex.Message != "Invalid Choose From List  [66000-104]")
                        Globals.ErrorMessage(ex.Message);
                }
            }
        }

        private void SBO_Application_FormDataEvent(ref BusinessObjectInfo pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                SAPbouiCOM.Form oForm = Globals.SBO_Application.Forms.Item(pVal.FormUID);
                if (pVal.FormTypeEx != "0")
                {
                    if (pVal.ActionSuccess)
                    {
                        if (!oForm.Title.ToUpper().Contains("CANCEL"))
                        {
                            switch (pVal.FormTypeEx)
                            {
                                case "141":     //Factura de compra
                                case "181":     //Nota de credito
                                case "60092":   //Factura de reserva
                                case "65301":   //Factura de Anticipo
                                case "65306":   //Nota de debito
                                    switch (pVal.EventType)
                                    {
                                        case BoEventTypes.et_FORM_DATA_LOAD:
                                        case BoEventTypes.et_FORM_DATA_UPDATE:
                                            Modules.DocumentoCompra.Main.FormOK(ref oForm);
                                            break;
                                    }
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                BubbleEvent = false;
                if (!ex.Message.Contains("7780"))
                    if (ex.Message != "Form - Invalid Form")
                        Globals.ErrorMessage(ex.Message);
            }
        }
        #endregion

        private void SBO_Application_AppEvent(BoAppEventTypes EventType)
        {
            switch (EventType)
            {
                case BoAppEventTypes.aet_CompanyChanged:
                case BoAppEventTypes.aet_FontChanged:
                case BoAppEventTypes.aet_LanguageChanged:
                    Globals.SBO_Application.MessageBox(Globals.AddOnName + " finalizará");
                    Environment.Exit(Environment.ExitCode);
                    System.Windows.Forms.Application.Exit();
                    break;
                case BoAppEventTypes.aet_ServerTerminition:
                case BoAppEventTypes.aet_ShutDown:
                    Environment.Exit(Environment.ExitCode);
                    System.Windows.Forms.Application.Exit();
                    break;
                default:
                    break;
            }
        }
    }
}

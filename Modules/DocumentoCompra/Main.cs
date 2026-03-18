using AddOnConsultaCP.Entities;
using AddOnConsultaCP.Framework;
using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AddOnConsultaCP.Modules.DocumentoCompra
{
    public class Main
    {
        public static void FormLoad(ref ItemEvent pVal, Form oForm)
        {
            try
            {
                if (pVal.BeforeAction && Globals.existeConf)
                {
                    // Obtener posición para la creación de controles
                    SAPbouiCOM.Item stSunat = (SAPbouiCOM.Item)oForm.Items.Item("84"); //Numero sunat
                    SAPbouiCOM.Item etFolio = (SAPbouiCOM.Item)oForm.Items.Item("208"); //FolioPref
                    SAPbouiCOM.Item etDocNum = (SAPbouiCOM.Item)oForm.Items.Item("8"); //DocNum

                    int Width = (stSunat.Width + etDocNum.Width - 5) / 3;
                    //Consulta documento en sunat
                    SAPbouiCOM.Item oiConsulta = oForm.Items.Add("BTCONSUNAT", SAPbouiCOM.BoFormItemTypes.it_BUTTON);
                    oiConsulta.Width = 130;
                    oiConsulta.Left = stSunat.Left - (oiConsulta.Width + 5);
                    oiConsulta.Top = stSunat.Top + stSunat.Height + 3;
                    oiConsulta.Height = stSunat.Height + 4;
                    SAPbouiCOM.Button obtnConsunta = ((SAPbouiCOM.Button)(oiConsulta.Specific));
                    obtnConsunta.Caption = "Consultar Estado Sunat";
                    obtnConsunta.Item.Description = "Consultar estado de documento de compra en Sunat";
                    obtnConsunta.Item.Visible = true;

                    //Estado SUNAT
                    //-------------------------------------------------------------------------------------------------
                    SAPbouiCOM.Item ostEstado = oForm.Items.Add("STSUNAT", SAPbouiCOM.BoFormItemTypes.it_STATIC);
                    ostEstado.Left = stSunat.Left;
                    ostEstado.Width = Width;// stSunat.Width;
                    ostEstado.Top = stSunat.Top + stSunat.Height + 5;
                    ostEstado.Height = stSunat.Height;
                    ostEstado.TextStyle = 1;
                    SAPbouiCOM.StaticText stEstado = ((SAPbouiCOM.StaticText)(ostEstado.Specific));
                    stEstado.Caption = "Estado SUNAT";
                    stEstado.Item.Visible = true;

                    SAPbouiCOM.Item oetEstado = oForm.Items.Add("ETSUNAT", SAPbouiCOM.BoFormItemTypes.it_STATIC);
                    oetEstado.Left = stSunat.Left;
                    oetEstado.Width = Width;// etDocNum.Width;
                    oetEstado.Top = ostEstado.Top + ostEstado.Height + 2;
                    oetEstado.Height = stSunat.Height;
                    oetEstado.TextStyle = 1;
                    SAPbouiCOM.StaticText etEstado = ((SAPbouiCOM.StaticText)(oetEstado.Specific));
                    etEstado.Caption = string.Empty;
                    etEstado.Item.LinkTo = "STSUNAT";
                    etEstado.Item.Visible = true;

                    //Estado RUC
                    //-------------------------------------------------------------------------------------------------
                    SAPbouiCOM.Item ostRuc = oForm.Items.Add("STRUC", SAPbouiCOM.BoFormItemTypes.it_STATIC);
                    ostRuc.Left = ostEstado.Left + Width + 5;
                    ostRuc.Width = Width;// stSunat.Width;
                    ostRuc.Top = stSunat.Top + stSunat.Height + 5;
                    ostRuc.Height = stSunat.Height;
                    ostRuc.TextStyle = 1;
                    SAPbouiCOM.StaticText stRuc = ((SAPbouiCOM.StaticText)(ostRuc.Specific));
                    stRuc.Caption = "Estado RUC";
                    stRuc.Item.Visible = true;

                    SAPbouiCOM.Item oetRuc = oForm.Items.Add("ETRUC", SAPbouiCOM.BoFormItemTypes.it_STATIC);
                    oetRuc.Left = ostRuc.Left;
                    oetRuc.Width = Width;// etDocNum.Width;
                    oetRuc.Top = ostRuc.Top + stSunat.Height + 2;
                    oetRuc.Height = stSunat.Height;
                    oetRuc.TextStyle = 1;
                    SAPbouiCOM.StaticText etRuc = ((SAPbouiCOM.StaticText)(oetRuc.Specific));
                    etRuc.Caption = string.Empty;
                    etRuc.Item.LinkTo = "STRUC";
                    etRuc.Item.Visible = true;

                    //Condicion RUC
                    //-------------------------------------------------------------------------------------------------
                    SAPbouiCOM.Item ostCondicion = oForm.Items.Add("STCON", SAPbouiCOM.BoFormItemTypes.it_STATIC);
                    ostCondicion.Left = ostRuc.Left + Width + 5;
                    ostCondicion.Width = Width;// stSunat.Width;
                    ostCondicion.Top = stSunat.Top + stSunat.Height + 5;
                    ostCondicion.Height = stSunat.Height;
                    ostCondicion.TextStyle = 1;
                    SAPbouiCOM.StaticText stCondicion = ((SAPbouiCOM.StaticText)(ostCondicion.Specific));
                    stCondicion.Caption = "Condición";
                    stCondicion.Item.Visible = true;

                    SAPbouiCOM.Item oetCondicion = oForm.Items.Add("ETCON", SAPbouiCOM.BoFormItemTypes.it_STATIC);
                    oetCondicion.Left = ostCondicion.Left;
                    oetCondicion.Width = Width;// etDocNum.Width;
                    oetCondicion.Top = ostCondicion.Top + ostRuc.Height + 2;
                    oetCondicion.Height = etFolio.Height;
                    oetCondicion.TextStyle = 1;
                    SAPbouiCOM.StaticText etCondicion = ((SAPbouiCOM.StaticText)(oetCondicion.Specific));
                    etCondicion.Caption = string.Empty;
                    etCondicion.Item.LinkTo = "STCON";
                    etCondicion.Item.Visible = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void FormMode(MenuEvent pVal, ref Form oForm)
        {
            try
            {
                oForm.Freeze(true);

                SAPbouiCOM.Button obtnConsunta = (SAPbouiCOM.Button)oForm.Items.Item("BTCONSUNAT").Specific;
                SAPbouiCOM.StaticText stEstado = (SAPbouiCOM.StaticText)oForm.Items.Item("STSUNAT").Specific;
                SAPbouiCOM.StaticText etEstado = (SAPbouiCOM.StaticText)oForm.Items.Item("ETSUNAT").Specific;
                SAPbouiCOM.StaticText stRUC = (SAPbouiCOM.StaticText)oForm.Items.Item("STRUC").Specific;
                SAPbouiCOM.StaticText etRUC = (SAPbouiCOM.StaticText)oForm.Items.Item("ETRUC").Specific;
                SAPbouiCOM.StaticText stCondicion = (SAPbouiCOM.StaticText)oForm.Items.Item("STCON").Specific;
                SAPbouiCOM.StaticText etCondicion = (SAPbouiCOM.StaticText)oForm.Items.Item("ETCON").Specific;
                etEstado.Caption = string.Empty;
                etRUC.Caption = string.Empty;
                etCondicion.Caption = string.Empty;
                etEstado.Item.BackColor = -1;
                etEstado.Item.ForeColor = -1;
                etRUC.Item.BackColor = -1;
                etRUC.Item.ForeColor = -1;
                etCondicion.Item.BackColor = -1;
                etCondicion.Item.ForeColor = -1;
                if (pVal.MenuUID == "1282")
                {
                    obtnConsunta.Item.Visible = true;
                    stEstado.Item.Visible = true;
                    etEstado.Item.Visible = true;
                    stRUC.Item.Visible = true;
                    etRUC.Item.Visible = true;
                    stCondicion.Item.Visible = true;
                    etCondicion.Item.Visible = true;
                }
                else
                {
                    obtnConsunta.Item.Visible = false;
                    stEstado.Item.Visible = false;
                    etEstado.Item.Visible = false;
                    stRUC.Item.Visible = false;
                    etRUC.Item.Visible = false;
                    stCondicion.Item.Visible = false;
                    etCondicion.Item.Visible = false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oForm.Freeze(false);
                oForm.Refresh();
                GC.Collect();
            }
        }

        public static void FormOK(ref Form oForm)
        {
            try
            {
                oForm.Freeze(true);

                SAPbouiCOM.Button obtnConsunta = (SAPbouiCOM.Button)oForm.Items.Item("BTCONSUNAT").Specific;
                SAPbouiCOM.StaticText stEstado = (SAPbouiCOM.StaticText)oForm.Items.Item("STSUNAT").Specific;
                SAPbouiCOM.StaticText etEstado = (SAPbouiCOM.StaticText)oForm.Items.Item("ETSUNAT").Specific;
                SAPbouiCOM.StaticText stRUC = (SAPbouiCOM.StaticText)oForm.Items.Item("STRUC").Specific;
                SAPbouiCOM.StaticText etRUC = (SAPbouiCOM.StaticText)oForm.Items.Item("ETRUC").Specific;
                SAPbouiCOM.StaticText stCondicion = (SAPbouiCOM.StaticText)oForm.Items.Item("STCON").Specific;
                SAPbouiCOM.StaticText etCondicion = (SAPbouiCOM.StaticText)oForm.Items.Item("ETCON").Specific;

                etEstado.Caption = string.Empty;
                etRUC.Caption = string.Empty;
                etCondicion.Caption = string.Empty;
                obtnConsunta.Item.Visible = true;
                stEstado.Item.Enabled = true;
                etEstado.Item.Enabled = true;
                stRUC.Item.Visible = true;
                etRUC.Item.Visible = true;
                stCondicion.Item.Visible = true;
                etCondicion.Item.Visible = true;

                etEstado.Item.BackColor = -1;
                etEstado.Item.ForeColor = -1;
                etRUC.Item.BackColor = -1;
                etRUC.Item.ForeColor = -1;
                etCondicion.Item.BackColor = -1;
                etCondicion.Item.ForeColor = -1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oForm.Freeze(false);
                oForm.Refresh();
                GC.Collect();
            }
        }

        public static void ConsultarEstadoSUNAT(ItemEvent pVal, Form oForm, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                if (oForm.Mode != BoFormMode.fm_FIND_MODE)
                {
                    ComboBox oIndicator = (SAPbouiCOM.ComboBox)oForm.Items.Item("120").Specific;
                    EditText oTaxDate = (SAPbouiCOM.EditText)oForm.Items.Item("46").Specific;
                    EditText oCardCode = (SAPbouiCOM.EditText)oForm.Items.Item("4").Specific;
                    EditText oNumAtCard = (SAPbouiCOM.EditText)oForm.Items.Item("14").Specific;
                    EditText oDocTotal = (SAPbouiCOM.EditText)oForm.Items.Item("29").Specific;

                    if (string.IsNullOrEmpty(oCardCode.Value)) throw new Exception("Debe ingresar un código de proveedor para realizar la consulta");
                    if (oIndicator.Selected == null) throw new Exception("Debe seleccionar Tipo de documento para realizar la consulta");
                    else if (string.IsNullOrEmpty(oIndicator.Selected.Value)) throw new Exception("Debe seleccionar Tipo de documento para realizar la consulta");
                    else if (!Globals.DocumentosValidos.Any(x => x == oIndicator.Selected.Value)) throw new Exception($"Tipo de documento ({oIndicator.Selected.Value}) no soportado para consulta en Sunat");
                    if (string.IsNullOrEmpty(oTaxDate.Value)) throw new Exception("Debe ingresar la fecha del documento para realizar la consulta");
                    if (string.IsNullOrEmpty(oNumAtCard.Value)) throw new Exception("Debe ingresar la serie y correlativo del documento para realizar la consulta");
                    if(!oNumAtCard.Value.Contains("-")) throw new Exception("El campo Referencia serie no tiene el formato correcto");
                    //Consultar RUC del proveedor
                    if (Globals.IsHana()) Globals.Query = Properties.Resources.HANA_ObtenerRUCSocio;
                    else Globals.Query = Properties.Resources.SQL_ObtenerRUCSocio;
                    Globals.Query = string.Format(Globals.Query, oCardCode.Value);
                    Globals.RunQuery(Globals.Query);
                    Globals.oRec.MoveFirst();
                    string RUC = Globals.oRec.Fields.Item("LicTradNum").Value.ToString();
                    Globals.Release(Globals.oRec);

                    SEND_SUNAT osunat = new SEND_SUNAT();
                    osunat.numRuc = RUC;
                    osunat.codComp = oIndicator.Selected.Value;
                    osunat.numeroSerie = oNumAtCard.Value.Split('-')[0];
                    osunat.numero = Convert.ToInt32(oNumAtCard.Value.Split('-')[1]);
                    osunat.fechaEmision = Globals.convertStringToDateFormatB1(oTaxDate.Value, "yyyyMMdd").ToString("dd/MM/yyyy");
                    osunat.monto = Convert.ToDouble(Regex.Replace(oDocTotal.Value, @"[^0-9.]", "")); //retirar la moneda

                    var rpta = SUNAT.ConsultarDocumento<GET_SUNAT>(osunat);

                    SAPbouiCOM.StaticText oEstado = ((SAPbouiCOM.StaticText)oForm.Items.Item("ETSUNAT").Specific);
                    SAPbouiCOM.StaticText oRUC = ((SAPbouiCOM.StaticText)oForm.Items.Item("ETRUC").Specific);
                    SAPbouiCOM.StaticText oCondicion = ((SAPbouiCOM.StaticText)oForm.Items.Item("ETCON").Specific);

                    switch (rpta.data.estadoCp)
                    {
                        case "0":
                            oEstado.Caption = "NO EXISTE";
                            oEstado.Item.BackColor = 255;
                            oEstado.Item.ForeColor = 16777215;
                            break;
                        case "1":
                            oEstado.Caption = "ACEPTADO";
                            oEstado.Item.BackColor = 65280;
                            oEstado.Item.ForeColor = -1;
                            break;
                        case "2":
                            oEstado.Caption = "ANULADO";
                            oEstado.Item.BackColor = 65535;
                            oEstado.Item.ForeColor = -1;
                            break;
                        case "3":
                            oEstado.Caption = "AUTORIZADO";
                            oEstado.Item.BackColor = 65280;
                            oEstado.Item.ForeColor = -1;
                            break;
                        case "4":
                            oEstado.Caption = "NO AUTORIZADO";
                            oEstado.Item.BackColor = 255;
                            oEstado.Item.ForeColor = 16777215;
                            break;
                    }

                    switch (rpta.data.estadoRuc)
                    {
                        case "00":
                            oRUC.Caption = "ACTIVO";
                            oRUC.Item.BackColor = 65280;
                            oRUC.Item.ForeColor = -1;
                            break;
                        case "01":
                            oRUC.Caption = "BAJA PROVISIONAL";
                            oRUC.Item.BackColor = 12632256;
                            oRUC.Item.ForeColor = -1;
                            break;
                        case "02":
                            oRUC.Caption = "BAJA PROV. POR OFICIO";
                            oRUC.Item.BackColor = 12632256;
                            oRUC.Item.ForeColor = -1;
                            break;
                        case "03":
                            oRUC.Caption = "SUSPENSIÓN TEMPORAL";
                            oRUC.Item.BackColor = 12632256;
                            oRUC.Item.ForeColor = -1;
                            break;
                        case "10":
                            oRUC.Caption = "BAJA DEFINITIVA";
                            oRUC.Item.BackColor = 12632256;
                            oRUC.Item.ForeColor = -1;
                            break;
                        case "11":
                            oRUC.Caption = "BAJA DE OFICIO";
                            oRUC.Item.BackColor = 12632256;
                            oRUC.Item.ForeColor = -1;
                            break;
                        case "22":
                            oRUC.Caption = "INHABILITADO";
                            oRUC.Item.BackColor = 12632256;
                            oRUC.Item.ForeColor = -1;
                            break;
                    }

                    switch (rpta.data.condDomiRuc)
                    {
                        case "00":
                            oCondicion.Caption = "HABIDO";
                            oCondicion.Item.BackColor = 65280;
                            oCondicion.Item.ForeColor = -1;
                            break;
                        case "09":
                            oCondicion.Caption = "PENDIENTE";
                            oCondicion.Item.BackColor = 12632256;
                            oCondicion.Item.ForeColor = -1;
                            break;
                        case "11":
                            oCondicion.Caption = "POR VERIFICAR";
                            oCondicion.Item.BackColor = 12632256;
                            oCondicion.Item.ForeColor = -1;
                            break;
                        case "12":
                            oCondicion.Caption = "NO HABIDO";
                            oCondicion.Item.BackColor = 12632256;
                            oCondicion.Item.ForeColor = -1;
                            break;
                        case "20":
                            oCondicion.Caption = "NO HALLADO";
                            oCondicion.Item.BackColor = 12632256;
                            oCondicion.Item.ForeColor = -1;
                            break;
                    }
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

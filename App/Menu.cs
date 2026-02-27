using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddOnConsultaCP
{
    public static class Menu
    {
        public static void LoadMenu()
        {
            SAPbouiCOM.Menus oMenus = default(SAPbouiCOM.Menus);
            SAPbouiCOM.MenuItem oMenuItem = default(SAPbouiCOM.MenuItem);
            oMenus = Globals.SBO_Application.Menus;
            SAPbouiCOM.MenuCreationParams oCreationPackage = default(SAPbouiCOM.MenuCreationParams);
            oCreationPackage = (SAPbouiCOM.MenuCreationParams)Globals.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_MenuCreationParams);

            try
            {
                oMenuItem = Globals.SBO_Application.Menus.Item("8192");
                oMenus = oMenuItem.SubMenus;

                #region Configuración SUNAT
                oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_STRING;
                oCreationPackage.UniqueID = "EXX_SUNAT_CONF";
                oCreationPackage.String = "EXX - Configuración Consulta SUNAT";
                #region ExisteMenu
                try
                {
                    if (oMenus.Exists("EXX_SUNAT_CONF"))
                    {
                        Globals.SBO_Application.Menus.RemoveEx("EXX_SUNAT_CONF");
                    }
                    oMenus.AddEx(oCreationPackage);
                }
                catch (Exception)
                { }
                #endregion
                #endregion
            }
            catch (Exception ex)
            {
                Globals.SBO_Application.SetStatusBarMessage(ex.Message.ToString(), SAPbouiCOM.BoMessageTime.bmt_Short, false);
            }
        }
    }
}

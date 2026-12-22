using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.admin
{
    public partial class menu : System.Web.UI.Page
    {
        #region Enumerators
        private enum MenuItemTypes { None, Section, Option }
        #endregion

        #region Private Properties
        private int MenuItemID
        {
            get => Convert.ToInt32(ViewState["MenuItemID"] ?? -1);
            set => ViewState.Add("MenuItemID", value);
        }
        private int SectionID
        {
            get => Convert.ToInt32(ViewState["SectionID"] ?? -1);
            set => ViewState.Add("SectionID", value);
        }
        private MenuItemTypes MenuItemType
        {
            get => ViewState["TipoMenuItem"] == null ? MenuItemTypes.None : (MenuItemTypes)ViewState["TipoMenuItem"];
            set => ViewState.Add("TipoMenuItem", value);
        }
        private Tuple<MenuItemTypes, int> PrevMenuItem
        {
            get => ViewState["PrevMenuItem"] == null ? null : (Tuple<MenuItemTypes, int>)ViewState["PrevMenuItem"];
            set => ViewState.Add("PrevMenuItem", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Security.GetPermission();

            ClearMessages();
            HidePanels();
            if (!IsPostBack)
            {
                ReadDataSources();
                ReadMenu();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAddSection_Click(object sender, EventArgs e)
        {
            MenuItemType = MenuItemTypes.Section;

            PrevMenuItem = null;
            ClearFields();
            lblDataTitle.Text = "Add Section";
            chbModule.Visible = true;
            pnlMenuData.Visible = true;
            txbName.Focus();
        }

        protected void btnGenerateScript_Click(object sender, EventArgs e)
        {
            GenerateScriptDB();
            pnlScript.Visible = true;
        }

        protected void lbtnParentSection_Click(object sender, EventArgs e)
        {
            PrevMenuItem = new Tuple<MenuItemTypes, int>(MenuItemType, MenuItemID);
            ReadSection(SectionID);
            pnlMenuData.Visible = true;
        }

        protected void btnAddOption_Click(object sender, EventArgs e)
        {
            SysMenuSection section;

            MenuItemType = MenuItemTypes.Option;

            section = new SysMenuSection(MenuItemID);

            ClearFields();
            lblDataTitle.Text = "Add Option";
            SectionID = section.ID;
            lbtnParentSection.Text = string.Format("[{0}] {1}", section.Name, section.Label);

            PrevMenuItem = new Tuple<MenuItemTypes, int>(MenuItemTypes.Section, SectionID);
            divSectionName.Visible = true;
            chbModule.Visible = false;
            pnlMenuData.Visible = true;
            txbName.Focus();
        }

        protected void btnAddSubsection_Click(object sender, EventArgs e)
        {
            SysMenuSection section;

            MenuItemType = MenuItemTypes.Section;

            section = new SysMenuSection(MenuItemID);

            ClearFields();
            lblDataTitle.Text = "Add Sub-Section";
            SectionID = section.ID;
            lbtnParentSection.Text = string.Format("[{0}] {1}", section.Name, section.Label);

            PrevMenuItem = new Tuple<MenuItemTypes, int>(MenuItemTypes.Section, SectionID);
            divSectionName.Visible = true;
            chbModule.Visible = true;
            pnlMenuData.Visible = true;
            txbName.Focus();
        }

        protected void btnMoveToSection_Click(object sender, EventArgs e)
        {
            ddlMoveToSections.SelectedIndex = 0;
            pnlMenuData.Visible = true;
            pnlMoveToSection.Visible = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Save())
            {
                ReadMenu();
                OpenPrevItem();
            }
            else
                pnlMenuData.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            OpenPrevItem();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (MenuItemType == MenuItemTypes.Option)
                MessageBox.ShowDialog("Option", "Do you want to delete this option?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            else if (SectionID == -1)
                MessageBox.ShowDialog("Section", "Do you want to delete this section?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            else
                MessageBox.ShowDialog("Section", "Do you want to delete this sub-section?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);

            pnlMenuData.Visible = true;
        }

        protected void btnMoveTo_Click(object sender, EventArgs e)
        {
            if (MoveToSection(MenuItemID, Convert.ToInt32(ddlMoveToSections.SelectedValue)))
                ReadMenu();
            else
                pnlMenuData.Visible = true;
        }

        protected void btnMoveToCancel_Click(object sender, EventArgs e)
        {
            pnlMenuData.Visible = true;
        }

        protected void dlstMenuItem_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Select":
                    PrevMenuItem = null;
                    if (e.CommandArgument.ToString() == "Section" && ReadSection(id) ||
                        e.CommandArgument.ToString() == "Option" && ReadOption(id))
                        pnlMenuData.Visible = true;
                    break;
                case "Up":
                case "Down":
                    if (MoveItemUpDown(e.CommandArgument.ToString() == "Section" ? MenuItemTypes.Section : MenuItemTypes.Option, id, e.CommandName == "Up"))
                        ReadMenu();
                    break;
            }
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "Section":
                        if (DeleteSection(Convert.ToInt32(MenuItemID)))
                            ReadMenu();
                        else
                            pnlMenuData.Visible = true;
                        break;
                    case "Option":
                        if (DeleteOption(MenuItemID))
                            ReadMenu();
                        else
                            pnlMenuData.Visible = true;
                        break;
                }
            else
            {
                pnlMenuData.Visible = true;
                if (MessageBox.Type == "MoveToSection")
                    pnlMoveToSection.Visible = true;
            }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageData.Text = "";
            lblErrorMessageScript.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlMenuData.Visible = false;
                pnlMoveToSection.Visible = false;
                pnlScript.Visible = false;
            }
        }

        private void ClearFields()
        {
            MenuItemID = -1;
            SectionID = -1;

            lblDataTitle.Text = "";
            lbtnParentSection.Text = "";
            txbName.Text = "";
            txbLabel.Text = "";
            txbDescription.Text = "";
            txbUrl.Text = "";
            txbImagePath.Text = FilesAndLocations.Locations.MenuImagesLocation;
            imgImage.ImageUrl = FilesAndLocations.Locations.MenuImagesLocation + FilesAndLocations.Files.NoIconImage;

            chbVisible.Checked = true;
            chbModule.Checked = false;
            chbAdmin.Checked = false;
            divSectionName.Visible = false;
            divSectionOptions.Visible = false;
            divOptionOptions.Visible = false;

            btnSave.Text = "Add";
            btnAddSubsection.Visible = true;
            btnDelete.Visible = false;
        }

        private void ReadDataSources()
        {
            List<SysMenuSection> sections;

            try
            {
                sections = SysMenuSection.GetList().OrderBy(s => s.Sort).ToList();
                sections.Insert(0, new SysMenuSection { Name = "Main Menu" });

                ddlMoveToSections.DataSource = sections;
                ddlMoveToSections.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void ReadMenu()
        {
            try
            {
                dlstSections.DataSource = SysMenuSection.GetList().OrderBy(s => s.Sort);
                dlstSections.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to retrieve the menu"));
            }
        }

        private bool ReadSection(int sectionId)
        {
            SysMenuSection section;

            MenuItemType = MenuItemTypes.Section;

            try
            {
                section = new SysMenuSection(sectionId);

                ClearFields();
                lblDataTitle.Text = "Edit Section";
                MenuItemID = section.ID;
                if (section.IsSubSection)
                {
                    lblDataTitle.Text = "Edit Sub-Section";
                    SectionID = section.MenuSectionParentID.Value;
                    lbtnParentSection.Text = string.Format("[{0}] {1}", section.MenuSectionParent.Name, section.MenuSectionParent.Label);
                    divSectionName.Visible = true;
                    btnAddSubsection.Visible = false;
                }
                txbName.Text = section.Name;
                txbLabel.Text = section.Label;
                txbDescription.Text = section.Description;
                txbUrl.Text = section.URL;
                txbImagePath.Text = section.ImagePath;
                if (!String.IsNullOrEmpty(section.ImagePath))
                    imgImage.ImageUrl = section.ImagePath;
                chbVisible.Checked = section.Visible;
                chbModule.Checked = section.Module;
                chbModule.Visible = true;
                chbAdmin.Checked = section.Admin;
                divSectionOptions.Visible = true;

                btnSave.Text = "Save";
                btnDelete.Visible = true;

                return true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read section"));
                return false;
            }
        }

        private bool ReadOption(int optionId)
        {
            SysMenuOption option;

            MenuItemType = MenuItemTypes.Option;

            try
            {
                option = new SysMenuOption(optionId);

                ClearFields();
                lblDataTitle.Text = "Edit Option";
                MenuItemID = option.ID;
                SectionID = option.MenuSectionID;
                lbtnParentSection.Text = string.Format("[{0}] {1}", option.MenuSection.Name, option.MenuSection.Label);
                divSectionName.Visible = true;
                txbName.Text = option.Name;
                txbLabel.Text = option.Label;
                txbDescription.Text = option.Description;
                txbUrl.Text = option.URL;
                txbImagePath.Text = option.ImagePath;
                if (!String.IsNullOrEmpty(option.ImagePath))
                    imgImage.ImageUrl = option.ImagePath;
                chbVisible.Checked = option.Visible;
                chbModule.Visible = false;
                chbAdmin.Checked = option.Admin;
                divOptionOptions.Visible = true;
                pnlMenuData.Visible = true;

                btnSave.Text = "Save";
                btnDelete.Visible = true;

                return true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read option"));
                return false;
            }
        }

        private bool Save()
        {
            try
            {
                if (MenuItemType == MenuItemTypes.Section)
                    return SaveSection();
                else if (MenuItemType == MenuItemTypes.Option)
                    return SaveOption();
            }
            catch (Exception e)
            {
                lblErrorMessageData.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to save data");
            }
            return false;
        }
        private bool SaveSection()
        {
            SysMenuSection section;

            if (MenuItemID == -1)
                section = SectionID == -1 ? SysMenuSection.AddSection() : SysMenuSection.AddSubsection(SectionID);
            else
                section = new SysMenuSection(MenuItemID);

            section.Name = txbName.Text;
            section.Label = txbLabel.Text;
            section.Description = txbDescription.Text;
            section.URL = txbUrl.Text;
            section.ImagePath = txbImagePath.Text == FilesAndLocations.Locations.MenuImagesLocation ? null : txbImagePath.Text;
            section.Visible = chbVisible.Checked;
            section.Module = chbModule.Checked;
            section.Admin = chbAdmin.Checked;
            if (string.IsNullOrEmpty(section.ImagePath) && section.Visible && section.IsSubSection)
                section.ImagePath = FilesAndLocations.Locations.MenuImagesLocation + FilesAndLocations.Files.MenuOptionImage;
            section.Save();

            return true;
        }
        private bool SaveOption()
        {
            SysMenuOption option;

            if (MenuItemID == -1)
                option = SysMenuSection.AddOption(SectionID);
            else
                option = new SysMenuOption(MenuItemID);

            option.Name = txbName.Text;
            option.Label = txbLabel.Text;
            option.Description = txbDescription.Text;
            option.URL = txbUrl.Text;
            option.ImagePath = txbImagePath.Text == FilesAndLocations.Locations.MenuImagesLocation ? null : txbImagePath.Text;
            option.Visible = chbVisible.Checked;
            option.Admin = chbAdmin.Checked;
            if (string.IsNullOrEmpty(option.ImagePath) && option.Visible)
                option.ImagePath = FilesAndLocations.Locations.MenuImagesLocation + FilesAndLocations.Files.MenuOptionImage;
            option.Save();

            return true;
        }

        private bool DeleteSection(int sectionId)
        {
            try
            {
                SysMenuSection.Delete(sectionId);
                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageData.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to delete section");
                return false;
            }
        }

        private bool DeleteOption(int optionId)
        {
            try
            {
                SysMenuOption.Delete(optionId);
                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageData.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to delete option");
                return false;
            }
        }

        private bool MoveToSection(int idToMove, int moveToSectionId)
        {
            try
            {
                if (MenuItemType == MenuItemTypes.Section)
                    SysMenuSection.MoveToSection(idToMove, moveToSectionId);
                else
                {
                    if (moveToSectionId == -1)
                    {
                        MessageBox.ShowDialog("MoveToSection", "Options cannot be moved to main menu", icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
                        pnlMoveToSection.Visible = true;
                        return false;
                    }
                    else
                        SysMenuOption.MoveToSection(idToMove, moveToSectionId);
                }
                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageData.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to move to another section");
                return false;
            }
        }

        private bool MoveItemUpDown(MenuItemTypes menuItemType, int menuItemId, bool moveUp)
        {
            try
            {
                switch (menuItemType)
                {
                    case MenuItemTypes.Section:
                        if (moveUp) SysMenuSection.MoveUp(menuItemId);
                        else SysMenuSection.MoveDown(menuItemId);
                        return true;
                    case MenuItemTypes.Option:
                        if (moveUp) SysMenuOption.MoveUp(menuItemId);
                        else SysMenuOption.MoveDown(menuItemId);
                        return true;
                    default: return false;
                }
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to move menu item order"));
                return false;
            }
        }

        private void OpenPrevItem()
        {
            if (PrevMenuItem != null)
            {
                if (PrevMenuItem.Item1 == MenuItemTypes.Option)
                    ReadOption(PrevMenuItem.Item2);
                else
                    ReadSection(PrevMenuItem.Item2);
                PrevMenuItem = null;

                pnlMenuData.Visible = true;
            }
        }

        private void GenerateScriptDB()
        {
            try
            {
                txbScriptDB.Text = ASMenu.GetDBScript();
            }
            catch (Exception e)
            {
                lblErrorMessageScript.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to generate sql script");
            }
        }
        #endregion
    }
}
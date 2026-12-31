using AntaresSoft;
using AntaresSoft.ASEntities;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class AppUser : ASEObject
    {
        #region Private Fields
        private int _sys_user_id;
        private string _telefono;

        private SysUser _sysUser;
        #endregion

        #region Public Properties
        public int SysUserID
        {
            get => _sys_user_id;
            internal set => _sys_user_id = value;
        }
        // SysUser properties
        public string Username => _sysUser.Username;
        public string Name => _sysUser.Name;
        public string Email => _sysUser.Email;
        public string Telefono
        {
            get => _telefono;
            set => _telefono = value;
        }

        public SysUser SysUser
        {
            get
            {
                if (_sys_user_id != -1 && _sysUser.ID == -1)
                    _sysUser.Read(_sys_user_id);
                return _sysUser;
            }
        }
        #endregion

        #region Constructors
        public AppUser() : base() { }
        public AppUser(int sysUserId) : base(sysUserId) { }
        public AppUser(string sSysUserId) : base(sSysUserId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_users";
            objName = "User";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE sys_user_id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(sys_user_id, telefono) VALUES (@sys_user_id, @telefono)";
            sqlUpdate = "UPDATE " + tblName + " SET sys_user_id=@sys_user_id, telefono=@telefono WHERE sys_user_id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE sys_user_id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _sys_user_id = -1;
            _telefono = null;

            _sysUser = new SysUser();
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("sys_user_id", _sys_user_id);
            record.AddColumn("telefono", _telefono);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "sys_user_id": _sys_user_id = field.ValueInt32(); break;
                    case "telefono": _telefono = field.ValueString(); break;
                    default: break;
                }
            }

            _sysUser = new SysUser(_sys_user_id);
        }

        public static void Delete(int sys_user_id)
        {
            AppUser obj = new AppUser(sys_user_id);
            SysUser.Delete(obj.SysUserID);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static AppUser GetBySysUserID(int sysUserId) => new AppUser(sysUserId);
        public static List<AppUser> GetList(bool addEmpty = false, bool onlyActive = true, bool showDeleted = false)
        {
            string sql;
            AppUser item;
            List<AppUser> itemList;
            ASDatabase.ASDBTable asTable;
            Dictionary<int, SysUser> sysUsers;

            itemList = new List<AppUser>();
            sql = @"SELECT * FROM " + new AppUser().tblName;
            try
            {
                sysUsers = SysUser.GetList(false, onlyActive, showDeleted).ToDictionary(u => u.ID, u => u);

                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new AppUser());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new AppUser();
                    item.Fill(record);
                    if (sysUsers.ContainsKey(item.SysUserID))
                    {
                        item._sysUser = sysUsers[item.SysUserID];
                        itemList.Add(item);
                    }
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new AppUser().objName + " list");
            }

            return itemList;
        }
        public static void AddUser(int sysUserId)
        {
            AppUser user;

            try
            {
                user = new AppUser();
                user.SysUserID = sysUserId;
                user.Save();
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error occurred when trying to add new User");
            }
        }
        #endregion
    }
}
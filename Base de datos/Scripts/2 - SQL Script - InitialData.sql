/***************************************************
	Title:		ERP AutoPack DB
	Script:		2. Initial data
	Author:		Gabriel Márquez
	Date:		19/Dic/2026
	Change:		19/Dic/2026

	Version:	1.0
***************************************************/

/** Add initial data **/

-- System Settings
INSERT [tbl_sys_settings] ([setting_key], [setting_value]) VaLUES ('FilesPath', '/filesFolder/');
INSERT [tbl_sys_settings] ([setting_key], [setting_value]) VaLUES ('LogEnabled', 'true');
INSERT [tbl_sys_settings] ([setting_key], [setting_value]) VaLUES ('LogMode', 'Both');
INSERT [tbl_sys_settings] ([setting_key], [setting_value]) VaLUES ('LogsPath', '/filesFolder/Logs/');
INSERT [tbl_sys_settings] ([setting_key], [setting_value]) VaLUES ('ShowFullErrorMessage', 'false');
INSERT [tbl_sys_settings] ([setting_key], [setting_value]) VaLUES ('ShowInnerExceptions', 'false');
INSERT [tbl_sys_settings] ([setting_key], [setting_value]) VaLUES ('LogQueryTraceEnabled', 'false');
INSERT [tbl_sys_settings] ([setting_key], [setting_value]) VaLUES ('EnableSendEmail', 'false');
INSERT [tbl_sys_settings] ([setting_key], [setting_value]) VaLUES ('EmailTemplatesLocation', '/EmailTemplates');

-- Application Roles
INSERT [tbl_sys_app_roles] ([name], [admin]) VALUES ('Administrator', 1)
INSERT [tbl_sys_app_roles] ([name], [admin]) VALUES ('User', 0)
INSERT [tbl_sys_app_roles] ([name], [admin]) VALUES ('Services', 0)

/* Datos iniciales de tablas de catálogos generales */

INSERT INTO tbl_monedas (clave, descripcion)
VALUES	('MXN', 'Pesos'),
		('USD', 'Dolares'),
		('XXX', 'XXX');
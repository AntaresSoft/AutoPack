/***************************************************
	Title:		ERP AutoPack DB
	Script:		3. Create menu
	Author:		Gabriel Márquez
	Date:		19/Dic/2026
	Change:		19/Dic/2026

	Version:	1.0
***************************************************/


/***** Generate Menu *****/
DECLARE @section_id int;

----- Section 'System Administration':
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_sections WHERE name='SysAdmin')
  INSERT tbl_sys_menu_sections(sort, name, label, description, url, image_path, visible, module, admin) VALUES(1, 'SysAdmin', 'System Administration', 'System configuration', '/admin/default.aspx', NULL, 1, 0, 1)
ELSE
  UPDATE tbl_sys_menu_sections SET menu_section_parent_id=NULL, sort=1, label='System Administration', description='System configuration', url='/admin/default.aspx', image_path=NULL, visible=1, module=0, admin=1 WHERE name='SysAdmin'
SET @section_id = (SELECT id FROM tbl_sys_menu_sections WHERE name='SysAdmin')
-- Options/SubSections:
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='AdminUsers')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 1, 'AdminUsers', 'Users Administration', 'Users administration', '/admin/users.aspx', '/resources/images/menu_images/users.png', 1, 1)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=1, label='Users Administration', description='Users administration', url='/admin/users.aspx', image_path='/resources/images/menu_images/users.png', visible=1, admin=1 WHERE name='AdminUsers'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='AdminMenu')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 2, 'AdminMenu', 'Menu', 'Menu management', '/admin/menu.aspx', '/resources/images/menu_images/menu.png', 1, 1)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=2, label='Menu', description='Menu management', url='/admin/menu.aspx', image_path='/resources/images/menu_images/menu.png', visible=1, admin=1 WHERE name='AdminMenu'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='AdminSysConfig')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 3, 'AdminSysConfig', 'System Configuration', 'System configuration', '/admin/system_configuration.aspx', '/resources/images/menu_images/configuration.png', 1, 1)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=3, label='System Configuration', description='System configuration', url='/admin/system_configuration.aspx', image_path='/resources/images/menu_images/configuration.png', visible=1, admin=1 WHERE name='AdminSysConfig'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='AdminSysLog')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 4, 'AdminSysLog', 'System Log', 'System log', '/admin/system_log.aspx', '/resources/images/menu_images/log.png', 1, 1)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=4, label='System Log', description='System log', url='/admin/system_log.aspx', image_path='/resources/images/menu_images/log.png', visible=1, admin=1 WHERE name='AdminSysLog'

----- Section 'Seguridad Sistema':
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_sections WHERE name='Security')
  INSERT tbl_sys_menu_sections(sort, name, label, description, url, image_path, visible, module, admin) VALUES(2, 'Security', 'Seguridad Sistema', 'Opciones de seguridad del sistema', '/security/default.aspx', NULL, 1, 0, 0)
ELSE
  UPDATE tbl_sys_menu_sections SET menu_section_parent_id=NULL, sort=2, label='Seguridad Sistema', description='Opciones de seguridad del sistema', url='/security/default.aspx', image_path=NULL, visible=1, module=0, admin=0 WHERE name='Security'
SET @section_id = (SELECT id FROM tbl_sys_menu_sections WHERE name='Security')
-- Options/SubSections:
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='SecRoles')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 1, 'SecRoles', 'Perfiles', 'Perfiles de usuarios', '/security/roles.aspx', '/resources/images/menu_images/roles.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=1, label='Perfiles', description='Perfiles de usuarios', url='/security/roles.aspx', image_path='/resources/images/menu_images/roles.png', visible=1, admin=0 WHERE name='SecRoles'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='SecUsers')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 2, 'SecUsers', 'Usuarios', 'Control de usuarios', '/security/users.aspx', '/resources/images/menu_images/users.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=2, label='Usuarios', description='Control de usuarios', url='/security/users.aspx', image_path='/resources/images/menu_images/users.png', visible=1, admin=0 WHERE name='SecUsers'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='SecPermissions')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 3, 'SecPermissions', 'Accesos', 'Control de accesos de usuarios', '/security/permissions.aspx', '/resources/images/menu_images/permissions.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=3, label='Accesos', description='Control de accesos de usuarios', url='/security/permissions.aspx', image_path='/resources/images/menu_images/permissions.png', visible=1, admin=0 WHERE name='SecPermissions'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='SecUserLog')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 4, 'SecUserLog', 'User Log', 'Log de los movimientos del usuario', '/security/user_log.aspx', '/resources/images/menu_images/user-log.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=4, label='User Log', description='Log de los movimientos del usuario', url='/security/user_log.aspx', image_path='/resources/images/menu_images/user-log.png', visible=1, admin=0 WHERE name='SecUserLog'

----- Section 'Catálogos':
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_sections WHERE name='Catalogos')
  INSERT tbl_sys_menu_sections(sort, name, label, description, url, image_path, visible, module, admin) VALUES(3, 'Catalogos', 'Catálogos', 'Sección de catálogos del sistema', '/catalogos/default.aspx', NULL, 1, 0, 0)
ELSE
  UPDATE tbl_sys_menu_sections SET menu_section_parent_id=NULL, sort=3, label='Catálogos', description='Sección de catálogos del sistema', url='/catalogos/default.aspx', image_path=NULL, visible=1, module=0, admin=0 WHERE name='Catalogos'
SET @section_id = (SELECT id FROM tbl_sys_menu_sections WHERE name='Catalogos')
-- Options/SubSections:
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CatUnidadesMedida')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 1, 'CatUnidadesMedida', 'Unidades Medida', 'Catálogo de unidades de medida', '/catalogos/unidades_medida.aspx', '/resources/images/menu_images/unidades-medida.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=1, label='Unidades Medida', description='Catálogo de unidades de medida', url='/catalogos/unidades_medida.aspx', image_path='/resources/images/menu_images/unidades-medida.png', visible=1, admin=0 WHERE name='CatUnidadesMedida'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CatProductos')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 2, 'CatProductos', 'Productos/Servicios', 'Catálogo de productos y servicios', '/catalogos/productos.aspx', '/resources/images/menu_images/productos.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=2, label='Productos/Servicios', description='Catálogo de productos y servicios', url='/catalogos/productos.aspx', image_path='/resources/images/menu_images/productos.png', visible=1, admin=0 WHERE name='CatProductos'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CatVendedores')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 3, 'CatVendedores', 'Vendedores', 'Catálogo de vendedores', '/catalogos/vendedores.aspx', '/resources/images/menu_images/ejecutivos-ventas.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=3, label='Vendedores', description='Catálogo de vendedores', url='/catalogos/vendedores.aspx', image_path='/resources/images/menu_images/ejecutivos-ventas.png', visible=1, admin=0 WHERE name='CatVendedores'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CatClientes')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 4, 'CatClientes', 'Clientes', 'Catálogo de clientes', '/catalogos/clientes.aspx', '/resources/images/menu_images/clientes.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=4, label='Clientes', description='Catálogo de clientes', url='/catalogos/clientes.aspx', image_path='/resources/images/menu_images/clientes.png', visible=1, admin=0 WHERE name='CatClientes'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CatProveedores')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 5, 'CatProveedores', 'Proveedores', 'Catálogo de proveedores', '/catalogos/proveedores.aspx', '/resources/images/menu_images/proveedores.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=5, label='Proveedores', description='Catálogo de proveedores', url='/catalogos/proveedores.aspx', image_path='/resources/images/menu_images/proveedores.png', visible=1, admin=0 WHERE name='CatProveedores'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CatAlmacenes')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 6, 'CatAlmacenes', 'Almacenes', 'Catálogo de almacenes', '/catalogos/almacenes.aspx', '/resources/images/menu_images/almacenes.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=6, label='Almacenes', description='Catálogo de almacenes', url='/catalogos/almacenes.aspx', image_path='/resources/images/menu_images/almacenes.png', visible=0, admin=0 WHERE name='CatAlmacenes'

----- Section 'Operaciones':
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_sections WHERE name='Operaciones')
  INSERT tbl_sys_menu_sections(sort, name, label, description, url, image_path, visible, module, admin) VALUES(4, 'Operaciones', 'Operaciones', 'Sección de operaciones', '/operaciones/default.aspx', NULL, 1, 0, 0)
ELSE
  UPDATE tbl_sys_menu_sections SET menu_section_parent_id=NULL, sort=4, label='Operaciones', description='Sección de operaciones', url='/operaciones/default.aspx', image_path=NULL, visible=1, module=0, admin=0 WHERE name='Operaciones'
SET @section_id = (SELECT id FROM tbl_sys_menu_sections WHERE name='Operaciones')
-- Options/SubSections:
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprCotizaciones')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 1, 'OprCotizaciones', 'Cotizaciones', 'Módulo de cotizaciones', '/cotizaciones/default.aspx', '/resources/images/menu_images/cotizaciones.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=1, label='Cotizaciones', description='Módulo de cotizaciones', url='/cotizaciones/default.aspx', image_path='/resources/images/menu_images/cotizaciones.png', visible=1, admin=0 WHERE name='OprCotizaciones'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprCotizacionDetalle')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 2, 'OprCotizacionDetalle', 'Cotización - Detalle', 'Cotización - Detalle', '/cotizaciones/cotizacion.aspx', '/resources/images/menu_images/cotizaciones.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=2, label='Cotización - Detalle', description='Cotización - Detalle', url='/cotizaciones/cotizacion.aspx', image_path='/resources/images/menu_images/cotizaciones.png', visible=0, admin=0 WHERE name='OprCotizacionDetalle'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprOrdenesCompra')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 3, 'OprOrdenesCompra', 'Ordenes de Compra', 'Módulo de ordenes de compra', '/ordenes_compra/default.aspx', '/resources/images/menu_images/compras.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=3, label='Ordenes de Compra', description='Módulo de ordenes de compra', url='/ordenes_compra/default.aspx', image_path='/resources/images/menu_images/compras.png', visible=1, admin=0 WHERE name='OprOrdenesCompra'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprOrdenCompraDetalle')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 4, 'OprOrdenCompraDetalle', 'Orden de Compra - Detalle', 'Orden de Compra - Detalle', '/ordenes_compra/orden_compra.aspx', '/resources/images/menu_images/compras.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=4, label='Orden de Compra - Detalle', description='Orden de Compra - Detalle', url='/ordenes_compra/orden_compra.aspx', image_path='/resources/images/menu_images/compras.png', visible=0, admin=0 WHERE name='OprOrdenCompraDetalle'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprRemisiones')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 5, 'OprRemisiones', 'Remisiones', 'Módulo de remisiones', '/remisiones/default.aspx', '/resources/images/menu_images/remisiones.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=5, label='Remisiones', description='Módulo de remisiones', url='/remisiones/default.aspx', image_path='/resources/images/menu_images/remisiones.png', visible=0, admin=0 WHERE name='OprRemisiones'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprRemisionDetalle')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 6, 'OprRemisionDetalle', 'Remisión - Detalle', 'Remisión - Detalle', '/remisiones/remision.aspx', '/resources/images/menu_images/remisiones.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=6, label='Remisión - Detalle', description='Remisión - Detalle', url='/remisiones/remision.aspx', image_path='/resources/images/menu_images/remisiones.png', visible=0, admin=0 WHERE name='OprRemisionDetalle'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprFacturacion')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 7, 'OprFacturacion', 'Facturación', 'Módulo de facturación', '/facturacion/default.aspx', '/resources/images/menu_images/facturas.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=7, label='Facturación', description='Módulo de facturación', url='/facturacion/default.aspx', image_path='/resources/images/menu_images/facturas.png', visible=1, admin=0 WHERE name='OprFacturacion'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprFacturaDetalle')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 8, 'OprFacturaDetalle', 'Factura - Detalle', 'Factura - Detalle', '/facturacion/factura.aspx', NULL, 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=8, label='Factura - Detalle', description='Factura - Detalle', url='/facturacion/factura.aspx', image_path=NULL, visible=0, admin=0 WHERE name='OprFacturaDetalle'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprNotaCreditoDetalle')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 9, 'OprNotaCreditoDetalle', 'Nota Crédito - Detalle', 'Nota Crédito - Detalle', '/facturacion/nota_credito.aspx', NULL, 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=9, label='Nota Crédito - Detalle', description='Nota Crédito - Detalle', url='/facturacion/nota_credito.aspx', image_path=NULL, visible=0, admin=0 WHERE name='OprNotaCreditoDetalle'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprComprobantePagoDetalle')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 10, 'OprComprobantePagoDetalle', 'Comprobante Pago - Detalle', 'Comprobante Pago - Detalle', '/facturacion/comprobante_pago.aspx', NULL, 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=10, label='Comprobante Pago - Detalle', description='Comprobante Pago - Detalle', url='/facturacion/comprobante_pago.aspx', image_path=NULL, visible=0, admin=0 WHERE name='OprComprobantePagoDetalle'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprGastos')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 11, 'OprGastos', 'Gastos', 'Módulo de gastos', '/gastos/default.aspx', '/resources/images/menu_images/gastos.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=11, label='Gastos', description='Módulo de gastos', url='/gastos/default.aspx', image_path='/resources/images/menu_images/gastos.png', visible=0, admin=0 WHERE name='OprGastos'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OperCuentasCobrar')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 12, 'OperCuentasCobrar', 'Cuentas por Cobrar', 'Módulo de cuentas por cobrar', '/facturacion/facturas_pago_pendiente.aspx', '/resources/images/menu_images/facturas-reporte.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=12, label='Cuentas por Cobrar', description='Módulo de cuentas por cobrar', url='/facturacion/facturas_pago_pendiente.aspx', image_path='/resources/images/menu_images/facturas-reporte.png', visible=1, admin=0 WHERE name='OperCuentasCobrar'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OperCuentasPagar')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 13, 'OperCuentasPagar', 'Cuentas por Pagar', 'Módulo de cuentas por pagar', '/cuentas_pagar/default.aspx', '/resources/images/menu_images/cuentas-pagar.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=13, label='Cuentas por Pagar', description='Módulo de cuentas por pagar', url='/cuentas_pagar/default.aspx', image_path='/resources/images/menu_images/cuentas-pagar.png', visible=0, admin=0 WHERE name='OperCuentasPagar'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprInvoiceDetalle')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 14, 'OprInvoiceDetalle', 'Invoice - Detalle', 'Invoice - Detalle', '/facturacion/invoice.aspx', NULL, 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=14, label='Invoice - Detalle', description='Invoice - Detalle', url='/facturacion/invoice.aspx', image_path=NULL, visible=0, admin=0 WHERE name='OprInvoiceDetalle'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprOportunidades')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 15, 'OprOportunidades', 'Oportunidades', 'Módulo de oportunidades', '/oportunidades/default.aspx', '/resources/images/menu_images/oportunidades.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=15, label='Oportunidades', description='Módulo de oportunidades', url='/oportunidades/default.aspx', image_path='/resources/images/menu_images/oportunidades.png', visible=0, admin=0 WHERE name='OprOportunidades'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='OprOportunidadDetalle')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 16, 'OprOportunidadDetalle', 'Oportunidad - Detalle', 'Oportunidad - Detalle', '/oportunidades/oportunidad.aspx', NULL, 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=16, label='Oportunidad - Detalle', description='Oportunidad - Detalle', url='/oportunidades/oportunidad.aspx', image_path=NULL, visible=0, admin=0 WHERE name='OprOportunidadDetalle'

----- Section 'Inventarios':
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_sections WHERE name='Inventarios')
  INSERT tbl_sys_menu_sections(sort, name, label, description, url, image_path, visible, module, admin) VALUES(5, 'Inventarios', 'Inventarios', 'Sección de invenarios', '/inventario/default.aspx', NULL, 0, 1, 0)
ELSE
  UPDATE tbl_sys_menu_sections SET menu_section_parent_id=NULL, sort=5, label='Inventarios', description='Sección de invenarios', url='/inventario/default.aspx', image_path=NULL, visible=0, module=1, admin=0 WHERE name='Inventarios'
SET @section_id = (SELECT id FROM tbl_sys_menu_sections WHERE name='Inventarios')
-- Options/SubSections:
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='InvInventario')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 1, 'InvInventario', 'Inventario', 'Consulta del inventario', '/inventario/inventario.aspx', '/resources/images/menu_images/inventario.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=1, label='Inventario', description='Consulta del inventario', url='/inventario/inventario.aspx', image_path='/resources/images/menu_images/inventario.png', visible=1, admin=0 WHERE name='InvInventario'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='InvEntradas')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 2, 'InvEntradas', 'Entradas', 'Entradas de inventario', '/inventario/entradas.aspx', '/resources/images/menu_images/entradas.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=2, label='Entradas', description='Entradas de inventario', url='/inventario/entradas.aspx', image_path='/resources/images/menu_images/entradas.png', visible=1, admin=0 WHERE name='InvEntradas'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='InvEntradaDetalle')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 3, 'InvEntradaDetalle', 'Entrada Detalle', 'Detalle de la entrada de inventario', '/inventario/entrada_detalle.aspx', '/resources/images/menu_images/entradas.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=3, label='Entrada Detalle', description='Detalle de la entrada de inventario', url='/inventario/entrada_detalle.aspx', image_path='/resources/images/menu_images/entradas.png', visible=0, admin=0 WHERE name='InvEntradaDetalle'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='InvSalidas')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 4, 'InvSalidas', 'Salidas', 'Salidas de inventario', '/inventario/salidas.aspx', '/resources/images/menu_images/salidas.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=4, label='Salidas', description='Salidas de inventario', url='/inventario/salidas.aspx', image_path='/resources/images/menu_images/salidas.png', visible=1, admin=0 WHERE name='InvSalidas'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='InvSalidaDetalle')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 5, 'InvSalidaDetalle', 'Salida Detalle', 'Detalle de la salida de inventario', '/inventario/salida_detalle.aspx', '/resources/images/menu_images/salidas.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=5, label='Salida Detalle', description='Detalle de la salida de inventario', url='/inventario/salida_detalle.aspx', image_path='/resources/images/menu_images/salidas.png', visible=0, admin=0 WHERE name='InvSalidaDetalle'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='InvBajoMinimo')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 6, 'InvBajoMinimo', 'Productos Bajo el Mínimo', 'Reporte de productos bajo el mínimo', '/inventario/productos_bajo_minimo.aspx', '/resources/images/menu_images/productos-bajo-min.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=6, label='Productos Bajo el Mínimo', description='Reporte de productos bajo el mínimo', url='/inventario/productos_bajo_minimo.aspx', image_path='/resources/images/menu_images/productos-bajo-min.png', visible=1, admin=0 WHERE name='InvBajoMinimo'

----- Section 'Reportes':
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_sections WHERE name='Reportes')
  INSERT tbl_sys_menu_sections(sort, name, label, description, url, image_path, visible, module, admin) VALUES(6, 'Reportes', 'Reportes', 'Sección de reportes', '/reportes/default.aspx', NULL, 1, 0, 0)
ELSE
  UPDATE tbl_sys_menu_sections SET menu_section_parent_id=NULL, sort=6, label='Reportes', description='Sección de reportes', url='/reportes/default.aspx', image_path=NULL, visible=1, module=0, admin=0 WHERE name='Reportes'
SET @section_id = (SELECT id FROM tbl_sys_menu_sections WHERE name='Reportes')
-- Options/SubSections:
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='RepHistVentas')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 1, 'RepHistVentas', 'Historial de Ventas', 'Reporte de historial de ventas', '/reportes/rep_hist_ventas.aspx', '/resources/images/menu_images/rep-hist-ventas.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=1, label='Historial de Ventas', description='Reporte de historial de ventas', url='/reportes/rep_hist_ventas.aspx', image_path='/resources/images/menu_images/rep-hist-ventas.png', visible=0, admin=0 WHERE name='RepHistVentas'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='RepOrdenesCompra')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 2, 'RepOrdenesCompra', 'Purchase Orders Report', 'Reporte de ordenes de compra', '/reportes/rep_ordenes_compra.aspx', '/resources/images/menu_images/rep-hist-ventas.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=2, label='Purchase Orders Report', description='Reporte de ordenes de compra', url='/reportes/rep_ordenes_compra.aspx', image_path='/resources/images/menu_images/rep-hist-ventas.png', visible=1, admin=0 WHERE name='RepOrdenesCompra'

----- Section 'Opciones':
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_sections WHERE name='Options')
  INSERT tbl_sys_menu_sections(sort, name, label, description, url, image_path, visible, module, admin) VALUES(7, 'Options', 'Opciones', 'Opciones de la aplicación', '/options/default.aspx', NULL, 1, 0, 0)
ELSE
  UPDATE tbl_sys_menu_sections SET menu_section_parent_id=NULL, sort=7, label='Opciones', description='Opciones de la aplicación', url='/options/default.aspx', image_path=NULL, visible=1, module=0, admin=0 WHERE name='Options'
SET @section_id = (SELECT id FROM tbl_sys_menu_sections WHERE name='Options')
-- Options/SubSections:
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CfgMyProfile')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 1, 'CfgMyProfile', 'Mi Perfil', 'Página del perfil del usuario', '/options/user_profile.aspx', '/resources/images/menu_images/my-profile.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=1, label='Mi Perfil', description='Página del perfil del usuario', url='/options/user_profile.aspx', image_path='/resources/images/menu_images/my-profile.png', visible=1, admin=0 WHERE name='CfgMyProfile'
-- Subsection 'Configuración':
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_sections WHERE name='Configuration')
  INSERT tbl_sys_menu_sections(menu_section_parent_id, sort, name, label, description, url, image_path, visible, module, admin) VALUES(@section_id, 2, 'Configuration', 'Configuración', 'Opciones de configuración del sistema', '/configuration/default.aspx', '/resources/images/menu_images/configuration.png', 1, 0, 0)
ELSE
  UPDATE tbl_sys_menu_sections SET menu_section_parent_id=@section_id, sort=2, label='Configuración', description='Opciones de configuración del sistema', url='/configuration/default.aspx', image_path='/resources/images/menu_images/configuration.png', visible=1, module=0, admin=0 WHERE name='Configuration'
SET @section_id = (SELECT id FROM tbl_sys_menu_sections WHERE name='Configuration')
-- Options/SubSections:
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CfgConfigInicial')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 1, 'CfgConfigInicial', 'Configuración Inicial', 'Configuración inicial de la cuenta', '/configuracion_inicial.aspx', '/resources/images/menu_images/configuration.png', 0, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=1, label='Configuración Inicial', description='Configuración inicial de la cuenta', url='/configuracion_inicial.aspx', image_path='/resources/images/menu_images/configuration.png', visible=0, admin=0 WHERE name='CfgConfigInicial'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CfgEmpresa')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 2, 'CfgEmpresa', 'Empresa', 'Configuración de la empresa', '/configuration/empresa.aspx', '/resources/images/menu_images/empresas.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=2, label='Empresa', description='Configuración de la empresa', url='/configuration/empresa.aspx', image_path='/resources/images/menu_images/empresas.png', visible=1, admin=0 WHERE name='CfgEmpresa'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CfgControlFolios')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 3, 'CfgControlFolios', 'Control de Folios', 'Control de folios', '/configuration/folios.aspx', '/resources/images/menu_images/control-folios.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=3, label='Control de Folios', description='Control de folios', url='/configuration/folios.aspx', image_path='/resources/images/menu_images/control-folios.png', visible=1, admin=0 WHERE name='CfgControlFolios'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CfgTerminosCondiciones')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 4, 'CfgTerminosCondiciones', 'Términos y Condiciones', 'Mantenimiento de la lista de términos y condiciones', '/configuration/terminos_condiciones.aspx', '/resources/images/menu_images/terminos-condiciones.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=4, label='Términos y Condiciones', description='Mantenimiento de la lista de términos y condiciones', url='/configuration/terminos_condiciones.aspx', image_path='/resources/images/menu_images/terminos-condiciones.png', visible=1, admin=0 WHERE name='CfgTerminosCondiciones'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CfgMonedas')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 5, 'CfgMonedas', 'Monedas', 'Catálogo de monedas', '/configuration/monedas.aspx', '/resources/images/menu_images/monedas.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=5, label='Monedas', description='Catálogo de monedas', url='/configuration/monedas.aspx', image_path='/resources/images/menu_images/monedas.png', visible=1, admin=0 WHERE name='CfgMonedas'
IF NOT EXISTS (SELECT * FROM tbl_sys_menu_options WHERE name='CfgNotificaciones')
  INSERT tbl_sys_menu_options(menu_section_id, sort, name, label, description, url, image_path, visible, admin) VALUES(@section_id, 6, 'CfgNotificaciones', 'Notificaciones', 'Configuración de las notificaciones del sistema', '/configuration/notificaciones.aspx', '/resources/images/menu_images/notificaciones.png', 1, 0)
ELSE
  UPDATE tbl_sys_menu_options SET menu_section_id=@section_id, sort=6, label='Notificaciones', description='Configuración de las notificaciones del sistema', url='/configuration/notificaciones.aspx', image_path='/resources/images/menu_images/notificaciones.png', visible=1, admin=0 WHERE name='CfgNotificaciones'
SET @section_id = (SELECT id FROM tbl_sys_menu_sections WHERE name='Options')


----- Delete old sections and options
DELETE FROM tbl_sys_menu_options WHERE name NOT IN ('AdminUsers','AdminMenu','AdminSysConfig','AdminSysLog','SecRoles','SecUsers','SecPermissions','SecUserLog','CatUnidadesMedida','CatProductos','CatVendedores','CatClientes','CatProveedores','CatAlmacenes','OprCotizaciones','OprCotizacionDetalle','OprOrdenesCompra','OprOrdenCompraDetalle','OprRemisiones','OprRemisionDetalle','OprFacturacion','OprFacturaDetalle','OprNotaCreditoDetalle','OprComprobantePagoDetalle','OprGastos','OperCuentasCobrar','OperCuentasPagar','OprInvoiceDetalle','OprOportunidades','OprOportunidadDetalle','InvInventario','InvEntradas','InvEntradaDetalle','InvSalidas','InvSalidaDetalle','InvBajoMinimo','RepHistVentas','RepOrdenesCompra','CfgMyProfile','CfgConfigInicial','CfgEmpresa','CfgControlFolios','CfgTerminosCondiciones','CfgMonedas','CfgNotificaciones')
DELETE FROM tbl_sys_menu_sections WHERE name NOT IN ('SysAdmin','Security','Catalogos','Operaciones','Inventarios','Reportes','Options','Configuration')



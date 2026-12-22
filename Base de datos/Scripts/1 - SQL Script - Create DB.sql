/***************************************************
	Title:		ERP AutoPack DB
	Script:		1. Create DataBase
	Author:		Gabriel Marquez
	Date:		19/Dic/2026
	Change:		19/Dic/2026

	Version:	1.0
***************************************************/

/** Create database structure **/

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_almacenes](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[registry_header_id] [int] NULL,
	[borrado] [bit] NOT NULL,
	[empresa_id] [int] NOT NULL,
	[activo] [bit] NOT NULL,
	[nombre] [varchar](50) NULL,
	[default_entrada] [bit] NOT NULL,
	[default_salida] [bit] NOT NULL,
	[estructurado] [bit] NOT NULL,
	[fifo] [bit] NOT NULL,
 CONSTRAINT [PK_tbl_almacenes] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_archivos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[folder_id] [int] NOT NULL,
	[fecha] [datetime] NOT NULL CONSTRAINT [DF_tbl_archivos_fecha]  DEFAULT (getdate()),
	[nombre] [varchar](255) NOT NULL,
	[path] [text] NULL,
	[tipo] [varchar](50) NULL,
	[imagen] [bit] NOT NULL CONSTRAINT [DF_tbl_archivos_imagen]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_archivos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_cat_claveprodserv](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[clave] [varchar](8) NOT NULL,
	[descripcion] [varchar](255) NOT NULL,
	[incluir_iva] [smallint] NOT NULL CONSTRAINT [DF_tbl_cat_claveprodserv_incluir_iva]  DEFAULT ((2)),
	[incluir_ieps] [smallint] NOT NULL CONSTRAINT [DF_tbl_cat_claveprodserv_incluir_ieps]  DEFAULT ((0)),
	[tipo] [varchar](2) NULL,
	[division] [varchar](2) NULL,
	[clase] [varchar](6) NULL,
	[mostrar] [bit] NOT NULL CONSTRAINT [DF_tbl_cat_claveprodserv_mostrar]  DEFAULT ((1)),
	[estimulo] [bit] NOT NULL CONSTRAINT [DF_tbl_cat_claveprodserv_estimulo]  DEFAULT ((1)),
	[palabras_similares] [varchar](500) NULL,
 CONSTRAINT [PK_tbl_cat_claveprodserv] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_cliente_configcfdi](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[cliente_id] [int] NOT NULL,
	[usocfdi] [varchar](4) NULL,
	[regimen_fiscal] [varchar](3) NULL,
	[numregidtrib] [varchar](40) NULL,
	[cuenta_ordenante] [varchar](50) NULL,
	[rfc_cuenta_ordenante] [varchar](12) NULL,
	[banco_ordenante] [varchar](300) NULL,
 CONSTRAINT [PK_tbl_cliente_configcfdi] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_cliente_contactos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[cliente_id] [int] NOT NULL,
	[contacto] [varchar](255) NOT NULL,
	[telefono] [varchar](20) NULL,
	[correo] [varchar](255) NULL,
	[puesto] [varchar](100) NULL,
	[deleted] [bit] NOT NULL DEFAULT ((0)),
 CONSTRAINT [PK_tbl_cliente_contactos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_cliente_direcciones](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[cliente_id] [int] NOT NULL,
	[direccion_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_cliente_direcciones] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_clientes](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[borrado] [bit] NOT NULL CONSTRAINT [DF_tbl_clientes_borrado_1]  DEFAULT ((0)),
	[activo] [bit] NOT NULL CONSTRAINT [DF_tbl_clientes_activo]  DEFAULT ((1)),
	[direccion_id] [int] NULL,
	[numero] [int] NOT NULL CONSTRAINT [DF_tbl_clientes_numero]  DEFAULT ((0)),
	[nombre] [varchar](255) NOT NULL,
	[rfc] [varchar](20) NULL,
	[nombre_fiscal] [varchar](255) NULL,
	[id_fiscal] [varchar](40) NULL,
	[tipo_persona] [varchar](1) NULL,
	[iva_aplicar] [bit] NOT NULL CONSTRAINT [DF_tbl_clientes_iva_aplicar]  DEFAULT ((1)),
	[iva_gravado] [bit] NOT NULL CONSTRAINT [DF_tbl_clientes_iva_gravado]  DEFAULT ((0)),
	[iva_exento] [bit] NOT NULL CONSTRAINT [DF_tbl_clientes_iva_exento]  DEFAULT ((0)),
	[periodo_pago] [int] NULL,
	[dia_de_pago] [int] NULL,
	[registry_header_id] [int] NULL,
 CONSTRAINT [PK_tbl_clientes] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_comentarios](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[user_id] [int] NOT NULL,
	[fecha] [datetime] NOT NULL,
	[comentario] [text] NOT NULL,
 CONSTRAINT [PK_tbl_comentarios] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_comprobante_pago_detalle](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[comprobante_pago_id] [int] NOT NULL,
	[fecha] [datetime] NOT NULL CONSTRAINT [DF_tbl_comprobante_pago_detalle_fecha]  DEFAULT (getdate()),
	[forma_pago] [varchar](2) NOT NULL,
	[moneda_id] [int] NOT NULL,
	[moneda_clave] [varchar](3) NOT NULL,
	[tipo_cambio] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobante_pago_detalle_tipo_cambio]  DEFAULT ((1)),
	[total] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobante_pago_detalle_total]  DEFAULT ((0)),
	[referencia] [varchar](100) NULL,
	[rfc_cuenta_ordenante] [varchar](13) NULL,
	[banco_ordenante] [varchar](300) NULL,
	[cuenta_ordenante] [varchar](50) NULL,
	[rfc_cuenta_beneficiario] [varchar](13) NULL,
	[cuenta_beneficiario] [varchar](50) NULL,
	[tipo_cadena_pago] [varchar](2) NULL,
	[certificado_pago] [text] NULL,
	[cadena_original_pago] [text] NULL,
	[sello_pago] [text] NULL,
 CONSTRAINT [PK_tbl_comprobante_pago_detalle] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_comprobante_pago_facturas](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[comprobante_pago_detalle_id] [int] NOT NULL,
	[factura_id] [int] NOT NULL,
	[parcialidad] [int] NOT NULL CONSTRAINT [DF_tbl_comprobante_pago_facturas_parcialidad]  DEFAULT ((1)),
	[saldo_anterior] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobante_pago_facturas_saldo_anterior]  DEFAULT ((0)),
	[importe] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobante_pago_facturas_importe]  DEFAULT ((0)),
	[tipo_cambio] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobante_pago_facturas_tipo_cambio]  DEFAULT ((0)),
	[saldo_insoluto]  AS ([saldo_anterior]-[importe]*[tipo_cambio]),
	[objeto_imp] [varchar](2) NULL,
 CONSTRAINT [PK_tbl_comprobante_pago_facturas] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_comprobante_pago_impuestos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[comprobante_pago_detalle_id] [int] NULL,
	[comprobante_pago_factura_id] [int] NULL,
	[tipo_parent] [varchar](1) NOT NULL,
	[tipo_imp] [varchar](1) NOT NULL,
	[base] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobante_pago_impuestos_base]  DEFAULT ((0)),
	[impuesto] [varchar](3) NOT NULL,
	[tipo_factor] [varchar](6) NULL,
	[tasa_cuota] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobante_pago_impuestos_tasa_cuota]  DEFAULT ((0)),
	[importe]  AS ([base]*[tasa_cuota]),
	[importe_sin_tasa] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobante_pago_impuestos_importe_sin_tasa]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_comprobante_pago_impuestos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_comprobantes_cfdi](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[registry_header_id] [int] NULL,
	[borrado] [bit] NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_borrado]  DEFAULT ((0)),
	[empresa_id] [int] NOT NULL,
	[cliente_id] [int] NULL,
	[proveedor_id] [int] NULL,
	[emitido_recibido] [varchar](1) NOT NULL,
	[tipo_comprobante] [varchar](1) NOT NULL,
	[version_comprobante] [varchar](3) NOT NULL,
	[fecha] [datetime] NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_fecha]  DEFAULT (getdate()),
	[serie] [varchar](25) NULL,
	[numero] [varchar](40) NULL,
	[emisor_rfc] [varchar](20) NULL,
	[emisor_nombre] [varchar](254) NULL,
	[emisor_regimen_fiscal] [varchar](3) NULL,
	[receptor_rfc] [varchar](20) NULL,
	[receptor_nombre] [varchar](254) NULL,
	[receptor_domicilio_fiscal] [varchar](5) NULL,
	[receptor_regimen_fiscal] [varchar](3) NULL,
	[receptor_residencia_fiscal] [varchar](3) NULL,
	[receptor_numregidtrib] [varchar](40) NULL,
	[lugar_expedicion] [varchar](5) NOT NULL,
	[moneda_id] [int] NOT NULL,
	[moneda_clave] [varchar](3) NOT NULL,
	[tipo_cambio] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_tipo_cambio]  DEFAULT ((1)),
	[forma_pago] [varchar](2) NULL,
	[metodo_pago] [varchar](3) NULL,
	[condiciones_pago] [varchar](1000) NULL,
	[confirmacion] [varchar](5) NULL,
	[usocfdi] [varchar](4) NOT NULL,
	[tiene_cfdi_relacionados] [bit] NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_tiene_cfdi_relacionados]  DEFAULT ((0)),
	[tipo_relacion] [varchar](2) NULL,
	[nota] [text] NULL,
	[subtotal] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_subtotal]  DEFAULT ((0)),
	[descuento] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_descuento]  DEFAULT ((0)),
	[impuestos_trasladados] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_impuestos_trasladados]  DEFAULT ((0)),
	[impuestos_retenidos] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_impuestos_retenidos]  DEFAULT ((0)),
	[total]  AS ((([subtotal]-[descuento])+[impuestos_trasladados])-[impuestos_retenidos]),
	[complemento_xml] [text] NULL,
	[addenda_xml] [text] NULL,
	[importado] [bit] NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_importado]  DEFAULT ((0)),
	[guardado] [bit] NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_guardado]  DEFAULT ((0)),
	[cancelado] [bit] NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_cancelado]  DEFAULT ((0)),
	[cancelacion_pendiente] [bit] NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_cancelacion_pendiente]  DEFAULT ((0)),
	[fecha_cancelacion] [datetime] NULL,
	[motivo_cancelacion] [text] NULL,
	[certificado_serie] [varchar](20) NULL,
	[certificado] [text] NULL,
	[cadena_original] [text] NULL,
	[sello] [text] NULL,
	[uuid] [varchar](36) NULL,
	[timbre_version] [varchar](3) NULL,
	[fecha_timbrado] [datetime] NULL,
	[certificado_serie_sat] [varchar](20) NULL,
	[cadena_original_timbre] [text] NULL,
	[sello_sat] [text] NULL,
	[rfc_prov_certif] [varchar](13) NULL,
	[xml_str] [text] NULL,
	[xml_path] [text] NULL,
	[pdf_path] [text] NULL,
	[usuario_timbra_id] [int] NULL,
	[usuario_cancela_id] [int] NULL,
	[clave_motivo_cancelacion] [varchar](2) NULL,
	[folio_sustitucion_cancelacion] [varchar](36) NULL,
	[xml_acuse_cancelacion] [text] NULL,
	[exportacion] [varchar](2) NULL,
	[informacion_global] [bit] NOT NULL CONSTRAINT [DF_tbl_comprobantes_cfdi_informacion_global]  DEFAULT ((0)),
	[global_periodicidad] [varchar](2) NULL,
	[global_meses] [varchar](2) NULL,
	[global_año] [smallint] NULL,
 CONSTRAINT [PK_tbl_comprobantes_cfdi] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_comprobantes_pago](
	[comprobante_cfdi_id] [int] NOT NULL,
	[version_pago] [varchar](3) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_version_pago]  DEFAULT ((1.0)),
	[total_pago] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_pago]  DEFAULT ((0)),
	[sustituye_a_comprobante_pago_id] [int] NULL,
	[total_ret_iva] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_ret_iva]  DEFAULT ((0)),
	[total_ret_isr] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_ret_isr]  DEFAULT ((0)),
	[total_ret_ieps] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_ret_ieps]  DEFAULT ((0)),
	[total_iva16_base] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_iva16_base]  DEFAULT ((0)),
	[total_iva16] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_iva16]  DEFAULT ((0)),
	[total_iva8_base] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_iva8_base]  DEFAULT ((0)),
	[total_iva8] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_iva8]  DEFAULT ((0)),
	[total_iva0_base] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_iva0_base]  DEFAULT ((0)),
	[total_iva0] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_iva0]  DEFAULT ((0)),
	[total_iva_exento_base] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_comprobantes_pago_total_iva_exento_base]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_comprobantes_pago] PRIMARY KEY CLUSTERED 
(
	[comprobante_cfdi_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_comprobantes_relacionados](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[comprobante_cfdi_id] [int] NOT NULL,
	[relacionado_id] [int] NULL,
	[uuid] [varchar](36) NOT NULL,
 CONSTRAINT [PK_tbl_comprobantes_relacionados] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_conteo_ciclico_localidades](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[conteo_ciclico_id] [int] NOT NULL,
	[almacen_id] [int] NOT NULL,
	[localidad_id] [int] NULL,
 CONSTRAINT [PK_tbl_conteo_ciclico_localidades] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_conteo_ciclico_registros](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[conteo_ciclico_id] [int] NOT NULL,
	[almacen_id] [int] NOT NULL,
	[localidad_id] [int] NULL,
	[producto_id] [int] NOT NULL,
	[unidad_medida_id] [int] NOT NULL,
	[cantidad_actual] [numeric](18, 4) NOT NULL,
	[cantidad_nueva] [numeric](18, 4) NOT NULL,
	[capturado] [bit] NOT NULL,
	[procesado] [bit] NOT NULL,
	[entrada_detalle_id] [int] NULL,
	[salida_detalle_id] [int] NULL,
 CONSTRAINT [PK_tbl_conteo_ciclico_registros] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_conteos_ciclicos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[creado_por_id] [int] NOT NULL,
	[fecha] [datetime] NOT NULL,
	[numero] [int] NOT NULL,
	[notas] [text] NULL,
	[capturado] [bit] NOT NULL,
	[completado] [bit] NOT NULL,
	[fecha_completado] [datetime] NULL,
	[entrada_id] [int] NULL,
	[salida_id] [int] NULL,
	[cancelado] [bit] NOT NULL,
 CONSTRAINT [PK_tbl_conteos_ciclicos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_control_folios](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[tipo] [varchar](30) NOT NULL,
	[serie] [varchar](10) NULL,
	[sig_folio] [int] NOT NULL CONSTRAINT [DF_tbl_control_folios_sig_folio]  DEFAULT ((1)),
 CONSTRAINT [PK_tbl_control_folios] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_cotizacion_comentarios](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[cotizacion_id] [int] NOT NULL,
	[comentario_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_cotizacion_comentarios] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_cotizacion_detalle](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[cotizacion_id] [int] NOT NULL,
	[sort] [int] NOT NULL CONSTRAINT [DF_tbl_cotizacion_detalle_sort]  DEFAULT ((0)),
	[producto_id] [int] NULL,
	[concepto] [text] NOT NULL,
	[cantidad] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_cotizacion_detalle_cantidad]  DEFAULT ((0)),
	[unidad_medida_id] [int] NULL,
	[precio_unitario] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_cotizacion_detalle_precio_unitario]  DEFAULT ((0)),
	[importe]  AS ([cantidad]*[precio_unitario]),
	[descuento] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_cotizacion_detalle_descuento]  DEFAULT ((0)),
	[descuento_general] [bit] NOT NULL CONSTRAINT [DF_tbl_cotizacion_detalle_descuento_general]  DEFAULT ((0)),
	[total]  AS ([cantidad]*[precio_unitario]-[descuento]),
	[es_nota] [bit] NOT NULL CONSTRAINT [DF_tbl_cotizacion_detalle_es_nota]  DEFAULT ((0)),
	[unidad_medida] [varchar](10) NULL,
	[descuento_porc] [numeric](18, 4) NOT NULL DEFAULT ((0)),
 CONSTRAINT [PK_tbl_cotizacion_detalle] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_cotizacion_terminos_condiciones](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[cotizacion_id] [int] NOT NULL,
	[sort] [int] NOT NULL,
	[descripcion] [text] NOT NULL,
 CONSTRAINT [PK_tbl_cotizacion_terminos_condiciones] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_cotizaciones](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[borrado] [bit] NOT NULL CONSTRAINT [DF_tbl_cotizaciones_borrado]  DEFAULT ((0)),
	[cliente_id] [int] NOT NULL,
	[cliente_contacto_id] [int] NULL,
	[fecha] [date] NOT NULL CONSTRAINT [DF_tbl_cotizaciones_fecha]  DEFAULT (getdate()),
	[prefijo_numero] [int] NULL,
	[numero] [int] NOT NULL CONSTRAINT [DF_tbl_cotizaciones_numero]  DEFAULT ((0)),
	[descripcion] [varchar](255) NULL,
	[tiempo_entrega] [varchar](50) NULL,
	[vigencia] [varchar](50) NULL,
	[terminos_pago] [varchar](50) NULL,
	[condiciones_entrega] [varchar](50) NULL,
	[representante_ventas] [varchar](255) NULL,
	[nota] [text] NULL,
	[subtotal] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_cotizaciones_subtotal]  DEFAULT ((0)),
	[descuento_porc] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_cotizaciones_descuento_porc]  DEFAULT ((0)),
	[descuento] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_cotizaciones_descuento]  DEFAULT ((0)),
	[impuesto_porc] [numeric](5, 4) NOT NULL CONSTRAINT [DF_tbl_cotizaciones_impuesto_porc]  DEFAULT ((0)),
	[impuesto]  AS (([subtotal]-[descuento])*[impuesto_porc]),
	[total]  AS (([subtotal]-[descuento])*((1)+[impuesto_porc])),
	[pago] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_cotizaciones_pago]  DEFAULT ((0)),
	[desglosar_impuesto] [bit] NOT NULL CONSTRAINT [DF_tbl_cotizaciones_desglosar_impuesto]  DEFAULT ((1)),
	[moneda_id] [int] NOT NULL,
	[tipo_cambio] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_cotizaciones_tipo_cambio]  DEFAULT ((1)),
	[guardado] [bit] NOT NULL CONSTRAINT [DF_tbl_cotizaciones_guardado]  DEFAULT ((0)),
	[aprobado] [bit] NOT NULL CONSTRAINT [DF_tbl_cotizaciones_aprobado]  DEFAULT ((0)),
	[pagado] [bit] NOT NULL CONSTRAINT [DF_tbl_cotizaciones_pagado]  DEFAULT ((0)),
	[cancelado] [bit] NOT NULL CONSTRAINT [DF_tbl_cotizaciones_cancelado]  DEFAULT ((0)),
	[fecha_aprobado] [datetime] NULL,
	[fecha_pagado] [datetime] NULL,
	[fecha_cancelado] [datetime] NULL,
	[aprobado_por] [varchar](255) NULL,
	[aprobado_por_id] [int] NULL,
	[cancelado_por_id] [int] NULL,
	[folder_id] [int] NULL,
	[registry_header_id] [int] NULL,
	[vendedor_id] [int] NULL,
	[incluir_imagenes_ids] [varchar](255) NULL,
 CONSTRAINT [PK_tbl_cotizaciones] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_cuenta_por_pagar_pagos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[cuenta_por_pagar_id] [int] NOT NULL,
	[fecha_pago] [date] NOT NULL,
	[importe] [numeric](18, 6) NOT NULL,
	[moneda_id] [int] NOT NULL,
	[tipo_cambio] [numeric](18, 6) NOT NULL,
	[tipo_cambio_real] [numeric](18, 6) NOT NULL,
	[referencia] [varchar](100) NULL,
 CONSTRAINT [PK_tbl_cuenta_por_pagar_pagos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_cuentas_por_pagar](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[registry_header_id] [int] NULL,
	[borrado] [bit] NOT NULL,
	[empresa_id] [int] NOT NULL,
	[proveedor_id] [int] NOT NULL,
	[fecha_emision] [date] NOT NULL,
	[factura] [varchar](100) NULL,
	[moneda_id] [int] NOT NULL,
	[fecha_programada_pago] [date] NULL,
	[total] [numeric](18, 6) NOT NULL,
	[pago] [numeric](18, 6) NOT NULL,
	[saldo]  AS ([total]-[pago]),
	[pagado] [bit] NOT NULL,
	[cancelado] [bit] NOT NULL,
	[fecha_pagado] [date] NULL,
	[fecha_cancelado] [datetime] NULL,
	[cancelado_por_id] [int] NULL,
	[descripcion] [varchar](255) NULL,
	[folder_id] [int] NULL,
 CONSTRAINT [PK_tbl_cuentas_por_pagar] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_direcciones](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[direccion] [varchar](255) NULL,
	[direccion2] [varchar](255) NULL,
	[cp] [varchar](10) NULL,
	[ciudad] [varchar](30) NULL,
	[estado] [varchar](30) NULL,
	[pais] [varchar](30) NULL,
	[clave_pais] [varchar](3) NULL,
	[telefono] [varchar](20) NULL,
	[correo] [varchar](255) NULL,
	[nombre_empresa] [varchar](255) NULL,
	[contacto] [varchar](255) NULL,
 CONSTRAINT [PK_tbl_direcciones] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_direcciones_envio](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[direccion_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_direcciones_envio] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_empresa_configcfdi](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[csd_certificado] [text] NULL,
	[csd_certificado_serie] [varchar](20) NULL,
	[csd_fechai] [datetime] NULL,
	[csd_fechaf] [datetime] NULL,
	[csd_cert_path] [varchar](255) NULL,
	[csd_key_path] [varchar](255) NULL,
	[lugar_expedicion] [varchar](5) NULL,
	[cuenta_beneficiario] [varchar](50) NULL,
	[rfc_cuenta_beneficiario] [varchar](13) NULL,
	[version_comprobante] [varchar](3) NOT NULL CONSTRAINT [DF_tbl_empresa_configcfdi_version_comprobante]  DEFAULT ((4.0)),
	[version_pago] [varchar](3) NOT NULL CONSTRAINT [DF_tbl_empresa_configcfdi_version_pago]  DEFAULT ((2.0)),
	[version_nomina] [varchar](3) NOT NULL CONSTRAINT [DF_tbl_empresa_configcfdi_version_nomina]  DEFAULT ((1.2)),
 CONSTRAINT [PK_tbl_empresa_configcfdi] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_empresa_datosfiscales](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[tipo_persona] [varchar](1) NULL,
	[regimen_fiscal] [varchar](3) NULL,
	[iva_porc] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_empresa_datosfiscales_iva_porc]  DEFAULT ((0)),
	[ret_iva] [bit] NOT NULL CONSTRAINT [DF_tbl_empresa_datosfiscales_ret_iva]  DEFAULT ((0)),
	[ret_isr] [bit] NOT NULL CONSTRAINT [DF_tbl_empresa_datosfiscales_ret_isr]  DEFAULT ((0)),
	[ret_ieps] [bit] NOT NULL CONSTRAINT [DF_tbl_empresa_datosfiscales_ret_ieps]  DEFAULT ((0)),
	[ret_iva_porc] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_empresa_datosfiscales_ret_iva_porc]  DEFAULT ((0)),
	[ret_isr_porc] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_empresa_datosfiscales_ret_isr_porc]  DEFAULT ((0)),
	[estimulo_fronterizo] [bit] NOT NULL CONSTRAINT [DF_tbl_empresa_datosfiscales_estimulo_fronterizo]  DEFAULT ((0)),
	[iva_estimulo] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_empresa_datosfiscales_iva_estimulo]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_empresa_datosfiscales] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_empresa_direcciones](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[direccion_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_empresa_direcciones] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_empresa_sat_claves](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[tipo] [varchar](1) NOT NULL,
	[clave] [varchar](10) NOT NULL,
	[clave2] [varchar](10) NULL,
 CONSTRAINT [PK_tbl_empresa_sat_claves] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_empresas](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[direccion_id] [int] NULL,
	[activo] [bit] NOT NULL CONSTRAINT [DF_tbl_empresas_activo]  DEFAULT ((1)),
	[borrado] [bit] NOT NULL CONSTRAINT [DF_tbl_empresas_borrado]  DEFAULT ((0)),
	[fecha_alta] [datetime] NOT NULL CONSTRAINT [DF_tbl_empresas_fecha_alta]  DEFAULT (getdate()),
	[nombre] [varchar](100) NOT NULL,
	[rfc] [varchar](13) NULL,
	[nombre_fiscal] [varchar](100) NULL,
	[logo_path] [varchar](255) NULL,
	[moneda_local] [varchar](3) NULL,
 CONSTRAINT [PK_tbl_empresas] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_entrada_detalle](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[entrada_id] [int] NOT NULL,
	[almacen_id] [int] NOT NULL,
	[localidad_id] [int] NULL,
	[existencia_id] [int] NULL,
	[producto_id] [int] NOT NULL,
	[cantidad] [numeric](18, 4) NOT NULL,
	[unidad_medida_id] [int] NOT NULL,
	[unidad_medida_factor] [numeric](18, 4) NOT NULL,
	[procesado] [bit] NOT NULL,
	[costo] [numeric](18, 4) NOT NULL,
	[moneda_id] [int] NULL,
	[tipo_cambio] [numeric](18, 4) NOT NULL,
 CONSTRAINT [PK_tbl_entrada_detalle] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_entradas](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[creado_por_id] [int] NOT NULL,
	[fecha] [datetime] NOT NULL,
	[numero] [int] NOT NULL,
	[referencia] [varchar](50) NULL,
	[nota] [text] NULL,
	[origen] [varchar](20) NOT NULL,
	[enlazado] [bit] NOT NULL,
	[procesado] [bit] NOT NULL,
	[fecha_procesado] [datetime] NULL,
	[procesado_por_id] [int] NULL,
	[cancelado] [bit] NOT NULL,
	[fecha_cancelado] [datetime] NULL,
	[cancelado_por_id] [int] NULL,
 CONSTRAINT [PK_tbl_entradas] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_existencia_costos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[existencia_id] [int] NOT NULL,
	[fecha] [datetime] NOT NULL,
	[costo] [numeric](18, 4) NOT NULL,
	[moneda_id] [int] NOT NULL,
	[tipo_cambio] [numeric](18, 4) NOT NULL,
	[cantidad] [numeric](18, 4) NOT NULL,
 CONSTRAINT [PK_tbl_existencia_costos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_existencia_movimientos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[existencia_id] [int] NOT NULL,
	[fecha] [datetime] NOT NULL,
	[tipo] [varchar](1) NOT NULL,
	[origen] [varchar](20) NOT NULL,
	[origen_referencia] [varchar](50) NULL,
	[cantidad] [numeric](18, 4) NOT NULL,
	[saldo] [numeric](18, 4) NOT NULL,
	[username] [varchar](20) NOT NULL,
 CONSTRAINT [PK_tbl_existencia_movimientos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_existencias](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[producto_id] [int] NOT NULL,
	[almacen_id] [int] NOT NULL,
	[localidad_id] [int] NULL,
	[fecha_creado] [datetime] NOT NULL,
	[cantidad] [numeric](18, 4) NOT NULL,
	[unidad_medida_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_existencias] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_factura_detalle](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[factura_id] [int] NOT NULL,
	[producto_id] [int] NULL,
	[codigo] [varchar](100) NULL,
	[concepto] [text] NULL,
	[cantidad] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_cantidad]  DEFAULT ((0)),
	[precio_unitario] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_precio_unitario]  DEFAULT ((0)),
	[importe]  AS ([cantidad]*[precio_unitario]),
	[descuento] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_descuento]  DEFAULT ((0)),
	[total]  AS ([cantidad]*[precio_unitario]-[descuento]),
	[unidad_medida_id] [int] NULL,
	[unidad_medida] [varchar](20) NULL,
	[claveprodserv] [varchar](8) NULL,
	[claveunidad] [varchar](3) NULL,
	[iva_porc] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_iva_porc]  DEFAULT ((0)),
	[isr_porc] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_isr_porc]  DEFAULT ((0)),
	[ieps_porc] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_ieps_porc]  DEFAULT ((0)),
	[iva] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_iva]  DEFAULT ((0)),
	[ieps] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_ieps]  DEFAULT ((0)),
	[ret_iva] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_ret_iva]  DEFAULT ((0)),
	[ret_isr] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_ret_isr]  DEFAULT ((0)),
	[ret_ieps] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_factura_detalle_ret_ieps]  DEFAULT ((0)),
	[impuestos_trasladados]  AS ([iva]+[ieps]),
	[impuestos_retenidos]  AS (([ret_iva]+[ret_isr])+[ret_ieps]),
	[es_nota] [bit] NOT NULL CONSTRAINT [DF_tbl_factura_detalle_es_nota]  DEFAULT ((0)),
	[objeto_imp] [varchar](2) NULL,
	[orden_compra] [varchar](50) NULL,
	[aplicar_inventario] [bit] NOT NULL DEFAULT ((0)),
	[inventario_procesado] [bit] NOT NULL DEFAULT ((0)),
	[salida_detalle_id] [int] NULL,
	[gasto] [numeric](18, 6) NOT NULL DEFAULT ((0)),
	[costos_generados] [bit] NOT NULL DEFAULT ((0)),
 CONSTRAINT [PK_tbl_factura_detalle] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_factura_terminos_condiciones](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[factura_id] [int] NOT NULL,
	[sort] [int] NOT NULL,
	[descripcion] [text] NOT NULL,
 CONSTRAINT [PK_tbl_factura_terminos_condiciones] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_facturas](
	[comprobante_cfdi_id] [int] NOT NULL,
	[iva] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_facturas_iva]  DEFAULT ((0)),
	[ieps] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_facturas_ieps]  DEFAULT ((0)),
	[ret_iva] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_facturas_ret_iva]  DEFAULT ((0)),
	[ret_isr] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_facturas_ret_isr]  DEFAULT ((0)),
	[ret_ieps] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_facturas_ret_ieps]  DEFAULT ((0)),
	[pago] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_facturas_pago]  DEFAULT ((0)),
	[pago_pendiente] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_facturas_pago_pendiente]  DEFAULT ((0)),
	[pagada] [bit] NOT NULL CONSTRAINT [DF_tbl_facturas_pagada]  DEFAULT ((0)),
	[parcialidad] [int] NOT NULL CONSTRAINT [DF_tbl_facturas_parcialidad]  DEFAULT ((1)),
	[fecha_programada_pago] [date] NULL,
	[descripcion] [varchar](255) NULL,
	[orden_compra_id] [int] NULL,
	[orden_compra] [varchar](100) NULL,
	[vendedor] [varchar](100) NULL,
	[costo] [numeric](18, 6) NOT NULL CONSTRAINT [DF__tbl_factu__costo__5F7E2DAC]  DEFAULT ((0)),
	[vendedor_id] [int] NULL,
	[inventario_procesado] [bit] NOT NULL CONSTRAINT [DF__tbl_factu__inven__607251E5]  DEFAULT ((0)),
	[salida_id] [int] NULL,
	[aplicar_inventario] [bit] NOT NULL CONSTRAINT [DF__tbl_factu__aplic__6166761E]  DEFAULT ((0)),
	[inventario_parcial] [bit] NOT NULL CONSTRAINT [DF__tbl_factu__inven__625A9A57]  DEFAULT ((0)),
	[direccion_envio_id] [int] NULL,
	[salida_id_list] [varchar](255) NULL,
	[tax_exempt] [bit] NOT NULL DEFAULT ((0)),
 CONSTRAINT [PK_tbl_facturas] PRIMARY KEY CLUSTERED 
(
	[comprobante_cfdi_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_folders](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](50) NULL,
 CONSTRAINT [PK_tbl_folders] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_gastos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[registry_header_id] [int] NULL,
	[borrado] [bit] NOT NULL,
	[empresa_id] [int] NOT NULL,
	[fecha] [date] NOT NULL,
	[numero] [int] NOT NULL,
	[concepto] [varchar](255) NOT NULL,
	[moneda_id] [int] NOT NULL,
	[tipo_cambio] [numeric](18, 4) NOT NULL,
	[cliente_id] [int] NULL,
	[factura_id] [int] NULL,
	[orden_compra_id] [int] NULL,
	[factura_folio] [varchar](100) NULL,
	[orden_compra_folio] [varchar](100) NULL,
	[pagado] [bit] NOT NULL,
	[cancelado] [bit] NOT NULL,
	[fecha_pagado] [date] NULL,
	[fecha_cancelado] [datetime] NULL,
	[cancelado_por_id] [int] NULL,
	[folder_id] [int] NULL,
	[factura_detalle_id] [int] NULL,
	[producto_codigo] [varchar](50) NULL,
	[subtotal] [numeric](18, 4) NOT NULL,
	[iva] [numeric](18, 6) NOT NULL,
	[total]  AS ([subtotal]*((1)+[iva])),
	[costo_unitario] [numeric](18, 4) NOT NULL,
	[existencia_costo_id] [int] NULL,
	[cantidad] [numeric](18, 4) NOT NULL,
	[producto_id] [int] NULL,
	[remision_id] [int] NULL,
	[remision_detalle_id] [int] NULL,
	[remision_folio] [varchar](100) NULL,
 CONSTRAINT [PK_tbl_gastos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_localidades](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[borrado] [bit] NOT NULL,
	[almacen_id] [int] NOT NULL,
	[nombre] [varchar](50) NOT NULL,
	[codigo] [varchar](50) NULL,
 CONSTRAINT [PK_tbl_localidades] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_monedas](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[clave] [varchar](3) NOT NULL,
	[descripcion] [varchar](100) NOT NULL,
 CONSTRAINT [PK_tbl_monedas] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_nota_credito_detalle](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[nota_credito_id] [int] NOT NULL,
	[producto_id] [int] NULL,
	[codigo] [varchar](100) NULL,
	[concepto] [text] NULL,
	[cantidad] [numeric](18, 6) NOT NULL,
	[precio_unitario] [numeric](18, 6) NOT NULL,
	[importe]  AS ([cantidad]*[precio_unitario]),
	[descuento] [numeric](18, 6) NOT NULL,
	[total]  AS ([cantidad]*[precio_unitario]-[descuento]),
	[unidad_medida_id] [int] NULL,
	[unidad_medida] [varchar](20) NULL,
	[claveprodserv] [varchar](8) NULL,
	[claveunidad] [varchar](3) NULL,
	[iva_porc] [numeric](18, 6) NOT NULL,
	[isr_porc] [numeric](18, 6) NOT NULL,
	[ieps_porc] [numeric](18, 6) NOT NULL,
	[iva] [numeric](18, 6) NOT NULL,
	[ieps] [numeric](18, 6) NOT NULL,
	[ret_iva] [numeric](18, 6) NOT NULL,
	[ret_isr] [numeric](18, 6) NOT NULL,
	[ret_ieps] [numeric](18, 6) NOT NULL,
	[impuestos_trasladados]  AS ([iva]+[ieps]),
	[impuestos_retenidos]  AS (([ret_iva]+[ret_isr])+[ret_ieps]),
	[es_nota] [bit] NOT NULL,
	[objeto_imp] [varchar](2) NULL,
	[orden_compra] [varchar](50) NULL,
 CONSTRAINT [PK_tbl_nota_credito_detalle] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_notas_credito](
	[comprobante_cfdi_id] [int] NOT NULL,
	[iva] [numeric](18, 6) NOT NULL,
	[ieps] [numeric](18, 6) NOT NULL,
	[ret_iva] [numeric](18, 6) NOT NULL,
	[ret_isr] [numeric](18, 6) NOT NULL,
	[ret_ieps] [numeric](18, 6) NOT NULL,
 CONSTRAINT [PK_tbl_notas_credito] PRIMARY KEY CLUSTERED 
(
	[comprobante_cfdi_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_oportunidad_comentarios](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[oportunidad_id] [int] NOT NULL,
	[comentario_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_oportunidad_comentarios] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_oportunidades](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[registry_header_id] [int] NULL,
	[borrado] [bit] NOT NULL,
	[empresa_id] [int] NOT NULL,
	[cliente_id] [int] NULL,
	[folder_id] [int] NULL,
	[numero] [int] NOT NULL,
	[planta] [varchar](100) NULL,
	[contacto] [varchar](50) NULL,
	[tipo_proyecto] [varchar](1) NOT NULL,
	[proyecto] [varchar](255) NULL,
	[prioridad] [int] NOT NULL,
	[sort] [int] NOT NULL,
	[vendedores_id] [varchar](100) NULL,
	[terminado] [bit] NOT NULL,
	[cancelado] [bit] NOT NULL,
	[fecha_creado] [date] NOT NULL,
	[fecha_conclusion] [date] NULL,
	[fecha_terminado] [date] NULL,
	[fecha_cancelado] [date] NULL,
	[fecha_ultima_actualizacion] [date] NULL,
	[fecha_seguimiento] [date] NULL,
	[estatus] [varchar](1) NULL,
	[avance_estatus] [int] NOT NULL,
	[avance_porc] [numeric](18, 2) NOT NULL,
	[oportunidad_estatus] [int] NOT NULL,
	[oportunidad_porc] [numeric](18, 2) NOT NULL,
	[monto] [numeric](18, 4) NOT NULL,
	[moneda_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_oportunidades] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_orden_compra_comentarios](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[orden_compra_id] [int] NOT NULL,
	[comentario_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_orden_compra_comentarios] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_orden_compra_detalle](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[orden_compra_id] [int] NOT NULL,
	[sort] [int] NOT NULL CONSTRAINT [DF_tbl_orden_compra_detalle_sort]  DEFAULT ((0)),
	[producto_id] [int] NULL,
	[concepto] [text] NOT NULL,
	[codigo_proveedor] [varchar](50) NULL,
	[cantidad] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_orden_compra_detalle_cantidad]  DEFAULT ((0)),
	[unidad_medida_id] [int] NULL,
	[precio_unitario] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_orden_compra_detalle_precio_unitario]  DEFAULT ((0)),
	[total]  AS ([cantidad]*[precio_unitario]),
	[es_nota] [bit] NOT NULL CONSTRAINT [DF_tbl_orden_compra_detalle_es_nota]  DEFAULT ((0)),
	[unidad_medida] [varchar](10) NULL,
	[aplicar_inventario] [bit] NOT NULL CONSTRAINT [DF__tbl_orden__aplic__37E53D9E]  DEFAULT ((0)),
	[cantidad_recibida] [numeric](18, 4) NOT NULL CONSTRAINT [DF__tbl_orden__canti__33208881]  DEFAULT ((0)),
	[recibido] [bit] NOT NULL CONSTRAINT [DF__tbl_orden__recib__3414ACBA]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_orden_compra_detalle] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_orden_compra_facturas](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[orden_compra_id] [int] NOT NULL,
	[factura_numero] [varchar](50) NOT NULL,
	[total] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_orden_compra_facturas_importe]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_orden_compra_facturas] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_orden_compra_terminos_condiciones](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[orden_compra_id] [int] NOT NULL,
	[sort] [int] NOT NULL,
	[descripcion] [text] NOT NULL,
 CONSTRAINT [PK_tbl_orden_compra_terminos_condiciones] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_ordenes_compra](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[borrado] [bit] NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_borrado]  DEFAULT ((0)),
	[proveedor_id] [int] NULL,
	[proveedor_contacto_id] [int] NULL,
	[cliente_id] [int] NULL,
	[cliente_contacto_id] [int] NULL,
	[fecha] [datetime] NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_fecha]  DEFAULT (getdate()),
	[prefijo_numero] [int] NULL,
	[numero] [varchar](50) NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_numero]  DEFAULT ((0)),
	[descripcion] [varchar](255) NULL,
	[terminos_pago] [varchar](50) NULL,
	[nota] [text] NULL,
	[subtotal] [numeric](18, 4) NULL CONSTRAINT [DF_tbl_ordenes_compra_subtotal]  DEFAULT ((0)),
	[descuento] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_descuento]  DEFAULT ((0)),
	[impuesto_porc] [numeric](5, 4) NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_impuesto_porc]  DEFAULT ((0)),
	[impuesto]  AS (([subtotal]-[descuento])*[impuesto_porc]),
	[total]  AS (([subtotal]-[descuento])*((1)+[impuesto_porc])),
	[pago] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_pago]  DEFAULT ((0)),
	[desglosar_impuesto] [bit] NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_desglosar_impuesto]  DEFAULT ((1)),
	[moneda_id] [int] NOT NULL,
	[tipo_cambio] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_tipo_cambio]  DEFAULT ((1)),
	[total_recibido] [numeric](18, 4) NOT NULL CONSTRAINT [DF__tbl_orden__total__6AA5C795]  DEFAULT ((0)),
	[guardado] [bit] NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_guardado]  DEFAULT ((0)),
	[aprobado] [bit] NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_aprobado]  DEFAULT ((0)),
	[pagado] [bit] NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_pagado]  DEFAULT ((0)),
	[cancelado] [bit] NOT NULL CONSTRAINT [DF_tbl_ordenes_compra_cancelado]  DEFAULT ((0)),
	[fecha_aprobado] [datetime] NULL,
	[fecha_pagado] [datetime] NULL,
	[fecha_cancelado] [datetime] NULL,
	[aprobado_por] [varchar](255) NULL,
	[aprobado_por_id] [int] NULL,
	[cancelado_por_id] [int] NULL,
	[registry_header_id] [int] NULL,
	[folder_id] [int] NULL,
	[direccion_envio_id] [int] NULL,
	[recibido] [bit] NOT NULL CONSTRAINT [DF__tbl_orden__recib__336AA144]  DEFAULT ((0)),
	[recibido_parcial] [bit] NOT NULL CONSTRAINT [DF__tbl_orden__recib__345EC57D]  DEFAULT ((0)),
	[entrada_id] [int] NULL,
	[entrada_id_list] [varchar](255) NULL,
	[orden_compra_relacionada_id] [int] NULL,
 CONSTRAINT [PK_tbl_ordenes_compra] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_producto_configcfdi](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[producto_id] [int] NOT NULL,
	[cat_claveprodserv] [varchar](8) NULL,
	[iva_porc] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_producto_configcfdi_iva_porc]  DEFAULT ((0)),
	[iva_aplicar] [bit] NOT NULL CONSTRAINT [DF_tbl_producto_configcfdi_iva_aplicar]  DEFAULT ((1)),
	[iva_gravado] [bit] NOT NULL CONSTRAINT [DF_tbl_producto_configcfdi_iva_gravado]  DEFAULT ((0)),
	[iva_exento] [bit] NOT NULL CONSTRAINT [DF_tbl_producto_configcfdi_iva_exento]  DEFAULT ((0)),
	[ieps_porc] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_producto_configcfdi_ieps_porc]  DEFAULT ((0)),
	[ieps_aplicar] [bit] NOT NULL CONSTRAINT [DF_tbl_producto_configcfdi_ieps_aplicar]  DEFAULT ((0)),
	[ieps_exento] [bit] NOT NULL CONSTRAINT [DF_tbl_producto_configcfdi_ieps_exento]  DEFAULT ((0)),
	[ieps_cuota] [bit] NOT NULL CONSTRAINT [DF_tbl_producto_configcfdi_ieps_cuota]  DEFAULT ((0)),
	[ieps_desglosado] [bit] NOT NULL CONSTRAINT [DF_tbl_producto_configcfdi_ieps_desglosado]  DEFAULT ((0)),
	[ret_iva_porc] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_producto_configcfdi_ret_iva_porc]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_producto_configcfdi] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_producto_unidades_medida](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[producto_id] [int] NOT NULL,
	[unidad_medida_id] [int] NOT NULL,
	[factor] [numeric](18, 4) NOT NULL,
	[display_name] [varchar](20) NULL,
	[invertido] [bit] NOT NULL,
 CONSTRAINT [PK_tbl_producto_unidades_medida] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_productos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[borrado] [bit] NOT NULL CONSTRAINT [DF_tbl_productos_borrado]  DEFAULT ((0)),
	[activo] [bit] NOT NULL CONSTRAINT [DF_tbl_productos_activo]  DEFAULT ((1)),
	[codigo] [varchar](50) NULL,
	[nombre] [text] NULL,
	[codigo_barras] [varchar](255) NULL,
	[imagen_path] [text] NULL,
	[aplicar_inventario] [bit] NOT NULL CONSTRAINT [DF_tbl_productos_aplicar_inventario]  DEFAULT ((1)),
	[unidad_medida_entrada_id] [int] NULL,
	[unidad_medida_salida_id] [int] NULL,
	[unidad_medida_factor] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_productos_unidad_medida_factor]  DEFAULT ((1)),
	[minimo] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_productos_minimo]  DEFAULT ((0)),
	[maximo] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_productos_maximo]  DEFAULT ((0)),
	[estructurado] [bit] NOT NULL CONSTRAINT [DF_tbl_productos_estructurado]  DEFAULT ((0)),
	[permitir_negativos] [bit] NOT NULL CONSTRAINT [DF_tbl_productos_permitir_negativos]  DEFAULT ((0)),
	[peso_kg] [numeric](18, 6) NOT NULL CONSTRAINT [DF_tbl_productos_peso_kg]  DEFAULT ((0)),
	[cuenta] [varchar](20) NULL,
	[precio_unitario] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_productos_precio_unitario]  DEFAULT ((0)),
	[costo_unitario] [numeric](18, 4) NOT NULL CONSTRAINT [DF_tbl_productos_cotso_unitario]  DEFAULT ((0)),
	[moneda_precio_id] [int] NOT NULL,
	[moneda_costo_id] [int] NOT NULL,
	[registry_header_id] [int] NULL,
 CONSTRAINT [PK_tbl_productos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_proveedor_contactos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[proveedor_id] [int] NOT NULL,
	[contacto] [varchar](255) NOT NULL,
	[telefono] [varchar](20) NULL,
	[correo] [varchar](255) NULL,
	[puesto] [varchar](100) NULL,
	[deleted] [bit] NOT NULL DEFAULT ((0)),
 CONSTRAINT [PK_tbl_proveedor_contactos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_proveedor_direcciones](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[proveedor_id] [int] NOT NULL,
	[direccion_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_proveedor_direcciones] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_proveedores](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[borrado] [bit] NOT NULL CONSTRAINT [DF_tbl_proveedores_borrado]  DEFAULT ((0)),
	[activo] [bit] NOT NULL CONSTRAINT [DF_tbl_proveedores_activo]  DEFAULT ((1)),
	[direccion_id] [int] NULL,
	[numero] [int] NOT NULL CONSTRAINT [DF_tbl_proveedores_numero]  DEFAULT ((0)),
	[nombre] [varchar](255) NOT NULL,
	[rfc] [varchar](20) NULL,
	[nombre_fiscal] [varchar](255) NULL,
	[id_fiscal] [varchar](40) NULL,
	[impuesto_porc] [numeric](5, 4) NOT NULL CONSTRAINT [DF_tbl_proveedores_impuesto_porc_1]  DEFAULT ((0)),
	[registry_header_id] [int] NULL,
	[periodo_pago] [int] NULL,
	[dia_de_pago] [int] NULL,
 CONSTRAINT [PK_tbl_proveedores] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_registry_header](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[fecha_creado] [datetime] NOT NULL CONSTRAINT [DF_tbl_registry_header_fecha_creado]  DEFAULT (getdate()),
	[fecha_modificado] [datetime] NULL,
	[fecha_borrado] [datetime] NULL,
	[creado_por_id] [int] NULL,
	[modificado_por_id] [int] NULL,
	[borrado_por_id] [int] NULL,
 CONSTRAINT [PK_tbl_registry_header] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_registry_header_log](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[registry_header_id] [int] NOT NULL,
	[user_id] [int] NOT NULL,
	[fecha] [datetime] NOT NULL CONSTRAINT [DF_tbl_registry_header_log_fecha]  DEFAULT (getdate()),
	[descripcion] [varchar](100) NOT NULL,
	[added] [bit] NOT NULL CONSTRAINT [DF_tbl_registry_header_log_added]  DEFAULT ((0)),
	[modified] [bit] NOT NULL CONSTRAINT [DF_tbl_registry_header_log_modified]  DEFAULT ((0)),
	[deleted] [bit] NOT NULL,
	[table_name] [varchar](255) NOT NULL,
	[table_id] [int] NOT NULL,
	[obj_name] [varchar](255) NULL,
	[obj_ref] [varchar](255) NULL,
 CONSTRAINT [PK_tbl_registry_header_log] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_remision_detalle](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[remision_id] [int] NOT NULL,
	[producto_id] [int] NULL,
	[codigo] [varchar](100) NULL,
	[concepto] [text] NOT NULL,
	[cantidad] [numeric](18, 6) NOT NULL,
	[precio_unitario] [numeric](18, 6) NOT NULL,
	[importe]  AS ([cantidad]*[precio_unitario]),
	[descuento] [numeric](18, 6) NOT NULL,
	[total]  AS ([cantidad]*[precio_unitario]-[descuento]),
	[unidad_medida_id] [int] NULL,
	[unidad_medida] [varchar](20) NULL,
	[impuesto_porc] [numeric](18, 6) NOT NULL,
	[impuesto] [numeric](18, 6) NOT NULL,
	[es_nota] [bit] NOT NULL,
	[orden_compra] [varchar](50) NULL,
	[gasto] [numeric](18, 6) NOT NULL,
	[aplicar_inventario] [bit] NOT NULL,
	[inventario_procesado] [bit] NOT NULL,
	[salida_detalle_id] [int] NULL,
	[costos_generados] [bit] NOT NULL,
 CONSTRAINT [PK_tbl_remision_detalle] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_remisiones](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[registry_header_id] [int] NULL,
	[borrado] [bit] NOT NULL,
	[empresa_id] [int] NOT NULL,
	[cliente_id] [int] NOT NULL,
	[fecha] [date] NOT NULL,
	[numero] [int] NOT NULL,
	[descripcion] [varchar](255) NULL,
	[nota] [text] NULL,
	[subtotal] [numeric](18, 6) NOT NULL,
	[descuento] [numeric](18, 6) NOT NULL,
	[impuesto] [numeric](18, 6) NOT NULL,
	[total]  AS (([subtotal]-[descuento])+[impuesto]),
	[moneda_id] [int] NOT NULL,
	[tipo_cambio] [numeric](18, 6) NOT NULL,
	[guardado] [bit] NOT NULL,
	[cancelado] [bit] NOT NULL,
	[fecha_cancelado] [datetime] NULL,
	[cancelado_por_id] [int] NULL,
	[vendedor_id] [int] NULL,
	[vendedor] [varchar](100) NULL,
	[orden_compra] [varchar](100) NULL,
	[costo] [numeric](18, 6) NOT NULL,
	[aplicar_inventario] [bit] NOT NULL,
	[inventario_parcial] [bit] NOT NULL,
	[inventario_procesado] [bit] NOT NULL,
	[salida_id] [int] NULL,
	[salida_id_list] [varchar](255) NULL,
	[factura_id] [int] NULL,
	[estatus] [int] NOT NULL,
 CONSTRAINT [PK_tbl_remisiones] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_salida_detalle](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[salida_id] [int] NOT NULL,
	[almacen_id] [int] NOT NULL,
	[localidad_id] [int] NULL,
	[existencia_id] [int] NULL,
	[producto_id] [int] NOT NULL,
	[cantidad] [numeric](18, 4) NOT NULL,
	[unidad_medida_id] [int] NOT NULL,
	[unidad_medida_factor] [numeric](18, 4) NOT NULL,
	[procesado] [bit] NOT NULL,
 CONSTRAINT [PK_tbl_salida_detalle] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_salida_detalle_costos](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[salida_detalle_id] [int] NOT NULL,
	[existencia_costo_id] [int] NOT NULL,
	[fecha] [date] NOT NULL,
	[cantidad] [numeric](18, 4) NOT NULL,
 CONSTRAINT [PK_tbl_salida_detalle_costos] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_salidas](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[creado_por_id] [int] NOT NULL,
	[fecha] [datetime] NOT NULL,
	[numero] [int] NOT NULL,
	[referencia] [varchar](50) NULL,
	[nota] [text] NULL,
	[origen] [varchar](20) NOT NULL,
	[enlazado] [bit] NOT NULL,
	[procesado] [bit] NOT NULL,
	[fecha_procesado] [datetime] NULL,
	[procesado_por_id] [int] NULL,
	[cancelado] [bit] NOT NULL,
	[fecha_cancelado] [datetime] NULL,
	[cancelado_por_id] [int] NULL,
	[costos_procesado] [bit] NOT NULL,
 CONSTRAINT [PK_tbl_salidas] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_app_roles](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [varchar](30) NOT NULL,
	[admin] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_app_roles_admin]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_sys_app_roles] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_configs](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[app_name] [varchar](10) NOT NULL,
	[config_key] [varchar](50) NOT NULL,
	[config_value] [text] NOT NULL,
 CONSTRAINT [PK_tbl_sys_configs] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_log](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[date] [datetime] NOT NULL CONSTRAINT [DF_tbl_sys_log_date]  DEFAULT (getdate()),
	[app_name] [varchar](10) NULL,
	[message] [text] NULL,
 CONSTRAINT [PK_tbl_sys_log] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_log_error](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[date] [datetime] NOT NULL CONSTRAINT [DF_tbl_sys_log_error_date]  DEFAULT (getdate()),
	[app_name] [varchar](10) NULL,
	[message] [text] NULL,
	[unhandled] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_log_error_unhandled]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_sys_log_error] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_menu_options](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[menu_section_id] [int] NOT NULL,
	[option_id] [int] NULL,
	[sort] [int] NOT NULL CONSTRAINT [DF_tbl_sys_menu_options_sort]  DEFAULT ((0)),
	[name] [varchar](100) NOT NULL,
	[label] [varchar](50) NULL,
	[description] [varchar](255) NULL,
	[url] [varchar](255) NULL,
	[image_path] [varchar](255) NULL,
	[visible] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_menu_options_visible]  DEFAULT ((1)),
	[admin] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_menu_options_admin]  DEFAULT ((0)),
	[app_name] [varchar](10) NULL,
 CONSTRAINT [PK_tbl_sys_menu_options] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [IX_tbl_sys_menu_options_name] UNIQUE NONCLUSTERED 
(
	[name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_menu_sections](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[menu_section_parent_id] [int] NULL,
	[option_id] [int] NULL,
	[sort] [int] NOT NULL CONSTRAINT [DF_tbl_sys_menu_sections_sort]  DEFAULT ((0)),
	[name] [varchar](100) NOT NULL,
	[label] [varchar](50) NULL,
	[description] [varchar](255) NULL,
	[url] [varchar](255) NULL,
	[image_path] [varchar](255) NULL,
	[visible] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_menu_sections_visible]  DEFAULT ((1)),
	[module] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_menu_sections_module]  DEFAULT ((0)),
	[admin] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_menu_sections_admin]  DEFAULT ((0)),
	[app_name] [varchar](10) NULL,
 CONSTRAINT [PK_tbl_sys_menu_sections] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [IX_tbl_sys_menu_sections_name] UNIQUE NONCLUSTERED 
(
	[name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_options](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [varchar](100) NULL,
	[description] [varchar](255) NULL,
	[url] [varchar](255) NULL,
	[app_name] [varchar](10) NULL,
 CONSTRAINT [PK_tbl_sys_options] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_sys_permissions](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[role_id] [int] NULL,
	[user_id] [int] NULL,
	[option_id] [int] NOT NULL,
	[access] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_permissions_acceso]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_sys_permissions] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_roles](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [varchar](100) NOT NULL,
	[admin] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_roles_admin]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_sys_roles] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_settings](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[setting_key] [varchar](50) NOT NULL,
	[setting_value] [text] NOT NULL,
 CONSTRAINT [PK_tbl_sys_settings] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_user_configs](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[user_id] [int] NOT NULL,
	[config_key] [varchar](50) NOT NULL,
	[config_value] [text] NOT NULL,
 CONSTRAINT [PK_tbl_sys_user_configs] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_sys_users](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[app_role_id] [int] NOT NULL,
	[role_id] [int] NULL,
	[username] [varchar](20) NOT NULL,
	[password] [varchar](100) NULL,
	[name] [varchar](50) NOT NULL,
	[email] [varchar](255) NULL,
	[photo_path] [text] NULL,
	[password_reset] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_users_contrasena_reset]  DEFAULT ((1)),
	[active] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_users_activo]  DEFAULT ((1)),
	[deleted] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_users_borrado]  DEFAULT ((0)),
	[date_added] [datetime] NOT NULL CONSTRAINT [DF_tbl_sys_users_fecha_alta]  DEFAULT (getdate()),
	[date_modified] [datetime] NULL,
	[date_deleted] [datetime] NULL,
	[date_last_login] [datetime] NULL,
	[sys_owner] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_users_sys_owner]  DEFAULT ((0)),
	[app_admin] [bit] NOT NULL CONSTRAINT [DF_tbl_sys_users_app_admin]  DEFAULT ((0)),
	[salt] [varchar](100) NULL,
 CONSTRAINT [PK_tbl_sys_users] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_terminos_condiciones](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[area] [varchar](10) NOT NULL,
	[sort] [int] NOT NULL,
	[descripcion] [text] NOT NULL,
 CONSTRAINT [PK_tbl_terminos_condiciones] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_tipo_cambio](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[fecha] [date] NOT NULL,
	[tipocambio] [numeric](18, 6) NOT NULL,
 CONSTRAINT [PK_tbl_tipo_cambio] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_unidades_medida](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](50) NOT NULL,
	[abreviacion] [varchar](5) NOT NULL,
	[cat_claveunidad] [varchar](5) NULL,
	[empresa_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_unidades_medida] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_user_log](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[user_id] [int] NOT NULL,
	[fecha] [datetime] NOT NULL,
	[descripcion] [varchar](100) NOT NULL,
	[tipo] [varchar](100) NOT NULL,
 CONSTRAINT [PK_tbl_user_log] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbl_users](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[sys_user_id] [int] NOT NULL,
 CONSTRAINT [PK_tbl_users] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tbl_vendedores](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[empresa_id] [int] NOT NULL,
	[fecha_alta] [datetime] NOT NULL CONSTRAINT [DF_tbl_vendedores_fecha_alta]  DEFAULT (getdate()),
	[nombre] [varchar](100) NOT NULL,
	[borrado] [bit] NOT NULL CONSTRAINT [DF_tbl_vendedores_borrado]  DEFAULT ((0)),
 CONSTRAINT [PK_tbl_vendedores] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_tbl_cotizaciones] ON [dbo].[tbl_cotizaciones]
(
	[empresa_id] ASC,
	[prefijo_numero] ASC,
	[numero] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_tbl_users_sys_user_id] ON [dbo].[tbl_users]
(
	[sys_user_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[tbl_almacenes] ADD  CONSTRAINT [DF_tbl_almacenes_borrado]  DEFAULT ((0)) FOR [borrado]
GO
ALTER TABLE [dbo].[tbl_almacenes] ADD  CONSTRAINT [DF_tbl_almacenes_activo]  DEFAULT ((1)) FOR [activo]
GO
ALTER TABLE [dbo].[tbl_almacenes] ADD  CONSTRAINT [DF_tbl_almacenes_default_entrada]  DEFAULT ((0)) FOR [default_entrada]
GO
ALTER TABLE [dbo].[tbl_almacenes] ADD  CONSTRAINT [DF_tbl_almacenes_default_salida]  DEFAULT ((0)) FOR [default_salida]
GO
ALTER TABLE [dbo].[tbl_almacenes] ADD  CONSTRAINT [DF_tbl_almacenes_estructurado]  DEFAULT ((0)) FOR [estructurado]
GO
ALTER TABLE [dbo].[tbl_almacenes] ADD  CONSTRAINT [DF_tbl_almacenes_fifo]  DEFAULT ((1)) FOR [fifo]
GO
ALTER TABLE [dbo].[tbl_comentarios] ADD  CONSTRAINT [DF_tbl_comentarios_fecha]  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] ADD  CONSTRAINT [DF_tbl_conteo_ciclico_registros_cantidad_actual]  DEFAULT ((0)) FOR [cantidad_actual]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] ADD  CONSTRAINT [DF_tbl_conteo_ciclico_registros_cantidad_nueva]  DEFAULT ((0)) FOR [cantidad_nueva]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] ADD  CONSTRAINT [DF_tbl_conteo_ciclico_registros_capturado]  DEFAULT ((0)) FOR [capturado]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] ADD  CONSTRAINT [DF_tbl_conteo_ciclico_registros_procesado]  DEFAULT ((0)) FOR [procesado]
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos] ADD  CONSTRAINT [DF_tbl_conteos_ciclicos_fecha]  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos] ADD  CONSTRAINT [DF_tbl_conteos_ciclicos_numero]  DEFAULT ((0)) FOR [numero]
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos] ADD  CONSTRAINT [DF_tbl_conteos_ciclicos_capturado]  DEFAULT ((0)) FOR [capturado]
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos] ADD  CONSTRAINT [DF_tbl_conteos_ciclicos_completado]  DEFAULT ((0)) FOR [completado]
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos] ADD  CONSTRAINT [DF_tbl_conteos_ciclicos_cancelado]  DEFAULT ((0)) FOR [cancelado]
GO
ALTER TABLE [dbo].[tbl_cuenta_por_pagar_pagos] ADD  CONSTRAINT [DF_tbl_cuenta_por_pagar_pagos_fecha]  DEFAULT (getdate()) FOR [fecha_pago]
GO
ALTER TABLE [dbo].[tbl_cuenta_por_pagar_pagos] ADD  CONSTRAINT [DF_tbl_cuenta_por_pagar_pagos_importe]  DEFAULT ((0)) FOR [importe]
GO
ALTER TABLE [dbo].[tbl_cuenta_por_pagar_pagos] ADD  CONSTRAINT [DF_tbl_cuenta_por_pagar_pagos_tipo_cambio]  DEFAULT ((1)) FOR [tipo_cambio]
GO
ALTER TABLE [dbo].[tbl_cuenta_por_pagar_pagos] ADD  CONSTRAINT [DF_tbl_cuenta_por_pagar_pagos_tipo_cambio_real]  DEFAULT ((1)) FOR [tipo_cambio_real]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] ADD  CONSTRAINT [DF_tbl_cuentas_por_pagar_borrado]  DEFAULT ((0)) FOR [borrado]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] ADD  CONSTRAINT [DF_tbl_cuentas_por_pagar_importe]  DEFAULT ((0)) FOR [total]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] ADD  CONSTRAINT [DF_tbl_cuentas_por_pagar_pago]  DEFAULT ((0)) FOR [pago]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] ADD  CONSTRAINT [DF_tbl_cuentas_por_pagar_pagado]  DEFAULT ((0)) FOR [pagado]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] ADD  CONSTRAINT [DF_tbl_cuentas_por_pagar_cancelado]  DEFAULT ((0)) FOR [cancelado]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] ADD  CONSTRAINT [DF_tbl_entrada_detalle_cantidad]  DEFAULT ((0)) FOR [cantidad]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] ADD  CONSTRAINT [DF_tbl_entrada_detalle_unidad_medida_factor]  DEFAULT ((1)) FOR [unidad_medida_factor]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] ADD  CONSTRAINT [DF_tbl_entrada_detalle_procesado]  DEFAULT ((0)) FOR [procesado]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] ADD  DEFAULT ((0)) FOR [costo]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] ADD  DEFAULT ((1)) FOR [tipo_cambio]
GO
ALTER TABLE [dbo].[tbl_entradas] ADD  CONSTRAINT [DF_tbl_entradas_fecha]  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[tbl_entradas] ADD  CONSTRAINT [DF_tbl_entradas_numero_1]  DEFAULT ((0)) FOR [numero]
GO
ALTER TABLE [dbo].[tbl_entradas] ADD  CONSTRAINT [DF_tbl_entradas_tipo]  DEFAULT ('Entrada') FOR [origen]
GO
ALTER TABLE [dbo].[tbl_entradas] ADD  CONSTRAINT [DF_tbl_entradas_enlazado]  DEFAULT ((0)) FOR [enlazado]
GO
ALTER TABLE [dbo].[tbl_entradas] ADD  CONSTRAINT [DF_tbl_entradas_procesada]  DEFAULT ((0)) FOR [procesado]
GO
ALTER TABLE [dbo].[tbl_entradas] ADD  CONSTRAINT [DF_tbl_entradas_cancelado]  DEFAULT ((0)) FOR [cancelado]
GO
ALTER TABLE [dbo].[tbl_existencia_costos] ADD  CONSTRAINT [DF_tbl_existencia_costos_fecha]  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[tbl_existencia_costos] ADD  CONSTRAINT [DF_tbl_existencia_costos_costo]  DEFAULT ((0)) FOR [costo]
GO
ALTER TABLE [dbo].[tbl_existencia_costos] ADD  CONSTRAINT [DF_tbl_existencia_costos_tipo_cambio]  DEFAULT ((1)) FOR [tipo_cambio]
GO
ALTER TABLE [dbo].[tbl_existencia_costos] ADD  CONSTRAINT [DF_tbl_existencia_costos_cantidad]  DEFAULT ((0)) FOR [cantidad]
GO
ALTER TABLE [dbo].[tbl_existencia_movimientos] ADD  CONSTRAINT [DF_tbl_existencia_movimientos_fecha]  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[tbl_existencia_movimientos] ADD  CONSTRAINT [DF_tbl_existencia_movimientos_cantidad]  DEFAULT ((0)) FOR [cantidad]
GO
ALTER TABLE [dbo].[tbl_existencia_movimientos] ADD  CONSTRAINT [DF_tbl_existencia_movimientos_saldo]  DEFAULT ((0)) FOR [saldo]
GO
ALTER TABLE [dbo].[tbl_existencias] ADD  CONSTRAINT [DF_tbl_existencias_fecha_creado]  DEFAULT (getdate()) FOR [fecha_creado]
GO
ALTER TABLE [dbo].[tbl_existencias] ADD  CONSTRAINT [DF_tbl_existencias_existencia_1]  DEFAULT ((0)) FOR [cantidad]
GO
ALTER TABLE [dbo].[tbl_gastos] ADD  CONSTRAINT [DF_tbl_gastos_borrado]  DEFAULT ((0)) FOR [borrado]
GO
ALTER TABLE [dbo].[tbl_gastos] ADD  CONSTRAINT [DF_tbl_gastos_fecha]  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[tbl_gastos] ADD  CONSTRAINT [DF_tbl_gastos_numero]  DEFAULT ((0)) FOR [numero]
GO
ALTER TABLE [dbo].[tbl_gastos] ADD  CONSTRAINT [DF_tbl_gastos_tipo_cambio]  DEFAULT ((1)) FOR [tipo_cambio]
GO
ALTER TABLE [dbo].[tbl_gastos] ADD  CONSTRAINT [DF_tbl_gastos_pagado]  DEFAULT ((0)) FOR [pagado]
GO
ALTER TABLE [dbo].[tbl_gastos] ADD  CONSTRAINT [DF_tbl_gastos_cancelado]  DEFAULT ((0)) FOR [cancelado]
GO
ALTER TABLE [dbo].[tbl_gastos] ADD  DEFAULT ((0)) FOR [subtotal]
GO
ALTER TABLE [dbo].[tbl_gastos] ADD  DEFAULT ((0)) FOR [iva]
GO
ALTER TABLE [dbo].[tbl_gastos] ADD  DEFAULT ((0)) FOR [costo_unitario]
GO
ALTER TABLE [dbo].[tbl_gastos] ADD  DEFAULT ((0)) FOR [cantidad]
GO
ALTER TABLE [dbo].[tbl_localidades] ADD  CONSTRAINT [DF_tbl_localidades_borrado]  DEFAULT ((0)) FOR [borrado]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_cantidad]  DEFAULT ((0)) FOR [cantidad]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_precio_unitario]  DEFAULT ((0)) FOR [precio_unitario]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_descuento]  DEFAULT ((0)) FOR [descuento]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_iva_porc]  DEFAULT ((0)) FOR [iva_porc]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_isr_porc]  DEFAULT ((0)) FOR [isr_porc]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_ieps_porc]  DEFAULT ((0)) FOR [ieps_porc]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_iva]  DEFAULT ((0)) FOR [iva]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_ieps]  DEFAULT ((0)) FOR [ieps]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_ret_iva]  DEFAULT ((0)) FOR [ret_iva]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_ret_isr]  DEFAULT ((0)) FOR [ret_isr]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_ret_ieps]  DEFAULT ((0)) FOR [ret_ieps]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] ADD  CONSTRAINT [DF_tbl_nota_credito_detalle_es_nota]  DEFAULT ((0)) FOR [es_nota]
GO
ALTER TABLE [dbo].[tbl_notas_credito] ADD  CONSTRAINT [DF_tbl_notas_credito_iva]  DEFAULT ((0)) FOR [iva]
GO
ALTER TABLE [dbo].[tbl_notas_credito] ADD  CONSTRAINT [DF_tbl_notas_credito_ieps]  DEFAULT ((0)) FOR [ieps]
GO
ALTER TABLE [dbo].[tbl_notas_credito] ADD  CONSTRAINT [DF_tbl_notas_credito_ret_iva]  DEFAULT ((0)) FOR [ret_iva]
GO
ALTER TABLE [dbo].[tbl_notas_credito] ADD  CONSTRAINT [DF_tbl_notas_credito_ret_isr]  DEFAULT ((0)) FOR [ret_isr]
GO
ALTER TABLE [dbo].[tbl_notas_credito] ADD  CONSTRAINT [DF_tbl_notas_credito_ret_ieps]  DEFAULT ((0)) FOR [ret_ieps]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_deleted]  DEFAULT ((0)) FOR [borrado]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_numero]  DEFAULT ((0)) FOR [numero]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_prioridad]  DEFAULT ((0)) FOR [prioridad]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_sort]  DEFAULT ((0)) FOR [sort]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_terminado]  DEFAULT ((0)) FOR [terminado]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_cancelado]  DEFAULT ((0)) FOR [cancelado]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_fecha_creado]  DEFAULT (getdate()) FOR [fecha_creado]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_avance_estatus]  DEFAULT ((0)) FOR [avance_estatus]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_avance_porc]  DEFAULT ((0)) FOR [avance_porc]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_oportunidad_estatus]  DEFAULT ((0)) FOR [oportunidad_estatus]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF_tbl_oportunidades_oportunidad_porc]  DEFAULT ((0)) FOR [oportunidad_porc]
GO
ALTER TABLE [dbo].[tbl_oportunidades] ADD  CONSTRAINT [DF__tbl_oport__monto__41399DAE]  DEFAULT ((0)) FOR [monto]
GO
ALTER TABLE [dbo].[tbl_producto_unidades_medida] ADD  CONSTRAINT [DF_tbl_producto_unidades_medida_factor]  DEFAULT ((1)) FOR [factor]
GO
ALTER TABLE [dbo].[tbl_producto_unidades_medida] ADD  CONSTRAINT [DF_tbl_producto_unidades_medida_invertido]  DEFAULT ((0)) FOR [invertido]
GO
ALTER TABLE [dbo].[tbl_remision_detalle] ADD  CONSTRAINT [DF_tbl_remision_detalle_cantidad]  DEFAULT ((0)) FOR [cantidad]
GO
ALTER TABLE [dbo].[tbl_remision_detalle] ADD  CONSTRAINT [DF_tbl_remision_detalle_precio_unitario]  DEFAULT ((0)) FOR [precio_unitario]
GO
ALTER TABLE [dbo].[tbl_remision_detalle] ADD  CONSTRAINT [DF_tbl_remision_detalle_descuento]  DEFAULT ((0)) FOR [descuento]
GO
ALTER TABLE [dbo].[tbl_remision_detalle] ADD  CONSTRAINT [DF_tbl_remision_detalle_iva_porc]  DEFAULT ((0)) FOR [impuesto_porc]
GO
ALTER TABLE [dbo].[tbl_remision_detalle] ADD  CONSTRAINT [DF_tbl_remision_detalle_impuesto]  DEFAULT ((0)) FOR [impuesto]
GO
ALTER TABLE [dbo].[tbl_remision_detalle] ADD  CONSTRAINT [DF_tbl_remision_detalle_es_nota]  DEFAULT ((0)) FOR [es_nota]
GO
ALTER TABLE [dbo].[tbl_remision_detalle] ADD  CONSTRAINT [DF_tbl_remision_detalle_gasto]  DEFAULT ((0)) FOR [gasto]
GO
ALTER TABLE [dbo].[tbl_remision_detalle] ADD  CONSTRAINT [DF_tbl_remision_detalle_aplicar_inventario]  DEFAULT ((0)) FOR [aplicar_inventario]
GO
ALTER TABLE [dbo].[tbl_remision_detalle] ADD  CONSTRAINT [DF_tbl_remision_detalle_inventario_procesado]  DEFAULT ((0)) FOR [inventario_procesado]
GO
ALTER TABLE [dbo].[tbl_remision_detalle] ADD  DEFAULT ((0)) FOR [costos_generados]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_borrado]  DEFAULT ((0)) FOR [borrado]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_fecha]  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_numero]  DEFAULT ((0)) FOR [numero]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_subtotal]  DEFAULT ((0)) FOR [subtotal]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_descuento]  DEFAULT ((0)) FOR [descuento]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_impuesto]  DEFAULT ((0)) FOR [impuesto]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_tipo_cambio]  DEFAULT ((1)) FOR [tipo_cambio]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_guardado]  DEFAULT ((0)) FOR [guardado]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_cancelado]  DEFAULT ((0)) FOR [cancelado]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_costo]  DEFAULT ((0)) FOR [costo]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_aplicar_inventario]  DEFAULT ((0)) FOR [aplicar_inventario]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_inventario_parcial]  DEFAULT ((0)) FOR [inventario_parcial]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  CONSTRAINT [DF_tbl_remisiones_inventario_procesado]  DEFAULT ((0)) FOR [inventario_procesado]
GO
ALTER TABLE [dbo].[tbl_remisiones] ADD  DEFAULT ((0)) FOR [estatus]
GO
ALTER TABLE [dbo].[tbl_salida_detalle] ADD  CONSTRAINT [DF_tbl_salida_detalle_cantidad]  DEFAULT ((0)) FOR [cantidad]
GO
ALTER TABLE [dbo].[tbl_salida_detalle] ADD  CONSTRAINT [DF_tbl_salida_detalle_unidad_medida_factor]  DEFAULT ((1)) FOR [unidad_medida_factor]
GO
ALTER TABLE [dbo].[tbl_salida_detalle] ADD  CONSTRAINT [DF_tbl_salida_detalle_procesado]  DEFAULT ((0)) FOR [procesado]
GO
ALTER TABLE [dbo].[tbl_salida_detalle_costos] ADD  CONSTRAINT [DF_tbl_salida_detalle_costos_fecha]  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[tbl_salida_detalle_costos] ADD  CONSTRAINT [DF_tbl_salida_detalle_costos_cantidad]  DEFAULT ((0)) FOR [cantidad]
GO
ALTER TABLE [dbo].[tbl_salidas] ADD  CONSTRAINT [DF_tbl_salidas_fecha]  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[tbl_salidas] ADD  CONSTRAINT [DF_tbl_salidas_numero]  DEFAULT ((0)) FOR [numero]
GO
ALTER TABLE [dbo].[tbl_salidas] ADD  CONSTRAINT [DF_tbl_salidas_origen]  DEFAULT ('Entrada') FOR [origen]
GO
ALTER TABLE [dbo].[tbl_salidas] ADD  CONSTRAINT [DF_tbl_salidas_enlazado]  DEFAULT ((0)) FOR [enlazado]
GO
ALTER TABLE [dbo].[tbl_salidas] ADD  CONSTRAINT [DF_tbl_salidas_procesado]  DEFAULT ((0)) FOR [procesado]
GO
ALTER TABLE [dbo].[tbl_salidas] ADD  CONSTRAINT [DF_tbl_salidas_cancelado]  DEFAULT ((0)) FOR [cancelado]
GO
ALTER TABLE [dbo].[tbl_salidas] ADD  DEFAULT ((0)) FOR [costos_procesado]
GO
ALTER TABLE [dbo].[tbl_user_log] ADD  CONSTRAINT [DF_tbl_user_log_fecha]  DEFAULT (getdate()) FOR [fecha]
GO
ALTER TABLE [dbo].[tbl_almacenes]  WITH CHECK ADD  CONSTRAINT [FK_tbl_almacenes_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_almacenes] CHECK CONSTRAINT [FK_tbl_almacenes_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_almacenes]  WITH CHECK ADD  CONSTRAINT [FK_tbl_almacenes_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_almacenes] CHECK CONSTRAINT [FK_tbl_almacenes_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_archivos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_archivos_tbl_folders] FOREIGN KEY([folder_id])
REFERENCES [dbo].[tbl_folders] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_archivos] CHECK CONSTRAINT [FK_tbl_archivos_tbl_folders]
GO
ALTER TABLE [dbo].[tbl_cliente_configcfdi]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cliente_configcfdi_tbl_clientes] FOREIGN KEY([cliente_id])
REFERENCES [dbo].[tbl_clientes] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cliente_configcfdi] CHECK CONSTRAINT [FK_tbl_cliente_configcfdi_tbl_clientes]
GO
ALTER TABLE [dbo].[tbl_cliente_contactos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cliente_contactos_tbl_clientes] FOREIGN KEY([cliente_id])
REFERENCES [dbo].[tbl_clientes] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cliente_contactos] CHECK CONSTRAINT [FK_tbl_cliente_contactos_tbl_clientes]
GO
ALTER TABLE [dbo].[tbl_cliente_direcciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cliente_direcciones_tbl_clientes] FOREIGN KEY([cliente_id])
REFERENCES [dbo].[tbl_clientes] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cliente_direcciones] CHECK CONSTRAINT [FK_tbl_cliente_direcciones_tbl_clientes]
GO
ALTER TABLE [dbo].[tbl_cliente_direcciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cliente_direcciones_tbl_direcciones] FOREIGN KEY([direccion_id])
REFERENCES [dbo].[tbl_direcciones] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cliente_direcciones] CHECK CONSTRAINT [FK_tbl_cliente_direcciones_tbl_direcciones]
GO
ALTER TABLE [dbo].[tbl_clientes]  WITH CHECK ADD  CONSTRAINT [FK_tbl_clientes_tbl_direcciones] FOREIGN KEY([direccion_id])
REFERENCES [dbo].[tbl_direcciones] ([id])
GO
ALTER TABLE [dbo].[tbl_clientes] CHECK CONSTRAINT [FK_tbl_clientes_tbl_direcciones]
GO
ALTER TABLE [dbo].[tbl_clientes]  WITH CHECK ADD  CONSTRAINT [FK_tbl_clientes_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_clientes] CHECK CONSTRAINT [FK_tbl_clientes_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_clientes]  WITH CHECK ADD  CONSTRAINT [FK_tbl_clientes_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_clientes] CHECK CONSTRAINT [FK_tbl_clientes_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_comentarios]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comentarios_tbl_users] FOREIGN KEY([user_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_comentarios] CHECK CONSTRAINT [FK_tbl_comentarios_tbl_users]
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobante_pago_detalle_tbl_comprobantes_pago] FOREIGN KEY([comprobante_pago_id])
REFERENCES [dbo].[tbl_comprobantes_pago] ([comprobante_cfdi_id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_detalle] CHECK CONSTRAINT [FK_tbl_comprobante_pago_detalle_tbl_comprobantes_pago]
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobante_pago_detalle_tbl_monedas] FOREIGN KEY([moneda_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_detalle] CHECK CONSTRAINT [FK_tbl_comprobante_pago_detalle_tbl_monedas]
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_facturas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobante_pago_facturas_tbl_comprobante_pago_detalle] FOREIGN KEY([comprobante_pago_detalle_id])
REFERENCES [dbo].[tbl_comprobante_pago_detalle] ([id])
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_facturas] CHECK CONSTRAINT [FK_tbl_comprobante_pago_facturas_tbl_comprobante_pago_detalle]
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_facturas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobante_pago_facturas_tbl_facturas] FOREIGN KEY([factura_id])
REFERENCES [dbo].[tbl_facturas] ([comprobante_cfdi_id])
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_facturas] CHECK CONSTRAINT [FK_tbl_comprobante_pago_facturas_tbl_facturas]
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_impuestos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobante_pago_impuestos_tbl_comprobante_pago_detalle] FOREIGN KEY([comprobante_pago_detalle_id])
REFERENCES [dbo].[tbl_comprobante_pago_detalle] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_impuestos] CHECK CONSTRAINT [FK_tbl_comprobante_pago_impuestos_tbl_comprobante_pago_detalle]
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_impuestos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobante_pago_impuestos_tbl_comprobante_pago_facturas] FOREIGN KEY([comprobante_pago_factura_id])
REFERENCES [dbo].[tbl_comprobante_pago_facturas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_comprobante_pago_impuestos] CHECK CONSTRAINT [FK_tbl_comprobante_pago_impuestos_tbl_comprobante_pago_facturas]
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_clientes] FOREIGN KEY([cliente_id])
REFERENCES [dbo].[tbl_clientes] ([id])
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi] CHECK CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_clientes]
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi] CHECK CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_monedas] FOREIGN KEY([moneda_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi] CHECK CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_monedas]
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_proveedores] FOREIGN KEY([proveedor_id])
REFERENCES [dbo].[tbl_proveedores] ([id])
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi] CHECK CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_proveedores]
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi] CHECK CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_users_cancelado_por] FOREIGN KEY([usuario_cancela_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi] CHECK CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_users_cancelado_por]
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_users_timbrado_por] FOREIGN KEY([usuario_timbra_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_comprobantes_cfdi] CHECK CONSTRAINT [FK_tbl_comprobantes_cfdi_tbl_users_timbrado_por]
GO
ALTER TABLE [dbo].[tbl_comprobantes_pago]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobantes_pago_tbl_comprobantes_cfdi] FOREIGN KEY([comprobante_cfdi_id])
REFERENCES [dbo].[tbl_comprobantes_cfdi] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_comprobantes_pago] CHECK CONSTRAINT [FK_tbl_comprobantes_pago_tbl_comprobantes_cfdi]
GO
ALTER TABLE [dbo].[tbl_comprobantes_relacionados]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobantes_relacionados_tbl_comprobantes_cfdi] FOREIGN KEY([comprobante_cfdi_id])
REFERENCES [dbo].[tbl_comprobantes_cfdi] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_comprobantes_relacionados] CHECK CONSTRAINT [FK_tbl_comprobantes_relacionados_tbl_comprobantes_cfdi]
GO
ALTER TABLE [dbo].[tbl_comprobantes_relacionados]  WITH CHECK ADD  CONSTRAINT [FK_tbl_comprobantes_relacionados_tbl_comprobantes_cfdi_relacionado] FOREIGN KEY([relacionado_id])
REFERENCES [dbo].[tbl_comprobantes_cfdi] ([id])
GO
ALTER TABLE [dbo].[tbl_comprobantes_relacionados] CHECK CONSTRAINT [FK_tbl_comprobantes_relacionados_tbl_comprobantes_cfdi_relacionado]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_localidades]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteo_ciclico_localidades_tbl_almacenes] FOREIGN KEY([almacen_id])
REFERENCES [dbo].[tbl_almacenes] ([id])
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_localidades] CHECK CONSTRAINT [FK_tbl_conteo_ciclico_localidades_tbl_almacenes]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_localidades]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteo_ciclico_localidades_tbl_conteos_ciclicos] FOREIGN KEY([conteo_ciclico_id])
REFERENCES [dbo].[tbl_conteos_ciclicos] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_localidades] CHECK CONSTRAINT [FK_tbl_conteo_ciclico_localidades_tbl_conteos_ciclicos]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_localidades]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteo_ciclico_localidades_tbl_localidades] FOREIGN KEY([localidad_id])
REFERENCES [dbo].[tbl_localidades] ([id])
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_localidades] CHECK CONSTRAINT [FK_tbl_conteo_ciclico_localidades_tbl_localidades]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_almacenes] FOREIGN KEY([almacen_id])
REFERENCES [dbo].[tbl_almacenes] ([id])
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] CHECK CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_almacenes]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_conteos_ciclicos] FOREIGN KEY([conteo_ciclico_id])
REFERENCES [dbo].[tbl_conteos_ciclicos] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] CHECK CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_conteos_ciclicos]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_entrada_detalle] FOREIGN KEY([entrada_detalle_id])
REFERENCES [dbo].[tbl_entrada_detalle] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] CHECK CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_entrada_detalle]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_localidades] FOREIGN KEY([localidad_id])
REFERENCES [dbo].[tbl_localidades] ([id])
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] CHECK CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_localidades]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] CHECK CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_salida_detalle] FOREIGN KEY([salida_detalle_id])
REFERENCES [dbo].[tbl_salida_detalle] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] CHECK CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_salida_detalle]
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_unidades_medida] FOREIGN KEY([unidad_medida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_conteo_ciclico_registros] CHECK CONSTRAINT [FK_tbl_conteo_ciclico_registros_tbl_unidades_medida]
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteos_ciclicos_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos] CHECK CONSTRAINT [FK_tbl_conteos_ciclicos_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteos_ciclicos_tbl_entradas] FOREIGN KEY([entrada_id])
REFERENCES [dbo].[tbl_entradas] ([id])
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos] CHECK CONSTRAINT [FK_tbl_conteos_ciclicos_tbl_entradas]
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteos_ciclicos_tbl_salidas] FOREIGN KEY([salida_id])
REFERENCES [dbo].[tbl_salidas] ([id])
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos] CHECK CONSTRAINT [FK_tbl_conteos_ciclicos_tbl_salidas]
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_conteos_ciclicos_tbl_users_creado_por] FOREIGN KEY([creado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_conteos_ciclicos] CHECK CONSTRAINT [FK_tbl_conteos_ciclicos_tbl_users_creado_por]
GO
ALTER TABLE [dbo].[tbl_control_folios]  WITH CHECK ADD  CONSTRAINT [FK_tbl_control_folios_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_control_folios] CHECK CONSTRAINT [FK_tbl_control_folios_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_cotizacion_comentarios]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizacion_comentarios_tbl_comentarios] FOREIGN KEY([comentario_id])
REFERENCES [dbo].[tbl_comentarios] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cotizacion_comentarios] CHECK CONSTRAINT [FK_tbl_cotizacion_comentarios_tbl_comentarios]
GO
ALTER TABLE [dbo].[tbl_cotizacion_comentarios]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizacion_comentarios_tbl_cotizaciones] FOREIGN KEY([cotizacion_id])
REFERENCES [dbo].[tbl_cotizaciones] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cotizacion_comentarios] CHECK CONSTRAINT [FK_tbl_cotizacion_comentarios_tbl_cotizaciones]
GO
ALTER TABLE [dbo].[tbl_cotizacion_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizacion_detalle_tbl_cotizaciones] FOREIGN KEY([cotizacion_id])
REFERENCES [dbo].[tbl_cotizaciones] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cotizacion_detalle] CHECK CONSTRAINT [FK_tbl_cotizacion_detalle_tbl_cotizaciones]
GO
ALTER TABLE [dbo].[tbl_cotizacion_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizacion_detalle_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_cotizacion_detalle] CHECK CONSTRAINT [FK_tbl_cotizacion_detalle_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_cotizacion_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizacion_detalle_tbl_unidades_medida] FOREIGN KEY([unidad_medida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_cotizacion_detalle] CHECK CONSTRAINT [FK_tbl_cotizacion_detalle_tbl_unidades_medida]
GO
ALTER TABLE [dbo].[tbl_cotizacion_terminos_condiciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizacion_terminos_condiciones_tbl_cotizaciones] FOREIGN KEY([cotizacion_id])
REFERENCES [dbo].[tbl_cotizaciones] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cotizacion_terminos_condiciones] CHECK CONSTRAINT [FK_tbl_cotizacion_terminos_condiciones_tbl_cotizaciones]
GO
ALTER TABLE [dbo].[tbl_cotizaciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizacion_tbl_vendedores] FOREIGN KEY([vendedor_id])
REFERENCES [dbo].[tbl_vendedores] ([id])
GO
ALTER TABLE [dbo].[tbl_cotizaciones] CHECK CONSTRAINT [FK_tbl_cotizacion_tbl_vendedores]
GO
ALTER TABLE [dbo].[tbl_cotizaciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizaciones_tbl_cliente_contactos] FOREIGN KEY([cliente_contacto_id])
REFERENCES [dbo].[tbl_cliente_contactos] ([id])
GO
ALTER TABLE [dbo].[tbl_cotizaciones] CHECK CONSTRAINT [FK_tbl_cotizaciones_tbl_cliente_contactos]
GO
ALTER TABLE [dbo].[tbl_cotizaciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizaciones_tbl_clientes] FOREIGN KEY([cliente_id])
REFERENCES [dbo].[tbl_clientes] ([id])
GO
ALTER TABLE [dbo].[tbl_cotizaciones] CHECK CONSTRAINT [FK_tbl_cotizaciones_tbl_clientes]
GO
ALTER TABLE [dbo].[tbl_cotizaciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizaciones_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cotizaciones] CHECK CONSTRAINT [FK_tbl_cotizaciones_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_cotizaciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizaciones_tbl_folders] FOREIGN KEY([folder_id])
REFERENCES [dbo].[tbl_folders] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_cotizaciones] CHECK CONSTRAINT [FK_tbl_cotizaciones_tbl_folders]
GO
ALTER TABLE [dbo].[tbl_cotizaciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizaciones_tbl_monedas] FOREIGN KEY([moneda_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_cotizaciones] CHECK CONSTRAINT [FK_tbl_cotizaciones_tbl_monedas]
GO
ALTER TABLE [dbo].[tbl_cotizaciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizaciones_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cotizaciones] CHECK CONSTRAINT [FK_tbl_cotizaciones_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_cotizaciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizaciones_tbl_users_aprobado_por] FOREIGN KEY([aprobado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_cotizaciones] CHECK CONSTRAINT [FK_tbl_cotizaciones_tbl_users_aprobado_por]
GO
ALTER TABLE [dbo].[tbl_cotizaciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cotizaciones_tbl_users_cancelado_por] FOREIGN KEY([cancelado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_cotizaciones] CHECK CONSTRAINT [FK_tbl_cotizaciones_tbl_users_cancelado_por]
GO
ALTER TABLE [dbo].[tbl_cuenta_por_pagar_pagos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cuenta_por_pagar_pagos_tbl_cuentas_por_pagar] FOREIGN KEY([cuenta_por_pagar_id])
REFERENCES [dbo].[tbl_cuentas_por_pagar] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cuenta_por_pagar_pagos] CHECK CONSTRAINT [FK_tbl_cuenta_por_pagar_pagos_tbl_cuentas_por_pagar]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] CHECK CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_folders] FOREIGN KEY([folder_id])
REFERENCES [dbo].[tbl_folders] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] CHECK CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_folders]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_monedas] FOREIGN KEY([moneda_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] CHECK CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_monedas]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_proveedores] FOREIGN KEY([proveedor_id])
REFERENCES [dbo].[tbl_proveedores] ([id])
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] CHECK CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_proveedores]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] CHECK CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_users_cancelado_por] FOREIGN KEY([cancelado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_cuentas_por_pagar] CHECK CONSTRAINT [FK_tbl_cuentas_por_pagar_tbl_users_cancelado_por]
GO
ALTER TABLE [dbo].[tbl_direcciones_envio]  WITH CHECK ADD  CONSTRAINT [FK_tbl_direcciones_envio_tbl_direcciones] FOREIGN KEY([direccion_id])
REFERENCES [dbo].[tbl_direcciones] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_direcciones_envio] CHECK CONSTRAINT [FK_tbl_direcciones_envio_tbl_direcciones]
GO
ALTER TABLE [dbo].[tbl_direcciones_envio]  WITH CHECK ADD  CONSTRAINT [FK_tbl_direcciones_envio_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_direcciones_envio] CHECK CONSTRAINT [FK_tbl_direcciones_envio_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_empresa_configcfdi]  WITH CHECK ADD  CONSTRAINT [FK_tbl_empresa_configcfdi_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_empresa_configcfdi] CHECK CONSTRAINT [FK_tbl_empresa_configcfdi_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_empresa_datosfiscales]  WITH CHECK ADD  CONSTRAINT [FK_tbl_empresa_datosfiscales_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_empresa_datosfiscales] CHECK CONSTRAINT [FK_tbl_empresa_datosfiscales_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_empresa_direcciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_empresa_direcciones_tbl_direcciones] FOREIGN KEY([direccion_id])
REFERENCES [dbo].[tbl_direcciones] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_empresa_direcciones] CHECK CONSTRAINT [FK_tbl_empresa_direcciones_tbl_direcciones]
GO
ALTER TABLE [dbo].[tbl_empresa_direcciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_empresa_direcciones_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_empresa_direcciones] CHECK CONSTRAINT [FK_tbl_empresa_direcciones_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_empresa_sat_claves]  WITH CHECK ADD  CONSTRAINT [FK_tbl_empresa_sat_claves_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_empresa_sat_claves] CHECK CONSTRAINT [FK_tbl_empresa_sat_claves_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_empresas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_empresas_tbl_direcciones] FOREIGN KEY([direccion_id])
REFERENCES [dbo].[tbl_direcciones] ([id])
GO
ALTER TABLE [dbo].[tbl_empresas] CHECK CONSTRAINT [FK_tbl_empresas_tbl_direcciones]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entrada_detalle_tbl_almacenes] FOREIGN KEY([almacen_id])
REFERENCES [dbo].[tbl_almacenes] ([id])
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] CHECK CONSTRAINT [FK_tbl_entrada_detalle_tbl_almacenes]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entrada_detalle_tbl_entradas] FOREIGN KEY([entrada_id])
REFERENCES [dbo].[tbl_entradas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] CHECK CONSTRAINT [FK_tbl_entrada_detalle_tbl_entradas]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entrada_detalle_tbl_existencias] FOREIGN KEY([existencia_id])
REFERENCES [dbo].[tbl_existencias] ([id])
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] CHECK CONSTRAINT [FK_tbl_entrada_detalle_tbl_existencias]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entrada_detalle_tbl_localidades] FOREIGN KEY([localidad_id])
REFERENCES [dbo].[tbl_localidades] ([id])
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] CHECK CONSTRAINT [FK_tbl_entrada_detalle_tbl_localidades]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entrada_detalle_tbl_monedas] FOREIGN KEY([moneda_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] CHECK CONSTRAINT [FK_tbl_entrada_detalle_tbl_monedas]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entrada_detalle_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] CHECK CONSTRAINT [FK_tbl_entrada_detalle_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_entrada_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entrada_detalle_tbl_unidades_medida] FOREIGN KEY([unidad_medida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_entrada_detalle] CHECK CONSTRAINT [FK_tbl_entrada_detalle_tbl_unidades_medida]
GO
ALTER TABLE [dbo].[tbl_entradas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entradas_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_entradas] CHECK CONSTRAINT [FK_tbl_entradas_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_entradas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entradas_tbl_users_cancelado_por] FOREIGN KEY([cancelado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_entradas] CHECK CONSTRAINT [FK_tbl_entradas_tbl_users_cancelado_por]
GO
ALTER TABLE [dbo].[tbl_entradas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entradas_tbl_users_creado_por] FOREIGN KEY([creado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_entradas] CHECK CONSTRAINT [FK_tbl_entradas_tbl_users_creado_por]
GO
ALTER TABLE [dbo].[tbl_entradas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_entradas_tbl_users_procesado_por] FOREIGN KEY([procesado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_entradas] CHECK CONSTRAINT [FK_tbl_entradas_tbl_users_procesado_por]
GO
ALTER TABLE [dbo].[tbl_existencia_costos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_existencia_costos_tbl_existencias] FOREIGN KEY([existencia_id])
REFERENCES [dbo].[tbl_existencias] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_existencia_costos] CHECK CONSTRAINT [FK_tbl_existencia_costos_tbl_existencias]
GO
ALTER TABLE [dbo].[tbl_existencia_costos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_existencia_costos_tbl_monedas] FOREIGN KEY([moneda_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_existencia_costos] CHECK CONSTRAINT [FK_tbl_existencia_costos_tbl_monedas]
GO
ALTER TABLE [dbo].[tbl_existencia_movimientos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_existencia_movimientos_tbl_existencias] FOREIGN KEY([existencia_id])
REFERENCES [dbo].[tbl_existencias] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_existencia_movimientos] CHECK CONSTRAINT [FK_tbl_existencia_movimientos_tbl_existencias]
GO
ALTER TABLE [dbo].[tbl_existencias]  WITH CHECK ADD  CONSTRAINT [FK_tbl_existencias_tbl_almacenes] FOREIGN KEY([almacen_id])
REFERENCES [dbo].[tbl_almacenes] ([id])
GO
ALTER TABLE [dbo].[tbl_existencias] CHECK CONSTRAINT [FK_tbl_existencias_tbl_almacenes]
GO
ALTER TABLE [dbo].[tbl_existencias]  WITH CHECK ADD  CONSTRAINT [FK_tbl_existencias_tbl_localidades] FOREIGN KEY([localidad_id])
REFERENCES [dbo].[tbl_localidades] ([id])
GO
ALTER TABLE [dbo].[tbl_existencias] CHECK CONSTRAINT [FK_tbl_existencias_tbl_localidades]
GO
ALTER TABLE [dbo].[tbl_existencias]  WITH CHECK ADD  CONSTRAINT [FK_tbl_existencias_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
GO
ALTER TABLE [dbo].[tbl_existencias] CHECK CONSTRAINT [FK_tbl_existencias_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_existencias]  WITH CHECK ADD  CONSTRAINT [FK_tbl_existencias_tbl_unidades_medida] FOREIGN KEY([unidad_medida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_existencias] CHECK CONSTRAINT [FK_tbl_existencias_tbl_unidades_medida]
GO
ALTER TABLE [dbo].[tbl_factura_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_factura_detalle_tbl_facturas] FOREIGN KEY([factura_id])
REFERENCES [dbo].[tbl_facturas] ([comprobante_cfdi_id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_factura_detalle] CHECK CONSTRAINT [FK_tbl_factura_detalle_tbl_facturas]
GO
ALTER TABLE [dbo].[tbl_factura_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_factura_detalle_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_factura_detalle] CHECK CONSTRAINT [FK_tbl_factura_detalle_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_factura_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_factura_detalle_tbl_salida_detalle] FOREIGN KEY([salida_detalle_id])
REFERENCES [dbo].[tbl_salida_detalle] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_factura_detalle] CHECK CONSTRAINT [FK_tbl_factura_detalle_tbl_salida_detalle]
GO
ALTER TABLE [dbo].[tbl_factura_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_factura_detalle_tbl_unidades_medida] FOREIGN KEY([unidad_medida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_factura_detalle] CHECK CONSTRAINT [FK_tbl_factura_detalle_tbl_unidades_medida]
GO
ALTER TABLE [dbo].[tbl_factura_terminos_condiciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_factura_terminos_condiciones_tbl_facturas] FOREIGN KEY([factura_id])
REFERENCES [dbo].[tbl_facturas] ([comprobante_cfdi_id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_factura_terminos_condiciones] CHECK CONSTRAINT [FK_tbl_factura_terminos_condiciones_tbl_facturas]
GO
ALTER TABLE [dbo].[tbl_facturas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_facturas_tbl_comprobantes_cfdi] FOREIGN KEY([comprobante_cfdi_id])
REFERENCES [dbo].[tbl_comprobantes_cfdi] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_facturas] CHECK CONSTRAINT [FK_tbl_facturas_tbl_comprobantes_cfdi]
GO
ALTER TABLE [dbo].[tbl_facturas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_facturas_tbl_direcciones] FOREIGN KEY([direccion_envio_id])
REFERENCES [dbo].[tbl_direcciones] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_facturas] CHECK CONSTRAINT [FK_tbl_facturas_tbl_direcciones]
GO
ALTER TABLE [dbo].[tbl_facturas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_facturas_tbl_ordenes_compra] FOREIGN KEY([orden_compra_id])
REFERENCES [dbo].[tbl_ordenes_compra] ([id])
GO
ALTER TABLE [dbo].[tbl_facturas] CHECK CONSTRAINT [FK_tbl_facturas_tbl_ordenes_compra]
GO
ALTER TABLE [dbo].[tbl_facturas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_facturas_tbl_salidas] FOREIGN KEY([salida_id])
REFERENCES [dbo].[tbl_salidas] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_facturas] CHECK CONSTRAINT [FK_tbl_facturas_tbl_salidas]
GO
ALTER TABLE [dbo].[tbl_facturas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_facturas_tbl_vendedores] FOREIGN KEY([vendedor_id])
REFERENCES [dbo].[tbl_vendedores] ([id])
GO
ALTER TABLE [dbo].[tbl_facturas] CHECK CONSTRAINT [FK_tbl_facturas_tbl_vendedores]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_clientes] FOREIGN KEY([cliente_id])
REFERENCES [dbo].[tbl_clientes] ([id])
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_clientes]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_existencia_costos] FOREIGN KEY([existencia_costo_id])
REFERENCES [dbo].[tbl_existencia_costos] ([id])
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_existencia_costos]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_factura_detalle] FOREIGN KEY([factura_detalle_id])
REFERENCES [dbo].[tbl_factura_detalle] ([id])
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_factura_detalle]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_facturas] FOREIGN KEY([factura_id])
REFERENCES [dbo].[tbl_facturas] ([comprobante_cfdi_id])
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_facturas]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_folders] FOREIGN KEY([folder_id])
REFERENCES [dbo].[tbl_folders] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_folders]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_monedas] FOREIGN KEY([moneda_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_monedas]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_ordenes_compra] FOREIGN KEY([orden_compra_id])
REFERENCES [dbo].[tbl_ordenes_compra] ([id])
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_ordenes_compra]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_remision_detalle] FOREIGN KEY([remision_detalle_id])
REFERENCES [dbo].[tbl_remision_detalle] ([id])
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_remision_detalle]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_remisiones] FOREIGN KEY([remision_id])
REFERENCES [dbo].[tbl_remisiones] ([id])
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_remisiones]
GO
ALTER TABLE [dbo].[tbl_gastos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_gastos_tbl_users_cancelado_por] FOREIGN KEY([cancelado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_gastos] CHECK CONSTRAINT [FK_tbl_gastos_tbl_users_cancelado_por]
GO
ALTER TABLE [dbo].[tbl_localidades]  WITH CHECK ADD  CONSTRAINT [FK_tbl_localidades_tbl_almacenes] FOREIGN KEY([almacen_id])
REFERENCES [dbo].[tbl_almacenes] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_localidades] CHECK CONSTRAINT [FK_tbl_localidades_tbl_almacenes]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_nota_credito_detalle_tbl_notas_credito] FOREIGN KEY([nota_credito_id])
REFERENCES [dbo].[tbl_notas_credito] ([comprobante_cfdi_id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] CHECK CONSTRAINT [FK_tbl_nota_credito_detalle_tbl_notas_credito]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_nota_credito_detalle_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] CHECK CONSTRAINT [FK_tbl_nota_credito_detalle_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_nota_credito_detalle_tbl_unidades_medida] FOREIGN KEY([unidad_medida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_nota_credito_detalle] CHECK CONSTRAINT [FK_tbl_nota_credito_detalle_tbl_unidades_medida]
GO
ALTER TABLE [dbo].[tbl_notas_credito]  WITH CHECK ADD  CONSTRAINT [FK_tbl_notas_credito_tbl_comprobantes_cfdi] FOREIGN KEY([comprobante_cfdi_id])
REFERENCES [dbo].[tbl_comprobantes_cfdi] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_notas_credito] CHECK CONSTRAINT [FK_tbl_notas_credito_tbl_comprobantes_cfdi]
GO
ALTER TABLE [dbo].[tbl_oportunidad_comentarios]  WITH CHECK ADD  CONSTRAINT [FK_tbl_oportunidad_comentarios_tbl_comentarios] FOREIGN KEY([comentario_id])
REFERENCES [dbo].[tbl_comentarios] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_oportunidad_comentarios] CHECK CONSTRAINT [FK_tbl_oportunidad_comentarios_tbl_comentarios]
GO
ALTER TABLE [dbo].[tbl_oportunidad_comentarios]  WITH CHECK ADD  CONSTRAINT [FK_tbl_oportunidad_comentarios_tbl_oportunidades] FOREIGN KEY([oportunidad_id])
REFERENCES [dbo].[tbl_oportunidades] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_oportunidad_comentarios] CHECK CONSTRAINT [FK_tbl_oportunidad_comentarios_tbl_oportunidades]
GO
ALTER TABLE [dbo].[tbl_oportunidades]  WITH CHECK ADD  CONSTRAINT [FJ_tbl_oportunidades_tbl_clientes] FOREIGN KEY([cliente_id])
REFERENCES [dbo].[tbl_clientes] ([id])
GO
ALTER TABLE [dbo].[tbl_oportunidades] CHECK CONSTRAINT [FJ_tbl_oportunidades_tbl_clientes]
GO
ALTER TABLE [dbo].[tbl_oportunidades]  WITH CHECK ADD  CONSTRAINT [FK_tbl_oportunidades_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_oportunidades] CHECK CONSTRAINT [FK_tbl_oportunidades_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_oportunidades]  WITH CHECK ADD  CONSTRAINT [FK_tbl_oportunidades_tbl_folders] FOREIGN KEY([folder_id])
REFERENCES [dbo].[tbl_folders] ([id])
GO
ALTER TABLE [dbo].[tbl_oportunidades] CHECK CONSTRAINT [FK_tbl_oportunidades_tbl_folders]
GO
ALTER TABLE [dbo].[tbl_oportunidades]  WITH CHECK ADD  CONSTRAINT [FK_tbl_oportunidades_tbl_monedas] FOREIGN KEY([moneda_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_oportunidades] CHECK CONSTRAINT [FK_tbl_oportunidades_tbl_monedas]
GO
ALTER TABLE [dbo].[tbl_oportunidades]  WITH CHECK ADD  CONSTRAINT [FK_tbl_oportunidades_tbl_oportunidades] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
GO
ALTER TABLE [dbo].[tbl_oportunidades] CHECK CONSTRAINT [FK_tbl_oportunidades_tbl_oportunidades]
GO
ALTER TABLE [dbo].[tbl_orden_compra_comentarios]  WITH CHECK ADD  CONSTRAINT [FK_tbl_orden_compra_comentarios_tbl_comentarios] FOREIGN KEY([comentario_id])
REFERENCES [dbo].[tbl_comentarios] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_orden_compra_comentarios] CHECK CONSTRAINT [FK_tbl_orden_compra_comentarios_tbl_comentarios]
GO
ALTER TABLE [dbo].[tbl_orden_compra_comentarios]  WITH CHECK ADD  CONSTRAINT [FK_tbl_orden_compra_comentarios_tbl_ordenes_compra] FOREIGN KEY([orden_compra_id])
REFERENCES [dbo].[tbl_ordenes_compra] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_orden_compra_comentarios] CHECK CONSTRAINT [FK_tbl_orden_compra_comentarios_tbl_ordenes_compra]
GO
ALTER TABLE [dbo].[tbl_orden_compra_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_orden_compra_detalle_tbl_ordenes_compra] FOREIGN KEY([orden_compra_id])
REFERENCES [dbo].[tbl_ordenes_compra] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_orden_compra_detalle] CHECK CONSTRAINT [FK_tbl_orden_compra_detalle_tbl_ordenes_compra]
GO
ALTER TABLE [dbo].[tbl_orden_compra_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_orden_compra_detalle_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_orden_compra_detalle] CHECK CONSTRAINT [FK_tbl_orden_compra_detalle_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_orden_compra_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_orden_compra_detalle_tbl_unidades_medida] FOREIGN KEY([unidad_medida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_orden_compra_detalle] CHECK CONSTRAINT [FK_tbl_orden_compra_detalle_tbl_unidades_medida]
GO
ALTER TABLE [dbo].[tbl_orden_compra_facturas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_orden_compra_facturas_tbl_ordenes_compra] FOREIGN KEY([orden_compra_id])
REFERENCES [dbo].[tbl_ordenes_compra] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_orden_compra_facturas] CHECK CONSTRAINT [FK_tbl_orden_compra_facturas_tbl_ordenes_compra]
GO
ALTER TABLE [dbo].[tbl_orden_compra_terminos_condiciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_orden_compra_terminos_condiciones_tbl_ordenes_compra] FOREIGN KEY([orden_compra_id])
REFERENCES [dbo].[tbl_ordenes_compra] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_orden_compra_terminos_condiciones] CHECK CONSTRAINT [FK_tbl_orden_compra_terminos_condiciones_tbl_ordenes_compra]
GO
ALTER TABLE [dbo].[tbl_ordenes_compra]  WITH CHECK ADD  CONSTRAINT [FK_tbl_ordenes_compra_tbl_cliente_contactos] FOREIGN KEY([cliente_contacto_id])
REFERENCES [dbo].[tbl_cliente_contactos] ([id])
GO
ALTER TABLE [dbo].[tbl_ordenes_compra] CHECK CONSTRAINT [FK_tbl_ordenes_compra_tbl_cliente_contactos]
GO
ALTER TABLE [dbo].[tbl_ordenes_compra]  WITH CHECK ADD  CONSTRAINT [FK_tbl_ordenes_compra_tbl_clientes] FOREIGN KEY([cliente_id])
REFERENCES [dbo].[tbl_clientes] ([id])
GO
ALTER TABLE [dbo].[tbl_ordenes_compra] CHECK CONSTRAINT [FK_tbl_ordenes_compra_tbl_clientes]
GO
ALTER TABLE [dbo].[tbl_ordenes_compra]  WITH CHECK ADD  CONSTRAINT [FK_tbl_ordenes_compra_tbl_direcciones] FOREIGN KEY([direccion_envio_id])
REFERENCES [dbo].[tbl_direcciones] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_ordenes_compra] CHECK CONSTRAINT [FK_tbl_ordenes_compra_tbl_direcciones]
GO
ALTER TABLE [dbo].[tbl_ordenes_compra]  WITH CHECK ADD  CONSTRAINT [FK_tbl_ordenes_compra_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_ordenes_compra] CHECK CONSTRAINT [FK_tbl_ordenes_compra_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_ordenes_compra]  WITH CHECK ADD  CONSTRAINT [FK_tbl_ordenes_compra_tbl_folders] FOREIGN KEY([folder_id])
REFERENCES [dbo].[tbl_folders] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_ordenes_compra] CHECK CONSTRAINT [FK_tbl_ordenes_compra_tbl_folders]
GO
ALTER TABLE [dbo].[tbl_ordenes_compra]  WITH CHECK ADD  CONSTRAINT [FK_tbl_ordenes_compra_tbl_monedas] FOREIGN KEY([moneda_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_ordenes_compra] CHECK CONSTRAINT [FK_tbl_ordenes_compra_tbl_monedas]
GO
ALTER TABLE [dbo].[tbl_ordenes_compra]  WITH CHECK ADD  CONSTRAINT [FK_tbl_ordenes_compra_tbl_ordenes_compra_relacionada] FOREIGN KEY([orden_compra_relacionada_id])
REFERENCES [dbo].[tbl_ordenes_compra] ([id])
GO
ALTER TABLE [dbo].[tbl_ordenes_compra] CHECK CONSTRAINT [FK_tbl_ordenes_compra_tbl_ordenes_compra_relacionada]
GO
ALTER TABLE [dbo].[tbl_ordenes_compra]  WITH CHECK ADD  CONSTRAINT [FK_tbl_ordenes_compra_tbl_proveedor_contactos] FOREIGN KEY([proveedor_contacto_id])
REFERENCES [dbo].[tbl_proveedor_contactos] ([id])
GO
ALTER TABLE [dbo].[tbl_ordenes_compra] CHECK CONSTRAINT [FK_tbl_ordenes_compra_tbl_proveedor_contactos]
GO
ALTER TABLE [dbo].[tbl_ordenes_compra]  WITH CHECK ADD  CONSTRAINT [FK_tbl_ordenes_compra_tbl_proveedores] FOREIGN KEY([proveedor_id])
REFERENCES [dbo].[tbl_proveedores] ([id])
GO
ALTER TABLE [dbo].[tbl_ordenes_compra] CHECK CONSTRAINT [FK_tbl_ordenes_compra_tbl_proveedores]
GO
ALTER TABLE [dbo].[tbl_ordenes_compra]  WITH CHECK ADD  CONSTRAINT [FK_tbl_ordenes_compra_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_ordenes_compra] CHECK CONSTRAINT [FK_tbl_ordenes_compra_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_producto_configcfdi]  WITH CHECK ADD  CONSTRAINT [FK_tbl_producto_configcfdi_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_producto_configcfdi] CHECK CONSTRAINT [FK_tbl_producto_configcfdi_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_producto_unidades_medida]  WITH CHECK ADD  CONSTRAINT [FK_tbl_producto_unidades_medida_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_producto_unidades_medida] CHECK CONSTRAINT [FK_tbl_producto_unidades_medida_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_producto_unidades_medida]  WITH CHECK ADD  CONSTRAINT [FK_tbl_producto_unidades_medida_tbl_unidades_medida] FOREIGN KEY([unidad_medida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_producto_unidades_medida] CHECK CONSTRAINT [FK_tbl_producto_unidades_medida_tbl_unidades_medida]
GO
ALTER TABLE [dbo].[tbl_productos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_productos_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
GO
ALTER TABLE [dbo].[tbl_productos] CHECK CONSTRAINT [FK_tbl_productos_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_productos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_productos_tbl_monedas_costo] FOREIGN KEY([moneda_costo_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_productos] CHECK CONSTRAINT [FK_tbl_productos_tbl_monedas_costo]
GO
ALTER TABLE [dbo].[tbl_productos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_productos_tbl_monedas_precio] FOREIGN KEY([moneda_precio_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_productos] CHECK CONSTRAINT [FK_tbl_productos_tbl_monedas_precio]
GO
ALTER TABLE [dbo].[tbl_productos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_productos_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
GO
ALTER TABLE [dbo].[tbl_productos] CHECK CONSTRAINT [FK_tbl_productos_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_productos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_productos_tbl_unidades_medida_entrada] FOREIGN KEY([unidad_medida_entrada_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_productos] CHECK CONSTRAINT [FK_tbl_productos_tbl_unidades_medida_entrada]
GO
ALTER TABLE [dbo].[tbl_productos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_productos_tbl_unidades_medida_salida] FOREIGN KEY([unidad_medida_salida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_productos] CHECK CONSTRAINT [FK_tbl_productos_tbl_unidades_medida_salida]
GO
ALTER TABLE [dbo].[tbl_proveedor_contactos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_proveedor_contactos_tbl_proveedores] FOREIGN KEY([proveedor_id])
REFERENCES [dbo].[tbl_proveedores] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_proveedor_contactos] CHECK CONSTRAINT [FK_tbl_proveedor_contactos_tbl_proveedores]
GO
ALTER TABLE [dbo].[tbl_proveedor_direcciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_proveedor_direcciones_tbl_direcciones] FOREIGN KEY([direccion_id])
REFERENCES [dbo].[tbl_direcciones] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_proveedor_direcciones] CHECK CONSTRAINT [FK_tbl_proveedor_direcciones_tbl_direcciones]
GO
ALTER TABLE [dbo].[tbl_proveedor_direcciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_proveedor_direcciones_tbl_proveedores] FOREIGN KEY([proveedor_id])
REFERENCES [dbo].[tbl_proveedores] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_proveedor_direcciones] CHECK CONSTRAINT [FK_tbl_proveedor_direcciones_tbl_proveedores]
GO
ALTER TABLE [dbo].[tbl_proveedores]  WITH CHECK ADD  CONSTRAINT [FK_tbl_proveedores_tbl_direcciones] FOREIGN KEY([direccion_id])
REFERENCES [dbo].[tbl_direcciones] ([id])
GO
ALTER TABLE [dbo].[tbl_proveedores] CHECK CONSTRAINT [FK_tbl_proveedores_tbl_direcciones]
GO
ALTER TABLE [dbo].[tbl_proveedores]  WITH CHECK ADD  CONSTRAINT [FK_tbl_proveedores_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_proveedores] CHECK CONSTRAINT [FK_tbl_proveedores_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_proveedores]  WITH CHECK ADD  CONSTRAINT [FK_tbl_proveedores_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_proveedores] CHECK CONSTRAINT [FK_tbl_proveedores_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_registry_header]  WITH CHECK ADD  CONSTRAINT [FK_tbl_registry_header_tbl_users_borrado_por] FOREIGN KEY([borrado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_registry_header] CHECK CONSTRAINT [FK_tbl_registry_header_tbl_users_borrado_por]
GO
ALTER TABLE [dbo].[tbl_registry_header]  WITH CHECK ADD  CONSTRAINT [FK_tbl_registry_header_tbl_users_creado_por] FOREIGN KEY([creado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_registry_header] CHECK CONSTRAINT [FK_tbl_registry_header_tbl_users_creado_por]
GO
ALTER TABLE [dbo].[tbl_registry_header]  WITH CHECK ADD  CONSTRAINT [FK_tbl_registry_header_tbl_users_modificado_por] FOREIGN KEY([modificado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_registry_header] CHECK CONSTRAINT [FK_tbl_registry_header_tbl_users_modificado_por]
GO
ALTER TABLE [dbo].[tbl_registry_header_log]  WITH CHECK ADD  CONSTRAINT [FK_tbl_registry_header_log_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_registry_header_log] CHECK CONSTRAINT [FK_tbl_registry_header_log_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_registry_header_log]  WITH CHECK ADD  CONSTRAINT [FK_tbl_registry_header_log_tbl_users] FOREIGN KEY([user_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_registry_header_log] CHECK CONSTRAINT [FK_tbl_registry_header_log_tbl_users]
GO
ALTER TABLE [dbo].[tbl_remision_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remision_detalle_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_remision_detalle] CHECK CONSTRAINT [FK_tbl_remision_detalle_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_remision_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remision_detalle_tbl_remisiones] FOREIGN KEY([remision_id])
REFERENCES [dbo].[tbl_remisiones] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_remision_detalle] CHECK CONSTRAINT [FK_tbl_remision_detalle_tbl_remisiones]
GO
ALTER TABLE [dbo].[tbl_remision_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remision_detalle_tbl_salida_detalle] FOREIGN KEY([salida_detalle_id])
REFERENCES [dbo].[tbl_salida_detalle] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_remision_detalle] CHECK CONSTRAINT [FK_tbl_remision_detalle_tbl_salida_detalle]
GO
ALTER TABLE [dbo].[tbl_remision_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remision_detalle_tbl_unidades_medida] FOREIGN KEY([unidad_medida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_remision_detalle] CHECK CONSTRAINT [FK_tbl_remision_detalle_tbl_unidades_medida]
GO
ALTER TABLE [dbo].[tbl_remisiones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remisiones_tbl_clientes] FOREIGN KEY([cliente_id])
REFERENCES [dbo].[tbl_clientes] ([id])
GO
ALTER TABLE [dbo].[tbl_remisiones] CHECK CONSTRAINT [FK_tbl_remisiones_tbl_clientes]
GO
ALTER TABLE [dbo].[tbl_remisiones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remisiones_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_remisiones] CHECK CONSTRAINT [FK_tbl_remisiones_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_remisiones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remisiones_tbl_facturas] FOREIGN KEY([factura_id])
REFERENCES [dbo].[tbl_facturas] ([comprobante_cfdi_id])
GO
ALTER TABLE [dbo].[tbl_remisiones] CHECK CONSTRAINT [FK_tbl_remisiones_tbl_facturas]
GO
ALTER TABLE [dbo].[tbl_remisiones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remisiones_tbl_monedas] FOREIGN KEY([moneda_id])
REFERENCES [dbo].[tbl_monedas] ([id])
GO
ALTER TABLE [dbo].[tbl_remisiones] CHECK CONSTRAINT [FK_tbl_remisiones_tbl_monedas]
GO
ALTER TABLE [dbo].[tbl_remisiones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remisiones_tbl_registry_header] FOREIGN KEY([registry_header_id])
REFERENCES [dbo].[tbl_registry_header] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_remisiones] CHECK CONSTRAINT [FK_tbl_remisiones_tbl_registry_header]
GO
ALTER TABLE [dbo].[tbl_remisiones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remisiones_tbl_salidas] FOREIGN KEY([salida_id])
REFERENCES [dbo].[tbl_salidas] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_remisiones] CHECK CONSTRAINT [FK_tbl_remisiones_tbl_salidas]
GO
ALTER TABLE [dbo].[tbl_remisiones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remisiones_tbl_users_cancelado_por] FOREIGN KEY([cancelado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_remisiones] CHECK CONSTRAINT [FK_tbl_remisiones_tbl_users_cancelado_por]
GO
ALTER TABLE [dbo].[tbl_remisiones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_remisiones_tbl_vendedores] FOREIGN KEY([vendedor_id])
REFERENCES [dbo].[tbl_vendedores] ([id])
GO
ALTER TABLE [dbo].[tbl_remisiones] CHECK CONSTRAINT [FK_tbl_remisiones_tbl_vendedores]
GO
ALTER TABLE [dbo].[tbl_salida_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salida_detalle_tbl_almacenes] FOREIGN KEY([almacen_id])
REFERENCES [dbo].[tbl_almacenes] ([id])
GO
ALTER TABLE [dbo].[tbl_salida_detalle] CHECK CONSTRAINT [FK_tbl_salida_detalle_tbl_almacenes]
GO
ALTER TABLE [dbo].[tbl_salida_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salida_detalle_tbl_localidades] FOREIGN KEY([localidad_id])
REFERENCES [dbo].[tbl_localidades] ([id])
GO
ALTER TABLE [dbo].[tbl_salida_detalle] CHECK CONSTRAINT [FK_tbl_salida_detalle_tbl_localidades]
GO
ALTER TABLE [dbo].[tbl_salida_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salida_detalle_tbl_productos] FOREIGN KEY([producto_id])
REFERENCES [dbo].[tbl_productos] ([id])
GO
ALTER TABLE [dbo].[tbl_salida_detalle] CHECK CONSTRAINT [FK_tbl_salida_detalle_tbl_productos]
GO
ALTER TABLE [dbo].[tbl_salida_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salida_detalle_tbl_salidas] FOREIGN KEY([salida_id])
REFERENCES [dbo].[tbl_salidas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_salida_detalle] CHECK CONSTRAINT [FK_tbl_salida_detalle_tbl_salidas]
GO
ALTER TABLE [dbo].[tbl_salida_detalle]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salida_detalle_tbl_unidades_medida] FOREIGN KEY([unidad_medida_id])
REFERENCES [dbo].[tbl_unidades_medida] ([id])
GO
ALTER TABLE [dbo].[tbl_salida_detalle] CHECK CONSTRAINT [FK_tbl_salida_detalle_tbl_unidades_medida]
GO
ALTER TABLE [dbo].[tbl_salida_detalle_costos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salida_detalle_costos_tbl_existencia_costos] FOREIGN KEY([existencia_costo_id])
REFERENCES [dbo].[tbl_existencia_costos] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_salida_detalle_costos] CHECK CONSTRAINT [FK_tbl_salida_detalle_costos_tbl_existencia_costos]
GO
ALTER TABLE [dbo].[tbl_salida_detalle_costos]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salida_detalle_costos_tbl_salida_detalle1] FOREIGN KEY([salida_detalle_id])
REFERENCES [dbo].[tbl_salida_detalle] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_salida_detalle_costos] CHECK CONSTRAINT [FK_tbl_salida_detalle_costos_tbl_salida_detalle1]
GO
ALTER TABLE [dbo].[tbl_salidas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salidas_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
GO
ALTER TABLE [dbo].[tbl_salidas] CHECK CONSTRAINT [FK_tbl_salidas_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_salidas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salidas_tbl_users_cancelado_por] FOREIGN KEY([cancelado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_salidas] CHECK CONSTRAINT [FK_tbl_salidas_tbl_users_cancelado_por]
GO
ALTER TABLE [dbo].[tbl_salidas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salidas_tbl_users_creado_por] FOREIGN KEY([creado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_salidas] CHECK CONSTRAINT [FK_tbl_salidas_tbl_users_creado_por]
GO
ALTER TABLE [dbo].[tbl_salidas]  WITH CHECK ADD  CONSTRAINT [FK_tbl_salidas_tbl_users_procesado_por] FOREIGN KEY([procesado_por_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
GO
ALTER TABLE [dbo].[tbl_salidas] CHECK CONSTRAINT [FK_tbl_salidas_tbl_users_procesado_por]
GO
ALTER TABLE [dbo].[tbl_sys_menu_options]  WITH CHECK ADD  CONSTRAINT [FK_tbl_sys_menu_options_tbl_sys_menu_sections] FOREIGN KEY([menu_section_id])
REFERENCES [dbo].[tbl_sys_menu_sections] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_sys_menu_options] CHECK CONSTRAINT [FK_tbl_sys_menu_options_tbl_sys_menu_sections]
GO
ALTER TABLE [dbo].[tbl_sys_menu_options]  WITH CHECK ADD  CONSTRAINT [FK_tbl_sys_menu_options_tbl_sys_options] FOREIGN KEY([option_id])
REFERENCES [dbo].[tbl_sys_options] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_sys_menu_options] CHECK CONSTRAINT [FK_tbl_sys_menu_options_tbl_sys_options]
GO
ALTER TABLE [dbo].[tbl_sys_menu_sections]  WITH CHECK ADD  CONSTRAINT [FK_tbl_sys_menu_sections_tbl_sys_menu_sections_parent] FOREIGN KEY([menu_section_parent_id])
REFERENCES [dbo].[tbl_sys_menu_sections] ([id])
GO
ALTER TABLE [dbo].[tbl_sys_menu_sections] CHECK CONSTRAINT [FK_tbl_sys_menu_sections_tbl_sys_menu_sections_parent]
GO
ALTER TABLE [dbo].[tbl_sys_menu_sections]  WITH CHECK ADD  CONSTRAINT [FK_tbl_sys_menu_sections_tbl_sys_options] FOREIGN KEY([option_id])
REFERENCES [dbo].[tbl_sys_options] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_sys_menu_sections] CHECK CONSTRAINT [FK_tbl_sys_menu_sections_tbl_sys_options]
GO
ALTER TABLE [dbo].[tbl_sys_permissions]  WITH CHECK ADD  CONSTRAINT [FK_tbl_sys_permissions_tbl_sys_options] FOREIGN KEY([option_id])
REFERENCES [dbo].[tbl_sys_options] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_sys_permissions] CHECK CONSTRAINT [FK_tbl_sys_permissions_tbl_sys_options]
GO
ALTER TABLE [dbo].[tbl_sys_permissions]  WITH CHECK ADD  CONSTRAINT [FK_tbl_sys_permissions_tbl_sys_roles] FOREIGN KEY([role_id])
REFERENCES [dbo].[tbl_sys_roles] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_sys_permissions] CHECK CONSTRAINT [FK_tbl_sys_permissions_tbl_sys_roles]
GO
ALTER TABLE [dbo].[tbl_sys_permissions]  WITH CHECK ADD  CONSTRAINT [FK_tbl_sys_permissions_tbl_sys_users] FOREIGN KEY([user_id])
REFERENCES [dbo].[tbl_sys_users] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_sys_permissions] CHECK CONSTRAINT [FK_tbl_sys_permissions_tbl_sys_users]
GO
ALTER TABLE [dbo].[tbl_sys_user_configs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_sys_user_configs_tbl_sys_users] FOREIGN KEY([user_id])
REFERENCES [dbo].[tbl_sys_users] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_sys_user_configs] CHECK CONSTRAINT [FK_tbl_sys_user_configs_tbl_sys_users]
GO
ALTER TABLE [dbo].[tbl_sys_users]  WITH CHECK ADD  CONSTRAINT [FK_tbl_sys_users_tbl_sys_app_roles] FOREIGN KEY([app_role_id])
REFERENCES [dbo].[tbl_sys_app_roles] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_sys_users] CHECK CONSTRAINT [FK_tbl_sys_users_tbl_sys_app_roles]
GO
ALTER TABLE [dbo].[tbl_sys_users]  WITH CHECK ADD  CONSTRAINT [FK_tbl_sys_users_tbl_sys_roles] FOREIGN KEY([role_id])
REFERENCES [dbo].[tbl_sys_roles] ([id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[tbl_sys_users] CHECK CONSTRAINT [FK_tbl_sys_users_tbl_sys_roles]
GO
ALTER TABLE [dbo].[tbl_terminos_condiciones]  WITH CHECK ADD  CONSTRAINT [FK_tbl_terminos_condiciones_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_terminos_condiciones] CHECK CONSTRAINT [FK_tbl_terminos_condiciones_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_unidades_medida]  WITH CHECK ADD  CONSTRAINT [FK_tbl_unidades_medida_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_unidades_medida] CHECK CONSTRAINT [FK_tbl_unidades_medida_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_user_log]  WITH CHECK ADD  CONSTRAINT [FK_tbl_user_log_tbl_users] FOREIGN KEY([user_id])
REFERENCES [dbo].[tbl_users] ([sys_user_id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_user_log] CHECK CONSTRAINT [FK_tbl_user_log_tbl_users]
GO
ALTER TABLE [dbo].[tbl_vendedores]  WITH CHECK ADD  CONSTRAINT [FK_tbl_vendedores_tbl_empresas] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_empresas] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[tbl_vendedores] CHECK CONSTRAINT [FK_tbl_vendedores_tbl_empresas]
GO
ALTER TABLE [dbo].[tbl_vendedores]  WITH CHECK ADD  CONSTRAINT [FK_tbl_vendedores_tbl_proveedor_direcciones] FOREIGN KEY([empresa_id])
REFERENCES [dbo].[tbl_proveedor_direcciones] ([id])
GO
ALTER TABLE [dbo].[tbl_vendedores] CHECK CONSTRAINT [FK_tbl_vendedores_tbl_proveedor_direcciones]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Gabriel Marquez
-- Description:	Avoid deleting application roles
-- =============================================
CREATE TRIGGER [dbo].[tgr_d_sys_app_roles]
   ON [dbo].[tbl_sys_app_roles]
   INSTEAD OF DELETE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF EXISTS (SELECT * FROM deleted WHERE name in ('Administrator', 'User', 'Services'))
    BEGIN
        ROLLBACK;
        RAISERROR('Administrator, User and Services roles cannot be modified or deleted', 16, 1);
    END
    ELSE
    BEGIN
        DELETE tbl_sys_app_roles WHERE EXISTS(SELECT * FROM deleted WHERE [id] = tbl_sys_app_roles.id)
    END
END







GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Gabriel Marquez
-- Description:	Avoid modifying application roles
-- =============================================
CREATE TRIGGER [dbo].[tgr_u_sys_app_roles]
   ON [dbo].[tbl_sys_app_roles]
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF EXISTS (SELECT * FROM deleted WHERE name in ('Administrator', 'User', 'Services'))
    BEGIN
        ROLLBACK;
        RAISERROR('Administrator, User and Services roles cannot be modified or deleted', 16, 1);
    END
    ELSE
    BEGIN
        UPDATE tbl_sys_app_roles SET name=i.name, admin=i.admin FROM tbl_sys_app_roles r INNER JOIN inserted i ON r.id=i.id;
    END
END







GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Gabriel Márquez
-- Description:	Delete tbl_sys_options
-- =============================================
CREATE TRIGGER [dbo].[tgr_d_sys_menu_options]
   ON  [dbo].[tbl_sys_menu_options]
   FOR DELETE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DELETE FROM tbl_sys_options WHERE id IN (SELECT option_id FROM deleted);
END






GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Gabriel Márquez
-- Description:	Create tbl_sys_options when adding a menu option
-- =============================================
CREATE TRIGGER [dbo].[tgr_i_sys_menu_options]
   ON  [dbo].[tbl_sys_menu_options]
   FOR INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    INSERT INTO tbl_sys_options (app_name, name, description, url)
	SELECT app_name, name, description, url FROM inserted;

	UPDATE tbl_sys_menu_options
	SET option_id=(SELECT IDENT_CURRENT('tbl_sys_options'))
	FROM tbl_sys_menu_options mo INNER JOIN inserted i ON mo.id=i.id;

	-- Delete role permissions when creating admin menu option
	DELETE FROM tbl_sys_permissions
	WHERE option_id IN (SELECT mo.option_id FROM tbl_sys_menu_options mo INNER JOIN inserted i ON mo.id=i.id WHERE i.admin=1)
END


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Gabriel Márquez
-- Description:	Update tbl_sys_options
-- =============================================
CREATE TRIGGER [dbo].[tgr_u_sys_menu_options]
   ON  [dbo].[tbl_sys_menu_options]
   FOR UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF UPDATE(app_name) OR UPDATE(name) OR UPDATE(url) OR UPDATE(description)
	BEGIN
		UPDATE tbl_sys_options
		SET 
			app_name=i.app_name,
			name=i.name,
			url=i.url,
			description=i.description
		FROM tbl_sys_options o INNER JOIN inserted i ON o.id=i.option_id;
	END;
END


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Gabriel Márquez
-- Description:	Delete tbl_sys_options
-- =============================================
CREATE TRIGGER [dbo].[tgr_d_sys_menu_sections]
   ON  [dbo].[tbl_sys_menu_sections]
   FOR DELETE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DELETE FROM tbl_sys_options WHERE id IN (SELECT option_id FROM deleted);
END






GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Gabriel Márquez
-- Description:	Create tbl_sys_options when adding a menu section
-- =============================================
CREATE TRIGGER [dbo].[tgr_i_sys_menu_sections]
   ON  [dbo].[tbl_sys_menu_sections]
   FOR INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    INSERT INTO tbl_sys_options (app_name, name, description, url)
	SELECT app_name, SUBSTRING('Section ' + name, 1, 100), description, url FROM inserted;

	UPDATE tbl_sys_menu_sections
	SET option_id=(SELECT IDENT_CURRENT('tbl_sys_options'))
	FROM tbl_sys_menu_sections ms INNER JOIN inserted i ON ms.id=i.id;

	-- Delete role permissions when creating admin menu section
	DELETE FROM tbl_sys_permissions
	WHERE option_id IN (SELECT ms.option_id FROM tbl_sys_menu_sections ms INNER JOIN inserted i ON ms.id=i.id WHERE i.admin=1)
END


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Gabriel Márquez
-- Description:	Update tbl_sys_options
-- =============================================
CREATE TRIGGER [dbo].[tgr_u_sys_menu_sections]
   ON  [dbo].[tbl_sys_menu_sections]
   FOR UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF UPDATE(app_name) OR UPDATE(name) OR UPDATE(url) OR UPDATE(description)
	BEGIN
		UPDATE tbl_sys_options
		SET 
			app_name=i.app_name,
			name=SUBSTRING('Section ' + i.name, 1, 100),
			url=i.url,
			description=i.description
		FROM tbl_sys_options o INNER JOIN inserted i ON o.id=i.option_id;
	END;
END


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Gabriel Márquez
-- Description:	Create admin permissions for the added option
-- =============================================
CREATE TRIGGER [dbo].[tgr_i_sys_options]
   ON  [dbo].[tbl_sys_options]
   FOR INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    INSERT INTO tbl_sys_permissions (role_id, option_id, access)
    SELECT r.id, o.id, 1
    FROM tbl_sys_roles r, inserted o
    WHERE r.admin=1;
END







GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Gabriel Marquez
-- Description:	Avoid deleting Administrator role
-- =============================================
CREATE TRIGGER [dbo].[tgr_d_sys_roles]
   ON [dbo].[tbl_sys_roles]
   INSTEAD OF DELETE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF EXISTS (SELECT * FROM deleted WHERE admin=1)
    BEGIN
        ROLLBACK;
        RAISERROR('Administrators role cannot be deleted', 16, 1);
    END
    ELSE
    BEGIN
        DELETE tbl_sys_roles WHERE EXISTS(SELECT * FROM deleted WHERE [id] = tbl_sys_roles.id)
    END
END





GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Gabriel Marquez
-- Description:	Create Administrators role permissions
-- =============================================
CREATE TRIGGER [dbo].[tgr_i_sys_roles]
   ON [dbo].[tbl_sys_roles]
   AFTER INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	INSERT INTO tbl_sys_permissions (role_id, option_id, access)
    SELECT i.id, o.id, 1
	FROM 
		inserted i,
		tbl_sys_options o LEFT JOIN
		tbl_sys_menu_sections ms ON o.id=ms.option_id LEFT JOIN
		tbl_sys_menu_options mo ON o.id=mo.option_id
	WHERE
		(ms.admin IS NULL OR ms.admin=0) AND (mo.admin IS NULL OR mo.admin=0) AND 
		i.admin = 1;
END





GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Gabriel Marquez
-- Description:	Avoid modifying Administrator role
-- =============================================
CREATE TRIGGER [dbo].[tgr_u_sys_roles]
   ON [dbo].[tbl_sys_roles]
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF EXISTS (SELECT * FROM deleted WHERE admin=1) AND EXISTS (SELECT * FROM inserted WHERE admin=0)
    BEGIN
        ROLLBACK;
        RAISERROR('Administrators role cannot be modified', 16, 1);
    END
    ELSE
    BEGIN
        UPDATE tbl_sys_roles SET name=i.name, admin=i.admin FROM tbl_sys_roles r INNER JOIN inserted i ON r.id=i.id;
    END
END





GO

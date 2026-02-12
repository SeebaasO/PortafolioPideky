namespace PortafolioPideky.Model.Response
{
    public class ProductPIM
    {
        public Product product { get; set; }

        public class Product
        {
            public string sku { get; set; }

            public string descripcion { get; set; }

            public string descripcion_tipo_material { get; set; }

            public string fecha_modificacion { get; set; }

            public string codigo_categoria { get; set; }

            public string codigo_subcategoria { get; set; }

            public string codigo_linea { get; set; }

            public string codigo_sublinea { get; set; }

            public string codigo_marca { get; set; }

            public string codigo_sector { get; set; }

            public string cod_portafolio_indirecta { get; set; }

            public string nombre_comercial { get; set; }

            public string fecha_creacion { get; set; }

            public string codigo_condicion_almacenaje { get; set; }

            public string codigo_grupo_material_embalaje { get; set; }

            public List<Unidades_medidas_alternativas> unidades_medidas_alternativas { get; set; }

            public Pricat pricat { get; set; }

            public List<Organizacion_ventas> organizacion_ventas { get; set; }

            public AtributosPIM atributos_pim { get; set; }

            public Reforma_tributaria Reforma_tributaria { get; set; }
        }

        public class Unidades_medidas_alternativas
        {
            public int cantidad_uma { get; set; }

            public string codigo_uma { get; set; }

            public int cantidad_umb { get; set; }

            public string codigo_umb { get; set; }

            public string gtin { get; set; }

            public float peso_bruto { get; set; }

            public float peso_neto { get; set; }

            public string codigo_peso_unidad { get; set; }

            public float longitud { get; set; }

            public float ancho { get; set; }

            public float altura { get; set; }

            public float volumen { get; set; }

        }

        public class Pricat
        {
            public string centro_inactivo { get; set; }
        }

        public class Organizacion_ventas
        {
            public string cod_clas_fiscal_material_1 { get; set; }

            public string cod_tipo_de_impuesto_1 { get; set; }

            public string descripcion_tipo_de_impuesto_2 { get; set; }

            public string cod_clas_fiscal_material_2 { get; set; }

            public string codigo_organizacion_ventas { get; set; }

            public string cod_pais_suministrador_material { get; set; }

            public string codigo_canal { get; set; }

            public string codigo_status_material_especifico_cadena_distrib { get; set; }

            public string codigo_grupo_tipos_posicion { get; set; }

            public string codigo_codigo_grupo_materiales1_portafolio { get; set; }

            public string codigo_grupo_materiales3_tipo_producto { get; set; }

            public string codigo_grupo_materiales4 { get; set; }

            public string umv { get; set; }

            public List<Centros> centros { get; set; }

            public string codigo_grupo_materiales2 { get; set; }
        }

        public class AtributosPIM
        {
            public string nombre_material_particionado { get; set; }

            public string producto_particionado { get; set; }

            public string cantidad_particion { get; set; }

            public string unidad_medida_particion { get; set; }

        }

        public class Reforma_tributaria
        {
            public string descripcion_aplica_icui { get; set; }

            public string descripcion_aplica_ibua_en_ventas { get; set; }

            public string descripcion_calculo_valor_ibua { get; set; }
        }

        public class Centros
        {
            public string codigo_centro { get; set; }

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_Vista_Navegador;

namespace Capa_Vista_SeguridadConta
{
    public partial class Frm_Pacientes : Form
    {
        public Frm_Pacientes()
        {
            
            InitializeComponent();
            //parametros para navegador
            Capa_Controlador_Navegador.Cls_ConfiguracionDataGridView config = new Capa_Controlador_Navegador.Cls_ConfiguracionDataGridView
            {
                Ancho = 1000,
                Alto = 200,
                PosX = 10,
                PosY = 300,
                ColorFondo = Color.AliceBlue,
                TipoScrollBars = ScrollBars.Both,
                Nombre = "Dgv_Catalogo_De_Cuentas"
            };

            string[] columnas = {
                "tbl_paciente",
                "pk_idPaciente",
                "nombrePaciente",
                "apellidoPaciente",
                "fechaNacimientoPaciente",
                "sexoPaciente",
                "direccionPaciente",
                "telefonoPaciente",
                "estadoPaciente",
               
            };

            string[] sEtiquetas = {
                "Codigo Paciente",
                "Nombre Paciente",
                "Apellido Paciente",
                "Fecha Nacimiento",
                "Sexo",
                "Direccion ",
                "Teléfono",
                "Estado",
                
            };



            int id_aplicacion = 2417;
            int id_Modulo = 7;
            navegador1.IPkId_Aplicacion = id_aplicacion;
             navegador1.IPkId_Modulo = id_Modulo;
            navegador1.configurarDataGridView(config);
            navegador1.SNombreTabla = columnas[0];
            navegador1.SAlias = columnas;
            navegador1.SEtiquetas = sEtiquetas;
            navegador1.mostrarDatos();
        }

        private void Frm_Pacientes_Load(object sender, EventArgs e)
        {

        }

        private void navegador1_Load(object sender, EventArgs e)
        {

        }
    }

       
    }


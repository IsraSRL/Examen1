namespace Examen1
{
    public partial class frmCalculoISR : Form
    {
        double sueldo = 0;
        double isr, cuota, limInferior, porcentaje;
        bool limiteSeleccionado = false;
        public frmCalculoISR()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {

            try
            {
                sueldo = Convert.ToDouble(txtSueldo.Text);
                //error si da numeros negativos
                if (sueldo <= 0)
                {
                    MessageBox.Show("Ingrese una cantidad de dinero positiva", "Sistema");
                    Borrar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ingrese datos validos", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //calculo del isr
            if (sueldo < 746.04 && !limiteSeleccionado)
            {
                cuota = 0;
                limInferior = 0.01;
                porcentaje = 1.92 / 100;
                limiteSeleccionado = true;
            }

            if (sueldo < 6332.05 && !limiteSeleccionado)
            {
                cuota = 14.32;
                limInferior = 746.05;
                porcentaje = 6.40 / 100;
                limiteSeleccionado = true;
            }

            if (sueldo < 11128.01 && !limiteSeleccionado)
            {
                cuota = 371.83;
                limInferior = 6332.06;
                porcentaje = 0.1088;
                limiteSeleccionado = true;
            }

            if (sueldo < 12935.82 && !limiteSeleccionado)
            {
                cuota = 893.63;
                limInferior = 11128.02;
                porcentaje = 0.16;
                limiteSeleccionado = true;
            }

            if (sueldo < 15487.71 && !limiteSeleccionado)
            {
                cuota = 1318.26;
                limInferior = 12935.83;
                porcentaje = 0.1792;
                limiteSeleccionado = true;
            }

            if (sueldo < 31236.49 && !limiteSeleccionado)
            {
                cuota = 1972.12;
                limInferior = 15487.72;
                porcentaje = 0.2136;
                limiteSeleccionado = true;
            }

            if (sueldo < 49233 && !limiteSeleccionado)
            {
                cuota = 5850.76;
                limInferior = 31236.5;
                porcentaje = 0.2358;
                limiteSeleccionado = true;
            }

            if (sueldo < 93993.90 && !limiteSeleccionado)
            {
                cuota = 10837.02;
                limInferior = 49233.01;
                porcentaje = 0.30;
                limiteSeleccionado = true;
            }

            if (sueldo < 1253325.20 && !limiteSeleccionado)
            {
                cuota = 26177.04;
                limInferior = 93993.91;
                porcentaje = 0.32;
                limiteSeleccionado = true;
            }

            if (sueldo < 375975.61 && !limiteSeleccionado)
            {
                cuota = 38243.68;
                limInferior = 125325.21;
                porcentaje = 0.34;
                limiteSeleccionado = true;
            }

            if (!limiteSeleccionado)
            {
                cuota = 142119.38;
                limInferior = 375975.62;
                porcentaje = 0.35;
                limiteSeleccionado = true;
            }

            double excedente = sueldo - limInferior;

            isr = cuota + excedente * porcentaje;

            //-----------------------------------------
            //regresar valores
            txtISR.Text = isr.ToString();
            txtExedente.Text = excedente.ToString();

            double neto = sueldo - isr;
            txtNeto.Text = neto.ToString();
        }

        private void Borrar()
        {
            txtSueldo.Text = "";
            txtISR.Text = "";
            txtNeto.Text = "";
            sueldo = 0;
        }

    }
}

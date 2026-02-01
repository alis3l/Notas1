namespace Notas1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtCompletivo.Enabled = false; // Inicialmente desactivado
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar y leer las notas
                double nota1 = ValidarNota(textBox1.Text, "Nota 1");
                double nota2 = ValidarNota(textBox2.Text, "Nota 2");
                double nota3 = ValidarNota(textBox3.Text, "Nota 3");
                double nota4 = ValidarNota(textBox4.Text, "Nota 4");

                double promedio = (nota1 + nota2 + nota3 + nota4) / 4;

                // Mostrar promedio en algún TextBox
                txtPromedio.Text = promedio.ToString("F2");

                if (promedio >= 70)
                {
                    txtResultado.Text = "Aprobado";
                    txtCompletivo.Enabled = false;
                    txtCompletivo.Text = "";
                    return;
                }

                // Activar completivo si no aprueba
                txtCompletivo.Enabled = true;

                if (string.IsNullOrWhiteSpace(txtCompletivo.Text))
                {
                    txtResultado.Text = "Ingrese nota del completivo";
                    return;
                }

                double completivo = ValidarNota(txtCompletivo.Text, "Completivo");
                double notaFinal = promedio * 0.5 + completivo * 0.5;

                if (notaFinal >= 70)
                    txtResultado.Text = "Aprobado por Extraordinario";
                else
                {
                    double notaExtraordinario = promedio * 0.3 + completivo * 0.7;
                    if (notaExtraordinario >= 70)
                        txtResultado.Text = "Aprobado por Extraordinario";
                    else
                        txtResultado.Text = "Reprobado";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double ValidarNota(string texto, string nombreNota)
        {
            if (!double.TryParse(texto, out double nota))
                throw new Exception($"{nombreNota} inválida");

            if (nota < 0 || nota > 100)
                throw new Exception($"{nombreNota} debe estar entre 0 y 100");

            return nota;
        }
    }
}
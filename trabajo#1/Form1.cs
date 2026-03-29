namespace trabajo_1
{
    public partial class Form1 : Form
    {
        double num1, num2, num3, promedio;
        string estado;
        public Form1()
        {
            InitializeComponent();
        }
        private double calcularPromedio(double a, double b, double c)
        {
            return (a + b + c) / 3;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private string DeterminarEstado(double prom)
        {
            if (prom >= 60)
                return "Aprobado";
            else
                return "Reprobado";
        }

        private bool ValidarNota(double a, double b, double c)
        {
            if (a < 0 || a > 100 || b < 0 || b > 100 || c < 0 || c > 100)
            {
                MessageBox.Show("Las notas deben estar entre 0 y 100.");
                return false;
            }
            return true;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                num1 = Convert.ToDouble(textBox1.Text);
                num2 = Convert.ToDouble(textBox2.Text);
                num3 = Convert.ToDouble(textBox3.Text);
                if (ValidarNota(num1, num2, num3))
                {
                    promedio = calcularPromedio(num1, num2, num3);
                    estado = DeterminarEstado(promedio);
                    label1.Text = $"Promedio: {promedio:F2}";
                    label2.Text = $"Estado: {estado}";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingrese números válidos.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            label1.Text = "Promedio: ";
            label2.Text = "Estado: ";
        }
    }
    
}

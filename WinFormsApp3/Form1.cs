using System.Numerics;
using System.Threading.Tasks;
namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBoxNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private async void buttonCalculate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxNumber.Text, out int number) || number < 0)
            {
                MessageBox.Show("Введите неотрицательное целое число!");
                return;
            }

            progressBar1.Minimum = 0;
            progressBar1.Maximum = number;
            progressBar1.Value = 0;

            buttonCalculate.Enabled = false;
            textBoxResult.Clear();

            var progress = new Progress<int>(value =>
            {
                progressBar1.Value = value;
            });

            BigInteger result = await Task.Run(() => CalculateFactorial(number, progress));

            textBoxResult.Text = result.ToString();

            buttonCalculate.Enabled = true;
        }

        private BigInteger CalculateFactorial(int number, IProgress<int> progress)
        {
            BigInteger factorial = 1;

            for (int i = 1; i <= number; i++)
            {
                factorial *= i;

                progress.Report(i);

                System.Threading.Thread.Sleep(100);
            }

            return factorial;
        }
    }
}

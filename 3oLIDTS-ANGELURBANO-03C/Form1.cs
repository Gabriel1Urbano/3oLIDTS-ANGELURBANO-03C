using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3oLIDTS_ANGELURBANO_03C
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (tbCelsius.Text != "" || tbFarenheit.Text != "" || tbCelsius.Text != "")
                if (!string.IsNullOrEmpty(tbCelsius.Text))
                {
                    MessageBox.Show("Celsius");
                    float Ce = float.Parse(tbCelsius.Text);
                    float Fa2 = (Ce * 9f / 5f) + 32;
                    tbFarenheit.Text = Fa2.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(tbFarenheit.Text))
                {
                    MessageBox.Show("Farenheit");
                    float Fa = float.Parse(tbFarenheit.Text);
                    float Ce = (Fa - 32) * 5.0f / 9.0f;
                    tbCelsius.Text = Ce.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(tbKelvin.Text))
                {
                    MessageBox.Show("Kelvin");
                    float Ke = float.Parse(tbKelvin.Text);
                    float Ce3 = Ke - 273;
                    tbCelsius.Text = Ce3.ToString();
                    float Fa3 = (Ce3 * 9f / 5f) + 32;
                    tbFarenheit.Text = Fa3.ToString();
                }
                else
                {
                    MessageBox.Show("Ingrese valores para el calculo de la temperatura");
                }
        }

        private void ctnLimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Se limpiaron los valores de los Text Box");

            tbCelsius.Clear();
            tbFarenheit.Clear();
            tbKelvin.Clear();
        }
    }
}


namespace _3oLIDTS_ANGELURBANO_03C
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lbTemperatura = new System.Windows.Forms.Label();
            this.lbCelsius = new System.Windows.Forms.Label();
            this.lbFahrenheit = new System.Windows.Forms.Label();
            this.lbKelvin = new System.Windows.Forms.Label();
            this.tbCelsius = new System.Windows.Forms.TextBox();
            this.tbFarenheit = new System.Windows.Forms.TextBox();
            this.tbKelvin = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.ctnLimpiar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbTemperatura
            // 
            this.lbTemperatura.AutoSize = true;
            this.lbTemperatura.Location = new System.Drawing.Point(163, 45);
            this.lbTemperatura.Name = "lbTemperatura";
            this.lbTemperatura.Size = new System.Drawing.Size(100, 20);
            this.lbTemperatura.TabIndex = 0;
            this.lbTemperatura.Text = "Temperatura";
            // 
            // lbCelsius
            // 
            this.lbCelsius.AutoSize = true;
            this.lbCelsius.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCelsius.Location = new System.Drawing.Point(43, 114);
            this.lbCelsius.Name = "lbCelsius";
            this.lbCelsius.Size = new System.Drawing.Size(98, 29);
            this.lbCelsius.TabIndex = 1;
            this.lbCelsius.Text = "Celsius";
            // 
            // lbFahrenheit
            // 
            this.lbFahrenheit.AutoSize = true;
            this.lbFahrenheit.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFahrenheit.Location = new System.Drawing.Point(47, 178);
            this.lbFahrenheit.Name = "lbFahrenheit";
            this.lbFahrenheit.Size = new System.Drawing.Size(136, 29);
            this.lbFahrenheit.TabIndex = 2;
            this.lbFahrenheit.Text = "Fahrenheit";
            // 
            // lbKelvin
            // 
            this.lbKelvin.AutoSize = true;
            this.lbKelvin.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbKelvin.Location = new System.Drawing.Point(47, 239);
            this.lbKelvin.Name = "lbKelvin";
            this.lbKelvin.Size = new System.Drawing.Size(85, 29);
            this.lbKelvin.TabIndex = 3;
            this.lbKelvin.Text = "Kelvin";
            // 
            // tbCelsius
            // 
            this.tbCelsius.Location = new System.Drawing.Point(203, 114);
            this.tbCelsius.Name = "tbCelsius";
            this.tbCelsius.Size = new System.Drawing.Size(100, 26);
            this.tbCelsius.TabIndex = 4;
            // 
            // tbFarenheit
            // 
            this.tbFarenheit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbFarenheit.Location = new System.Drawing.Point(203, 175);
            this.tbFarenheit.Name = "tbFarenheit";
            this.tbFarenheit.Size = new System.Drawing.Size(100, 19);
            this.tbFarenheit.TabIndex = 5;
            // 
            // tbKelvin
            // 
            this.tbKelvin.Location = new System.Drawing.Point(203, 239);
            this.tbKelvin.Name = "tbKelvin";
            this.tbKelvin.Size = new System.Drawing.Size(100, 26);
            this.tbKelvin.TabIndex = 6;
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.Lime;
            this.btnCalcular.Location = new System.Drawing.Point(85, 340);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(86, 40);
            this.btnCalcular.TabIndex = 7;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // ctnLimpiar
            // 
            this.ctnLimpiar.BackColor = System.Drawing.Color.Red;
            this.ctnLimpiar.Location = new System.Drawing.Point(255, 340);
            this.ctnLimpiar.Name = "ctnLimpiar";
            this.ctnLimpiar.Size = new System.Drawing.Size(78, 40);
            this.ctnLimpiar.TabIndex = 8;
            this.ctnLimpiar.Text = "Limpiar";
            this.ctnLimpiar.UseVisualStyleBackColor = false;
            this.ctnLimpiar.Click += new System.EventHandler(this.ctnLimpiar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(432, 425);
            this.Controls.Add(this.ctnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.tbKelvin);
            this.Controls.Add(this.tbFarenheit);
            this.Controls.Add(this.tbCelsius);
            this.Controls.Add(this.lbKelvin);
            this.Controls.Add(this.lbFahrenheit);
            this.Controls.Add(this.lbCelsius);
            this.Controls.Add(this.lbTemperatura);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTemperatura;
        private System.Windows.Forms.Label lbCelsius;
        private System.Windows.Forms.Label lbFahrenheit;
        private System.Windows.Forms.Label lbKelvin;
        private System.Windows.Forms.TextBox tbCelsius;
        private System.Windows.Forms.TextBox tbFarenheit;
        private System.Windows.Forms.TextBox tbKelvin;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button ctnLimpiar;
    }
}


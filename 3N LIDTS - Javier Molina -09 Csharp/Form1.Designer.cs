namespace _3N_LIDTS___Javier_Molina__09_Csharp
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
            this.lblLimiteTemp = new System.Windows.Forms.Label();
            this.txtLimpTemp = new System.Windows.Forms.TextBox();
            this.lblConexion = new System.Windows.Forms.Label();
            this.btnConectar = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblLimiteTemp
            // 
            this.lblLimiteTemp.AutoSize = true;
            this.lblLimiteTemp.BackColor = System.Drawing.Color.Transparent;
            this.lblLimiteTemp.Font = new System.Drawing.Font("Maiandra GD", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLimiteTemp.Location = new System.Drawing.Point(65, 96);
            this.lblLimiteTemp.Name = "lblLimiteTemp";
            this.lblLimiteTemp.Size = new System.Drawing.Size(219, 22);
            this.lblLimiteTemp.TabIndex = 0;
            this.lblLimiteTemp.Text = "Límite de temperatura:";
            // 
            // txtLimpTemp
            // 
            this.txtLimpTemp.Location = new System.Drawing.Point(106, 147);
            this.txtLimpTemp.Name = "txtLimpTemp";
            this.txtLimpTemp.Size = new System.Drawing.Size(129, 20);
            this.txtLimpTemp.TabIndex = 1;
            // 
            // lblConexion
            // 
            this.lblConexion.AutoSize = true;
            this.lblConexion.BackColor = System.Drawing.Color.Transparent;
            this.lblConexion.Font = new System.Drawing.Font("Consolas", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConexion.ForeColor = System.Drawing.Color.DarkOrchid;
            this.lblConexion.Location = new System.Drawing.Point(75, 198);
            this.lblConexion.Name = "lblConexion";
            this.lblConexion.Size = new System.Drawing.Size(194, 32);
            this.lblConexion.TabIndex = 2;
            this.lblConexion.Text = "Sin conexión";
            // 
            // btnConectar
            // 
            this.btnConectar.Font = new System.Drawing.Font("Consolas", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConectar.ForeColor = System.Drawing.Color.LimeGreen;
            this.btnConectar.Location = new System.Drawing.Point(106, 280);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(123, 45);
            this.btnConectar.TabIndex = 3;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Maiandra GD", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(451, 120);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(140, 25);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "Temperatura";
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.BackColor = System.Drawing.Color.Transparent;
            this.lblTemperatura.Font = new System.Drawing.Font("Consolas", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemperatura.ForeColor = System.Drawing.Color.Blue;
            this.lblTemperatura.Location = new System.Drawing.Point(454, 164);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(137, 75);
            this.lblTemperatura.TabIndex = 5;
            this.lblTemperatura.Text = "0.0";
            // 
            // btnDesconectar
            // 
            this.btnDesconectar.Font = new System.Drawing.Font("Consolas", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDesconectar.ForeColor = System.Drawing.Color.Red;
            this.btnDesconectar.Location = new System.Drawing.Point(456, 280);
            this.btnDesconectar.Name = "btnDesconectar";
            this.btnDesconectar.Size = new System.Drawing.Size(135, 45);
            this.btnDesconectar.TabIndex = 6;
            this.btnDesconectar.Text = "Desconectar";
            this.btnDesconectar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::_3N_LIDTS___Javier_Molina__09_Csharp.Properties.Resources.abstract_background_bokeh_circle_light_blue_abstract_blue_effect_background_light_blue_abstract_background_free_photo;
            this.ClientSize = new System.Drawing.Size(679, 450);
            this.Controls.Add(this.btnDesconectar);
            this.Controls.Add(this.lblTemperatura);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnConectar);
            this.Controls.Add(this.lblConexion);
            this.Controls.Add(this.txtLimpTemp);
            this.Controls.Add(this.lblLimiteTemp);
            this.Name = "Form1";
            this.Text = "Actividad 09. Servomotor y Sensor de temperatura";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLimiteTemp;
        private System.Windows.Forms.TextBox txtLimpTemp;
        private System.Windows.Forms.Label lblConexion;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.Button btnDesconectar;
    }
}


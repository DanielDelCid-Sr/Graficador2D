namespace Graficador2D
{
    partial class Integrantes_e_Instrucciones
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Integrantes_e_Instrucciones));
            this.grpIndicaciones = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnIrGraficador = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.grpIndicaciones.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpIndicaciones
            // 
            this.grpIndicaciones.Controls.Add(this.label1);
            this.grpIndicaciones.Location = new System.Drawing.Point(12, 111);
            this.grpIndicaciones.Name = "grpIndicaciones";
            this.grpIndicaciones.Size = new System.Drawing.Size(454, 408);
            this.grpIndicaciones.TabIndex = 7;
            this.grpIndicaciones.TabStop = false;
            this.grpIndicaciones.Text = "Indicaciones de uso";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(381, 368);
            this.label1.TabIndex = 0;
            this.label1.Text = resources.GetString("label1.Text");
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 553);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(454, 104);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Integrantes";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(182, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Miguel Antonio Amaya Flores";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(204, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Daniel Alexander Del Cid Del Cid";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(256, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(540, 49);
            this.label4.TabIndex = 10;
            this.label4.Text = "Bienvenido al graficador 2D";
            // 
            // btnIrGraficador
            // 
            this.btnIrGraficador.Location = new System.Drawing.Point(708, 292);
            this.btnIrGraficador.Name = "btnIrGraficador";
            this.btnIrGraficador.Size = new System.Drawing.Size(152, 49);
            this.btnIrGraficador.TabIndex = 11;
            this.btnIrGraficador.Text = "Ir al graficador";
            this.btnIrGraficador.UseVisualStyleBackColor = true;
            this.btnIrGraficador.Click += new System.EventHandler(this.btnIrGraficador_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(708, 360);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(152, 49);
            this.button1.TabIndex = 12;
            this.button1.Text = "Salir";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Integrantes_e_Instrucciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(1035, 803);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnIrGraficador);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpIndicaciones);
            this.Name = "Integrantes_e_Instrucciones";
            this.Text = "Integrantes_e_Instrucciones";
            this.grpIndicaciones.ResumeLayout(false);
            this.grpIndicaciones.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpIndicaciones;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnIrGraficador;
        private System.Windows.Forms.Button button1;
    }
}
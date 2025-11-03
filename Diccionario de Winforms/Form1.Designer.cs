namespace Diccionario_de_Winforms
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
            this.BtnMostrar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.DgvInformacion = new System.Windows.Forms.DataGridView();
            this.TextBEdad = new System.Windows.Forms.TextBox();
            this.TextbNombre = new System.Windows.Forms.TextBox();
            this.TextbMatricula = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.BtnAgregar = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.TextbEliminar = new System.Windows.Forms.TextBox();
            this.BtnActualizar = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.Btnact = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.TextbID = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.DgvInformacion)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnMostrar
            // 
            this.BtnMostrar.Location = new System.Drawing.Point(209, 252);
            this.BtnMostrar.Name = "BtnMostrar";
            this.BtnMostrar.Size = new System.Drawing.Size(75, 23);
            this.BtnMostrar.TabIndex = 0;
            this.BtnMostrar.Text = "Mostrar";
            this.BtnMostrar.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nombre:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Edad:";
            // 
            // DgvInformacion
            // 
            this.DgvInformacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvInformacion.Location = new System.Drawing.Point(12, 160);
            this.DgvInformacion.Name = "DgvInformacion";
            this.DgvInformacion.Size = new System.Drawing.Size(472, 86);
            this.DgvInformacion.TabIndex = 3;
            // 
            // TextBEdad
            // 
            this.TextBEdad.Location = new System.Drawing.Point(68, 55);
            this.TextBEdad.Name = "TextBEdad";
            this.TextBEdad.Size = new System.Drawing.Size(100, 20);
            this.TextBEdad.TabIndex = 4;
            // 
            // TextbNombre
            // 
            this.TextbNombre.Location = new System.Drawing.Point(68, 29);
            this.TextbNombre.Name = "TextbNombre";
            this.TextbNombre.Size = new System.Drawing.Size(100, 20);
            this.TextbNombre.TabIndex = 5;
            // 
            // TextbMatricula
            // 
            this.TextbMatricula.Location = new System.Drawing.Point(68, 81);
            this.TextbMatricula.Name = "TextbMatricula";
            this.TextbMatricula.Size = new System.Drawing.Size(100, 20);
            this.TextbMatricula.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Matricula:";
            // 
            // BtnAgregar
            // 
            this.BtnAgregar.Location = new System.Drawing.Point(12, 107);
            this.BtnAgregar.Name = "BtnAgregar";
            this.BtnAgregar.Size = new System.Drawing.Size(173, 23);
            this.BtnAgregar.TabIndex = 8;
            this.BtnAgregar.Text = "Agregar";
            this.BtnAgregar.UseVisualStyleBackColor = true;
            this.BtnAgregar.Click += new System.EventHandler(this.BtnAgregar_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(328, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Matricula:";
            // 
            // TextbEliminar
            // 
            this.TextbEliminar.Location = new System.Drawing.Point(384, 104);
            this.TextbEliminar.Name = "TextbEliminar";
            this.TextbEliminar.Size = new System.Drawing.Size(100, 20);
            this.TextbEliminar.TabIndex = 10;
            this.TextbEliminar.Text = " ";
            // 
            // BtnActualizar
            // 
            this.BtnActualizar.Location = new System.Drawing.Point(394, 130);
            this.BtnActualizar.Name = "BtnActualizar";
            this.BtnActualizar.Size = new System.Drawing.Size(75, 23);
            this.BtnActualizar.TabIndex = 11;
            this.BtnActualizar.Text = "Eliminar";
            this.BtnActualizar.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(328, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Matricula:";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(387, 32);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(100, 20);
            this.textBox5.TabIndex = 13;
            this.textBox5.Text = " ";
            // 
            // Btnact
            // 
            this.Btnact.Location = new System.Drawing.Point(394, 58);
            this.Btnact.Name = "Btnact";
            this.Btnact.Size = new System.Drawing.Size(75, 23);
            this.Btnact.TabIndex = 14;
            this.Btnact.Text = "Actualizar";
            this.Btnact.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(18, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "ID";
            // 
            // TextbID
            // 
            this.TextbID.Location = new System.Drawing.Point(68, 6);
            this.TextbID.Name = "TextbID";
            this.TextbID.Size = new System.Drawing.Size(100, 20);
            this.TextbID.TabIndex = 16;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(496, 298);
            this.Controls.Add(this.TextbID);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Btnact);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.BtnActualizar);
            this.Controls.Add(this.TextbEliminar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.BtnAgregar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TextbMatricula);
            this.Controls.Add(this.TextbNombre);
            this.Controls.Add(this.TextBEdad);
            this.Controls.Add(this.DgvInformacion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnMostrar);
            this.Name = "Form1";
            this.Text = " ";
            ((System.ComponentModel.ISupportInitialize)(this.DgvInformacion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnMostrar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView DgvInformacion;
        private System.Windows.Forms.TextBox TextBEdad;
        private System.Windows.Forms.TextBox TextbNombre;
        private System.Windows.Forms.TextBox TextbMatricula;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BtnAgregar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TextbEliminar;
        private System.Windows.Forms.Button BtnActualizar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Button Btnact;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TextbID;
    }
}


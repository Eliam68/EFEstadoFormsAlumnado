namespace Formularios
{
    partial class FrmBorrarLocalidades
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
            this.label13 = new System.Windows.Forms.Label();
            this.txtComienzaPor = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtIdProv = new System.Windows.Forms.TextBox();
            this.btnBorrarLocalidades = new System.Windows.Forms.Button();
            this.btnMostrarLocalidades = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.btnVolver = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(400, 67);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(166, 13);
            this.label13.TabIndex = 34;
            this.label13.Text = "Localidades que comienzan por...";
            // 
            // txtComienzaPor
            // 
            this.txtComienzaPor.Location = new System.Drawing.Point(590, 64);
            this.txtComienzaPor.Name = "txtComienzaPor";
            this.txtComienzaPor.Size = new System.Drawing.Size(115, 20);
            this.txtComienzaPor.TabIndex = 33;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(158, 64);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(62, 13);
            this.label12.TabIndex = 29;
            this.label12.Text = "Id provincia";
            // 
            // txtIdProv
            // 
            this.txtIdProv.Location = new System.Drawing.Point(258, 64);
            this.txtIdProv.Name = "txtIdProv";
            this.txtIdProv.Size = new System.Drawing.Size(58, 20);
            this.txtIdProv.TabIndex = 28;
            // 
            // btnBorrarLocalidades
            // 
            this.btnBorrarLocalidades.Location = new System.Drawing.Point(436, 121);
            this.btnBorrarLocalidades.Name = "btnBorrarLocalidades";
            this.btnBorrarLocalidades.Size = new System.Drawing.Size(115, 32);
            this.btnBorrarLocalidades.TabIndex = 6;
            this.btnBorrarLocalidades.Text = "Borrar";
            this.btnBorrarLocalidades.UseVisualStyleBackColor = true;
            this.btnBorrarLocalidades.Click += new System.EventHandler(this.btnBorrarLocalidades_Click);
            // 
            // btnMostrarLocalidades
            // 
            this.btnMostrarLocalidades.Location = new System.Drawing.Point(258, 121);
            this.btnMostrarLocalidades.Name = "btnMostrarLocalidades";
            this.btnMostrarLocalidades.Size = new System.Drawing.Size(115, 32);
            this.btnMostrarLocalidades.TabIndex = 35;
            this.btnMostrarLocalidades.Text = "Mostrar localidades ";
            this.btnMostrarLocalidades.UseVisualStyleBackColor = true;
            this.btnMostrarLocalidades.Click += new System.EventHandler(this.btnMostrarLocalidades_Click);
            // 
            // dgv
            // 
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(52, 252);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(721, 138);
            this.dgv.TabIndex = 36;
            // 
            // lblMensaje
            // 
            this.lblMensaje.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblMensaje.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMensaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMensaje.Location = new System.Drawing.Point(67, 188);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(684, 36);
            this.lblMensaje.TabIndex = 37;
            this.lblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(359, 422);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(108, 31);
            this.btnVolver.TabIndex = 38;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // FrmBorrarLocalidades
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 476);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.btnMostrarLocalidades);
            this.Controls.Add(this.btnBorrarLocalidades);
            this.Controls.Add(this.txtComienzaPor);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtIdProv);
            this.Name = "FrmBorrarLocalidades";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Borrar Localidades de provincia que empiezan por...";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtComienzaPor;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtIdProv;
        private System.Windows.Forms.Button btnBorrarLocalidades;
        private System.Windows.Forms.Button btnMostrarLocalidades;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Button btnVolver;
    }
}
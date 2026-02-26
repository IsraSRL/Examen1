namespace Examen1
{
    partial class frmCalculoISR
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtSueldo = new TextBox();
            label1 = new Label();
            btnCalcular = new Button();
            splitContainer1 = new SplitContainer();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtExedente = new TextBox();
            txtNeto = new TextBox();
            txtISR = new TextBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // txtSueldo
            // 
            txtSueldo.Location = new Point(51, 55);
            txtSueldo.Name = "txtSueldo";
            txtSueldo.Size = new Size(291, 23);
            txtSueldo.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(51, 9);
            label1.Name = "label1";
            label1.Size = new Size(293, 22);
            label1.TabIndex = 1;
            label1.Text = "Sueldo mensual del trabajador";
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(157, 84);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(75, 23);
            btnCalcular.TabIndex = 2;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnCalcular);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(txtSueldo);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(label4);
            splitContainer1.Panel2.Controls.Add(label3);
            splitContainer1.Panel2.Controls.Add(label2);
            splitContainer1.Panel2.Controls.Add(txtExedente);
            splitContainer1.Panel2.Controls.Add(txtNeto);
            splitContainer1.Panel2.Controls.Add(txtISR);
            splitContainer1.Size = new Size(387, 270);
            splitContainer1.SplitterDistance = 122;
            splitContainer1.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(275, 23);
            label4.Name = "label4";
            label4.Size = new Size(64, 17);
            label4.TabIndex = 5;
            label4.Text = "Exedente";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 90);
            label3.Name = "label3";
            label3.Size = new Size(82, 17);
            label3.TabIndex = 4;
            label3.Text = "Sueldo neto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 23);
            label2.Name = "label2";
            label2.Size = new Size(89, 17);
            label2.TabIndex = 3;
            label2.Text = "ISR calculado";
            // 
            // txtExedente
            // 
            txtExedente.Location = new Point(275, 41);
            txtExedente.Name = "txtExedente";
            txtExedente.Size = new Size(100, 23);
            txtExedente.TabIndex = 2;
            // 
            // txtNeto
            // 
            txtNeto.Location = new Point(12, 108);
            txtNeto.Name = "txtNeto";
            txtNeto.Size = new Size(363, 23);
            txtNeto.TabIndex = 1;
            // 
            // txtISR
            // 
            txtISR.Location = new Point(12, 41);
            txtISR.Name = "txtISR";
            txtISR.Size = new Size(100, 23);
            txtISR.TabIndex = 0;
            // 
            // frmCalculoISR
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(387, 270);
            Controls.Add(splitContainer1);
            Name = "frmCalculoISR";
            Text = "Calculo del ISR";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtSueldo;
        private Label label1;
        private Button btnCalcular;
        private SplitContainer splitContainer1;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtExedente;
        private TextBox txtNeto;
        private TextBox txtISR;
    }
}

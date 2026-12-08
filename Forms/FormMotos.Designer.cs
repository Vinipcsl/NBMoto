using System;

namespace OficinaMotos.Forms
{
    partial class FormMotos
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
            this.dgvMotos = new System.Windows.Forms.DataGridView();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.txtPlaca = new System.Windows.Forms.TextBox();
            this.lblAno = new System.Windows.Forms.Label();
            this.lblCor = new System.Windows.Forms.Label();
            this.txtCor = new System.Windows.Forms.TextBox();
            this.lblModelo = new System.Windows.Forms.Label();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.numAno = new System.Windows.Forms.NumericUpDown();
            this.lblCliente = new System.Windows.Forms.Label();
            this.dgvAtendimentos = new System.Windows.Forms.DataGridView();
            this.lblDefeito = new System.Windows.Forms.Label();
            this.txtDefeito = new System.Windows.Forms.TextBox();
            this.btnRegistrarDefeito = new System.Windows.Forms.Button();
            this.btnConcluir = new System.Windows.Forms.Button();
            this.btnEmitirOS = new System.Windows.Forms.Button();
            this.txtServicos = new System.Windows.Forms.TextBox();
            this.lblServicosRealizados = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMotos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAno)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtendimentos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMotos
            // 
            this.dgvMotos.AllowUserToAddRows = false;
            this.dgvMotos.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvMotos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMotos.Location = new System.Drawing.Point(294, 12);
            this.dgvMotos.MultiSelect = false;
            this.dgvMotos.Name = "dgvMotos";
            this.dgvMotos.ReadOnly = true;
            this.dgvMotos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMotos.Size = new System.Drawing.Size(618, 212);
            this.dgvMotos.TabIndex = 0;
            this.dgvMotos.SelectionChanged += new System.EventHandler(this.dgvMotos_SelectionChanged);
            // 
            // btnExcluir
            // 
            this.btnExcluir.BackColor = System.Drawing.Color.Red;
            this.btnExcluir.Location = new System.Drawing.Point(669, 230);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(103, 36);
            this.btnExcluir.TabIndex = 6;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSalvar.Location = new System.Drawing.Point(525, 230);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(103, 36);
            this.btnSalvar.TabIndex = 5;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = false;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // btnNovo
            // 
            this.btnNovo.BackColor = System.Drawing.SystemColors.HighlightText;
            this.btnNovo.Location = new System.Drawing.Point(383, 230);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(103, 36);
            this.btnNovo.TabIndex = 4;
            this.btnNovo.Text = "Limpar";
            this.btnNovo.UseVisualStyleBackColor = false;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            // 
            // lblPlaca
            // 
            this.lblPlaca.AutoSize = true;
            this.lblPlaca.Location = new System.Drawing.Point(9, 35);
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.Size = new System.Drawing.Size(34, 13);
            this.lblPlaca.TabIndex = 7;
            this.lblPlaca.Text = "Placa";
            // 
            // txtPlaca
            // 
            this.txtPlaca.Location = new System.Drawing.Point(12, 51);
            this.txtPlaca.MaxLength = 10;
            this.txtPlaca.Name = "txtPlaca";
            this.txtPlaca.Size = new System.Drawing.Size(244, 20);
            this.txtPlaca.TabIndex = 8;
            // 
            // lblAno
            // 
            this.lblAno.AutoSize = true;
            this.lblAno.Location = new System.Drawing.Point(9, 80);
            this.lblAno.Name = "lblAno";
            this.lblAno.Size = new System.Drawing.Size(26, 13);
            this.lblAno.TabIndex = 9;
            this.lblAno.Text = "Ano";
            // 
            // lblCor
            // 
            this.lblCor.AutoSize = true;
            this.lblCor.Location = new System.Drawing.Point(9, 120);
            this.lblCor.Name = "lblCor";
            this.lblCor.Size = new System.Drawing.Size(23, 13);
            this.lblCor.TabIndex = 11;
            this.lblCor.Text = "Cor";
            // 
            // txtCor
            // 
            this.txtCor.Location = new System.Drawing.Point(12, 137);
            this.txtCor.MaxLength = 30;
            this.txtCor.Name = "txtCor";
            this.txtCor.Size = new System.Drawing.Size(244, 20);
            this.txtCor.TabIndex = 12;
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Location = new System.Drawing.Point(9, 163);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(42, 13);
            this.lblModelo.TabIndex = 13;
            this.lblModelo.Text = "Modelo";
            // 
            // txtModelo
            // 
            this.txtModelo.Location = new System.Drawing.Point(12, 179);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.Size = new System.Drawing.Size(244, 20);
            this.txtModelo.TabIndex = 14;
            // 
            // numAno
            // 
            this.numAno.Location = new System.Drawing.Point(12, 97);
            this.numAno.Name = "numAno";
            this.numAno.Size = new System.Drawing.Size(244, 20);
            this.numAno.TabIndex = 15;
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(12, 13);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(39, 13);
            this.lblCliente.TabIndex = 16;
            this.lblCliente.Text = "Cliente";
            // 
            // dgvAtendimentos
            // 
            this.dgvAtendimentos.AllowUserToAddRows = false;
            this.dgvAtendimentos.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvAtendimentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAtendimentos.Location = new System.Drawing.Point(294, 295);
            this.dgvAtendimentos.MultiSelect = false;
            this.dgvAtendimentos.Name = "dgvAtendimentos";
            this.dgvAtendimentos.ReadOnly = true;
            this.dgvAtendimentos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAtendimentos.Size = new System.Drawing.Size(618, 278);
            this.dgvAtendimentos.TabIndex = 17;
            this.dgvAtendimentos.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dgvAtendimentos_RowStateChanged);
            // 
            // lblDefeito
            // 
            this.lblDefeito.AutoSize = true;
            this.lblDefeito.Location = new System.Drawing.Point(9, 260);
            this.lblDefeito.Name = "lblDefeito";
            this.lblDefeito.Size = new System.Drawing.Size(41, 13);
            this.lblDefeito.TabIndex = 18;
            this.lblDefeito.Text = "Defeito";
            // 
            // txtDefeito
            // 
            this.txtDefeito.Location = new System.Drawing.Point(12, 277);
            this.txtDefeito.MaxLength = 500;
            this.txtDefeito.Multiline = true;
            this.txtDefeito.Name = "txtDefeito";
            this.txtDefeito.Size = new System.Drawing.Size(244, 73);
            this.txtDefeito.TabIndex = 19;
            // 
            // btnRegistrarDefeito
            // 
            this.btnRegistrarDefeito.Location = new System.Drawing.Point(40, 356);
            this.btnRegistrarDefeito.Name = "btnRegistrarDefeito";
            this.btnRegistrarDefeito.Size = new System.Drawing.Size(185, 31);
            this.btnRegistrarDefeito.TabIndex = 20;
            this.btnRegistrarDefeito.Text = "Registrar Defeito";
            this.btnRegistrarDefeito.UseVisualStyleBackColor = true;
            this.btnRegistrarDefeito.Click += new System.EventHandler(this.btnRegistrarDefeito_Click);
            // 
            // btnConcluir
            // 
            this.btnConcluir.Location = new System.Drawing.Point(40, 524);
            this.btnConcluir.Name = "btnConcluir";
            this.btnConcluir.Size = new System.Drawing.Size(185, 31);
            this.btnConcluir.TabIndex = 21;
            this.btnConcluir.Text = "Concluido";
            this.btnConcluir.UseVisualStyleBackColor = true;
            this.btnConcluir.Click += new System.EventHandler(this.btnConcluir_Click);
            // 
            // btnEmitirOS
            // 
            this.btnEmitirOS.Location = new System.Drawing.Point(40, 561);
            this.btnEmitirOS.Name = "btnEmitirOS";
            this.btnEmitirOS.Size = new System.Drawing.Size(185, 31);
            this.btnEmitirOS.TabIndex = 22;
            this.btnEmitirOS.Text = " Emitir OS";
            this.btnEmitirOS.UseVisualStyleBackColor = true;
            this.btnEmitirOS.Click += new System.EventHandler(this.btnEmitirOS_Click);
            // 
            // txtServicos
            // 
            this.txtServicos.Location = new System.Drawing.Point(12, 410);
            this.txtServicos.MaxLength = 500;
            this.txtServicos.Multiline = true;
            this.txtServicos.Name = "txtServicos";
            this.txtServicos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtServicos.Size = new System.Drawing.Size(244, 108);
            this.txtServicos.TabIndex = 23;
            // 
            // lblServicosRealizados
            // 
            this.lblServicosRealizados.AutoSize = true;
            this.lblServicosRealizados.Location = new System.Drawing.Point(9, 394);
            this.lblServicosRealizados.Name = "lblServicosRealizados";
            this.lblServicosRealizados.Size = new System.Drawing.Size(103, 13);
            this.lblServicosRealizados.TabIndex = 24;
            this.lblServicosRealizados.Text = "Serviços Realizados";
            // 
            // FormMotos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 622);
            this.Controls.Add(this.lblServicosRealizados);
            this.Controls.Add(this.txtServicos);
            this.Controls.Add(this.btnEmitirOS);
            this.Controls.Add(this.btnConcluir);
            this.Controls.Add(this.btnRegistrarDefeito);
            this.Controls.Add(this.txtDefeito);
            this.Controls.Add(this.lblDefeito);
            this.Controls.Add(this.dgvAtendimentos);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.numAno);
            this.Controls.Add(this.txtModelo);
            this.Controls.Add(this.lblModelo);
            this.Controls.Add(this.txtCor);
            this.Controls.Add(this.lblCor);
            this.Controls.Add(this.lblAno);
            this.Controls.Add(this.txtPlaca);
            this.Controls.Add(this.lblPlaca);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnNovo);
            this.Controls.Add(this.dgvMotos);
            this.Name = "FormMotos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = " ";
            this.Load += new System.EventHandler(this.FormMotos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMotos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAno)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtendimentos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnConcluido_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMotos;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.Label lblAno;
        private System.Windows.Forms.Label lblCor;
        private System.Windows.Forms.TextBox txtCor;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.NumericUpDown numAno;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.DataGridView dgvAtendimentos;
        private System.Windows.Forms.Label lblDefeito;
        private System.Windows.Forms.TextBox txtDefeito;
        private System.Windows.Forms.Button btnRegistrarDefeito;
        private System.Windows.Forms.Button btnConcluir;
        private System.Windows.Forms.Button btnEmitirOS;
        private System.Windows.Forms.TextBox txtServicos;
        private System.Windows.Forms.Label lblServicosRealizados;
    }
}
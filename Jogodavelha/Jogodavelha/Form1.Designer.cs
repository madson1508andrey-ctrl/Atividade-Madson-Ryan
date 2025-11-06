namespace Jogodavelha
{
    partial class Form1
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
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            backgroundWorker3 = new System.ComponentModel.BackgroundWorker();
            textBox1 = new TextBox();
            buttonIniciar = new Button();
            groupBoxJogadores = new GroupBox();
            jogadorDois = new TextBox();
            jogadorUm = new TextBox();
            groupBoxPlacar = new GroupBox();
            labelPLacar2 = new Label();
            labelPLacar1 = new Label();
            groupBoxEmpate = new GroupBox();
            labelEmpate = new Label();
            groupBoxOpcoes = new GroupBox();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            buttonReset = new Button();
            buttonSair = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            groupBoxJogadores.SuspendLayout();
            groupBoxPlacar.SuspendLayout();
            groupBoxEmpate.SuspendLayout();
            groupBoxOpcoes.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.Location = new Point(-9, 223);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(809, 254);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // buttonIniciar
            // 
            buttonIniciar.BackColor = Color.White;
            buttonIniciar.FlatStyle = FlatStyle.Popup;
            buttonIniciar.Location = new Point(377, 181);
            buttonIniciar.Name = "buttonIniciar";
            buttonIniciar.Size = new Size(132, 42);
            buttonIniciar.TabIndex = 7;
            buttonIniciar.Text = "Iniciar";
            buttonIniciar.UseVisualStyleBackColor = false;
            // 
            // groupBoxJogadores
            // 
            groupBoxJogadores.Controls.Add(jogadorDois);
            groupBoxJogadores.Controls.Add(jogadorUm);
            groupBoxJogadores.Font = new Font("SansSerif", 14.2499981F, FontStyle.Italic, GraphicsUnit.Point);
            groupBoxJogadores.Location = new Point(8, 12);
            groupBoxJogadores.Name = "groupBoxJogadores";
            groupBoxJogadores.Size = new Size(257, 113);
            groupBoxJogadores.TabIndex = 8;
            groupBoxJogadores.TabStop = false;
            groupBoxJogadores.Text = "Jogadores";
            // 
            // jogadorDois
            // 
            jogadorDois.Location = new Point(7, 65);
            jogadorDois.Name = "jogadorDois";
            jogadorDois.Size = new Size(230, 30);
            jogadorDois.TabIndex = 16;
            // 
            // jogadorUm
            // 
            jogadorUm.Location = new Point(7, 29);
            jogadorUm.Name = "jogadorUm";
            jogadorUm.Size = new Size(230, 30);
            jogadorUm.TabIndex = 15;
            // 
            // groupBoxPlacar
            // 
            groupBoxPlacar.Controls.Add(labelPLacar2);
            groupBoxPlacar.Controls.Add(labelPLacar1);
            groupBoxPlacar.Font = new Font("SansSerif", 14.2499981F, FontStyle.Italic, GraphicsUnit.Point);
            groupBoxPlacar.Location = new Point(271, 12);
            groupBoxPlacar.Name = "groupBoxPlacar";
            groupBoxPlacar.Size = new Size(257, 113);
            groupBoxPlacar.TabIndex = 9;
            groupBoxPlacar.TabStop = false;
            groupBoxPlacar.Text = "Placar";
            // 
            // labelPLacar2
            // 
            labelPLacar2.AutoSize = true;
            labelPLacar2.Font = new Font("SansSerif", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point);
            labelPLacar2.Location = new Point(6, 66);
            labelPLacar2.Name = "labelPLacar2";
            labelPLacar2.Size = new Size(79, 25);
            labelPLacar2.TabIndex = 18;
            labelPLacar2.Text = "Placar:";
            // 
            // labelPLacar1
            // 
            labelPLacar1.AutoSize = true;
            labelPLacar1.Font = new Font("SansSerif", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point);
            labelPLacar1.Location = new Point(6, 26);
            labelPLacar1.Name = "labelPLacar1";
            labelPLacar1.Size = new Size(77, 25);
            labelPLacar1.TabIndex = 17;
            labelPLacar1.Text = "placar:";
            labelPLacar1.Click += label1_Click;
            // 
            // groupBoxEmpate
            // 
            groupBoxEmpate.Controls.Add(labelEmpate);
            groupBoxEmpate.Font = new Font("SansSerif", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxEmpate.Location = new Point(534, 12);
            groupBoxEmpate.Name = "groupBoxEmpate";
            groupBoxEmpate.Size = new Size(257, 113);
            groupBoxEmpate.TabIndex = 10;
            groupBoxEmpate.TabStop = false;
            groupBoxEmpate.Text = "Empate";
            // 
            // labelEmpate
            // 
            labelEmpate.AutoSize = true;
            labelEmpate.Font = new Font("SansSerif", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point);
            labelEmpate.Location = new Point(84, 50);
            labelEmpate.Name = "labelEmpate";
            labelEmpate.Size = new Size(85, 25);
            labelEmpate.TabIndex = 19;
            labelEmpate.Text = "Empate";
            labelEmpate.Click += labelEmpate_Click;
            // 
            // groupBoxOpcoes
            // 
            groupBoxOpcoes.Controls.Add(checkBox2);
            groupBoxOpcoes.Controls.Add(checkBox1);
            groupBoxOpcoes.Font = new Font("SansSerif", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxOpcoes.Location = new Point(12, 147);
            groupBoxOpcoes.Name = "groupBoxOpcoes";
            groupBoxOpcoes.Size = new Size(172, 76);
            groupBoxOpcoes.TabIndex = 11;
            groupBoxOpcoes.TabStop = false;
            groupBoxOpcoes.Text = "Opções";
            groupBoxOpcoes.Enter += groupBox1_Enter;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            checkBox2.Location = new Point(91, 21);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(63, 49);
            checkBox2.TabIndex = 13;
            checkBox2.Text = "O";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            checkBox1.Location = new Point(16, 21);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(60, 49);
            checkBox1.TabIndex = 12;
            checkBox1.Text = "X";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // buttonReset
            // 
            buttonReset.BackColor = Color.White;
            buttonReset.FlatStyle = FlatStyle.Popup;
            buttonReset.Location = new Point(515, 181);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(132, 42);
            buttonReset.TabIndex = 21;
            buttonReset.Text = "Resetar";
            buttonReset.UseVisualStyleBackColor = false;
            // 
            // buttonSair
            // 
            buttonSair.BackColor = Color.White;
            buttonSair.FlatStyle = FlatStyle.Popup;
            buttonSair.Location = new Point(653, 181);
            buttonSair.Name = "buttonSair";
            buttonSair.Size = new Size(132, 42);
            buttonSair.TabIndex = 22;
            buttonSair.Text = "Sair";
            buttonSair.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.Location = new Point(234, 239);
            button1.Name = "button1";
            button1.Size = new Size(94, 72);
            button1.TabIndex = 27;
            button1.Tag = "";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Escolha;
            // 
            // button2
            // 
            button2.Location = new Point(334, 239);
            button2.Name = "button2";
            button2.Size = new Size(94, 72);
            button2.TabIndex = 28;
            button2.UseVisualStyleBackColor = true;
            button2.Click += Escolha;
            // 
            // button3
            // 
            button3.Location = new Point(434, 239);
            button3.Name = "button3";
            button3.Size = new Size(94, 72);
            button3.TabIndex = 29;
            button3.UseVisualStyleBackColor = true;
            button3.Click += Escolha;
            // 
            // button4
            // 
            button4.Location = new Point(234, 317);
            button4.Name = "button4";
            button4.Size = new Size(94, 72);
            button4.TabIndex = 30;
            button4.UseVisualStyleBackColor = true;
            button4.Click += Escolha;
            // 
            // button5
            // 
            button5.Location = new Point(334, 317);
            button5.Name = "button5";
            button5.Size = new Size(94, 72);
            button5.TabIndex = 31;
            button5.UseVisualStyleBackColor = true;
            button5.Click += Escolha;
            // 
            // button6
            // 
            button6.Location = new Point(434, 317);
            button6.Name = "button6";
            button6.Size = new Size(94, 72);
            button6.TabIndex = 32;
            button6.Tag = "";
            button6.UseVisualStyleBackColor = true;
            button6.Click += Escolha;
            // 
            // button7
            // 
            button7.Location = new Point(234, 395);
            button7.Name = "button7";
            button7.Size = new Size(94, 72);
            button7.TabIndex = 33;
            button7.UseVisualStyleBackColor = true;
            button7.Click += Escolha;
            // 
            // button8
            // 
            button8.Location = new Point(334, 395);
            button8.Name = "button8";
            button8.Size = new Size(94, 72);
            button8.TabIndex = 34;
            button8.UseVisualStyleBackColor = true;
            button8.Click += Escolha;
            // 
            // button9
            // 
            button9.Location = new Point(434, 395);
            button9.Name = "button9";
            button9.Size = new Size(94, 72);
            button9.TabIndex = 35;
            button9.UseVisualStyleBackColor = true;
            button9.Click += Escolha;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Red;
            ClientSize = new Size(800, 476);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(buttonSair);
            Controls.Add(buttonReset);
            Controls.Add(groupBoxOpcoes);
            Controls.Add(groupBoxEmpate);
            Controls.Add(groupBoxPlacar);
            Controls.Add(groupBoxJogadores);
            Controls.Add(buttonIniciar);
            Controls.Add(textBox1);
            Name = "Form1";
            Load += Form1_Load;
            groupBoxJogadores.ResumeLayout(false);
            groupBoxJogadores.PerformLayout();
            groupBoxPlacar.ResumeLayout(false);
            groupBoxPlacar.PerformLayout();
            groupBoxEmpate.ResumeLayout(false);
            groupBoxEmpate.PerformLayout();
            groupBoxOpcoes.ResumeLayout(false);
            groupBoxOpcoes.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.ComponentModel.BackgroundWorker backgroundWorker3;
        private TextBox textBox1;
        private Button buttonIniciar;
        private GroupBox groupBoxJogadores;
        private GroupBox groupBoxPlacar;
        private GroupBox groupBoxEmpate;
        private GroupBox groupBoxOpcoes;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private Button buttonReset;
        private Button buttonSair;
        private TextBox jogadorUm;
        private TextBox jogadorDois;
        private Label labelPLacar1;
        private Label labelPLacar2;
        private Label labelEmpate;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
    }
}
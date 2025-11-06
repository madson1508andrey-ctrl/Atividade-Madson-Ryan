namespace Jogodavelha
{
    public partial class Form1 : Form
    {
        bool VezdoX;
        bool Encerrado;
        bool Jogadas;
        int VerificarVencedor;
        bool VezdoO;


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int radius = 20;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void labelEmpate_Click(object sender, EventArgs e)
        {

        }

        private void Escolha(object sender, EventArgs e)
        {
            if (Encerrado)
            {
                return;
            }
            Button btn = (Button)sender;

            if (btn.Text != "")
            {
                return;
            }
            if (VezdoX)
            {
                btn.Text = "X";
            }
            else
            {
                btn.Text = O;
            }

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

    }

    

 }
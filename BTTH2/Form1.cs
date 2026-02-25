using System.Drawing;

namespace BTTH2
{
    public partial class Form1 : Form
    {
        //bool rbNamChecked = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Them_Click(object sender, EventArgs e)
        {

            string GioiTinh = rbNam.Checked ? "Nam" : "Nữ";


            dataGridView1.Rows.Add(
                HoTen.Text,
                NgaySinh.Value.ToString("dd/MM/yyyy"),
                GioiTinh,
                Quequan.Text,
                Lop.Text,
                Khoa.Text
            );

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void rbNam_CheckedChanged(object sender, EventArgs e)
        {
        //    rbNamChecked = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
        }
    }
}

//Aurelien Ebeng Djeungoue Mokube
//15 of June 2023
//ID:202211536
//App converts metre to cm and yd and also converts from km to mile and m
using System;
using System.Windows.Forms;

namespace MidtermFormApp
{
    public partial class frm_LengthConvert : Form
    {
        public frm_LengthConvert()
        {
            InitializeComponent();
        }

        MetricLength obj = new MetricLength();

        private void btnM_Yd_Click(object sender, EventArgs e)
        {
            try
            {
                obj.NumForConversion = Convert.ToDouble(txtBox1.Text);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                txtBox1.Focus();
            }
            txtBox2.Text = Convert.ToString(obj.ConvertFromMetreToCentimetre());
            txtBox3.Text = Convert.ToString(obj.ConvertFromMetreToYards());
            txtBox4.Focus();
        }

        private void btnKm_Mile_Click(object sender, EventArgs e)
        {
            try
            {
                obj.NumForConversion = Convert.ToDouble(txtBox4.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                txtBox4.Focus();
            }
            txtBox5.Text = Convert.ToString(obj.ConvertFromKilometreToMetre());
            txtBox6.Text = Convert.ToString(obj.ConvertFromKilometreToMiles());
            txtBox1.Focus();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtBox1.Text = "0";
            txtBox2.Text = "0";
            txtBox3.Text = "0";
            txtBox4.Text = "0";
            txtBox5.Text = "0";
            txtBox6.Text = "0";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to exit the app?", "Exit",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question).ToString() == "OK")
            {
                this.Close();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace โปรแกรมคำนวณภาษีป้าย
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
          
        }

        private void txtjumnuan_TextChanged(object sender, EventArgs e)
        {

        }

        private void process_Click(object sender, EventArgs e)
        {
            double kwang = 0, yao, count =0 , areapai = 0, pricevatpai = 0, basevat = 0, pricecount = 0;
            kwang = Convert.ToDouble(txtkwang.Text);
            yao = Convert.ToDouble(txtyao.Text);
          
            if ((txtkwang.Text == "") || (txtyao.Text == "") || (cmbtype.SelectedIndex == -1) || (cmbjumnuan.SelectedIndex == -1))
            {
                MessageBox.Show("กรุณากรอกข้อมูล");
            }
            else
            {
                if (cmbjumnuan.SelectedIndex == 0)
                {
                    if (cmbtype.SelectedIndex == 0)
                    {
                        areapai = kwang * yao;
                        basevat = areapai / 500;
                        pricevatpai = basevat * 5;
                        MessageBox.Show("พื้นที่ป้าย =" + areapai +"\n"+ "ราคาภาษี = " + pricevatpai);
                    }
                    else if (cmbtype.SelectedIndex == 1)
                    {
                        areapai = kwang * yao;
                        basevat = areapai / 500;
                        pricevatpai = basevat * 26;
                        MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษี = " + pricevatpai);
                    }
                    else if (cmbtype.SelectedIndex == 2)
                    {
                        areapai = kwang * yao;
                        basevat = areapai / 500;
                        pricevatpai = basevat * 50;
                        MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษี = " + pricevatpai);
                    }
                    else if (cmbtype.SelectedIndex == 3)
                    {
                        areapai = kwang * yao;
                        basevat = areapai / 500;
                        pricevatpai = basevat * 40;
                        MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษี = " + pricevatpai);
                    }
                    else if (cmbtype.SelectedIndex == 4)
                    {
                        areapai = kwang * yao;
                        basevat = areapai / 500;
                        pricevatpai = basevat * 1010;
                        MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษี = " + pricevatpai);
                    }
                    else if (cmbtype.SelectedIndex == 5)
                    {
                        areapai = kwang * yao;
                        basevat = areapai / 500;
                        pricevatpai = basevat * 1020;
                        MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษี = " + pricevatpai);
                    }
                    else if (cmbtype.SelectedIndex == 6)
                    {
                        areapai = kwang * yao;
                        basevat = areapai / 500;
                        pricevatpai = basevat * 1030;
                        MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษี = " + pricevatpai);
                    }
                    else if (cmbtype.SelectedIndex == 7)
                    {
                        areapai = kwang * yao;
                        basevat = areapai / 500;
                        pricevatpai = basevat * 1040;
                        MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษี = " + pricevatpai);
                    }
                }
                else if (cmbjumnuan.SelectedIndex == 1)
                {
                    count = Convert.ToDouble(txtjumnuan.Text);
                    if (txtjumnuan.Text == "")
                    {
                        MessageBox.Show("กรุณากรอกข้อมูล");
                    }
                    else
                    {
                        if (cmbtype.SelectedIndex == 0)
                        {
                            areapai = kwang * yao;
                            basevat = areapai / 500;
                            pricevatpai = basevat * 5;
                            pricecount = pricevatpai * count;
                            MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษีต่อหนึ่งป้าย = " + pricevatpai + "\n" + "ราคาภาษีรวมทุกป้าย =" + pricecount);
                        }
                        else if (cmbtype.SelectedIndex == 1)
                        {
                            areapai = kwang * yao;
                            basevat = areapai / 500;
                            pricevatpai = basevat * 26;
                            pricecount = pricevatpai * count;
                            MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษีต่อหนึ่งป้าย = " + pricevatpai + "\n" + "ราคาภาษีรวมทุกป้าย =" + pricecount);
                        }
                        else if (cmbtype.SelectedIndex == 2)
                        {
                            areapai = kwang * yao;
                            basevat = areapai / 500;
                            pricevatpai = basevat * 50;
                            pricecount = pricevatpai * count;
                            MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษีต่อหนึ่งป้าย = " + pricevatpai + "\n" + "ราคาภาษีรวมทุกป้าย =" + pricecount);
                        }
                        else if (cmbtype.SelectedIndex == 3)
                        {
                            areapai = kwang * yao;
                            basevat = areapai / 500;
                            pricevatpai = basevat * 40;
                            pricecount = pricevatpai * count;
                            MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษีต่อหนึ่งป้าย = " + pricevatpai + "\n" + "ราคาภาษีรวมทุกป้าย =" + pricecount);
                        }
                        else if (cmbtype.SelectedIndex == 4)
                        {
                            areapai = kwang * yao;
                            basevat = areapai / 500;
                            pricevatpai = basevat * 1010;
                            pricecount = pricevatpai * count;
                            MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษีต่อหนึ่งป้าย = " + pricevatpai + "\n" + "ราคาภาษีรวมทุกป้าย =" + pricecount);
                        }
                        else if (cmbtype.SelectedIndex == 5)
                        {
                            areapai = kwang * yao;
                            basevat = areapai / 500;
                            pricevatpai = basevat * 1020;
                            pricecount = pricevatpai * count;
                            MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษีต่อหนึ่งป้าย = " + pricevatpai + "\n" + "ราคาภาษีรวมทุกป้าย =" + pricecount);
                        }
                        else if (cmbtype.SelectedIndex == 6)
                        {
                            areapai = kwang * yao;
                            basevat = areapai / 500;
                            pricevatpai = basevat * 1030;
                            pricecount = pricevatpai * count;
                            MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษีต่อหนึ่งป้าย = " + pricevatpai + "\n" + "ราคาภาษีรวมทุกป้าย =" + pricecount);
                        }
                        else if (cmbtype.SelectedIndex == 7)
                        {
                            areapai = kwang * yao;
                            basevat = areapai / 500;
                            pricevatpai = basevat * 1040;
                            pricecount = pricevatpai * count;
                            MessageBox.Show("พื้นที่ป้าย =" + areapai + "\n" + "ราคาภาษีต่อหนึ่งป้าย = " + pricevatpai + "\n" + "ราคาภาษีรวมทุกป้าย =" + pricecount);
                        }
                    }
                }
            }

        }
        private void cmbjumnuan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbjumnuan.SelectedIndex == 0)
            {
                lbljumnuan.Visible = false;
                txtjumnuan.Visible = false;
            }
            else if (cmbjumnuan.SelectedIndex == 1)
            {
                lbljumnuan.Visible = true;
                txtjumnuan.Visible = true;
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            txtkwang.Text = "";
            txtyao.Text = "";
            cmbtype.SelectedIndex = -1;
            cmbjumnuan.SelectedIndex = -1;
            txtjumnuan.Text = "";
        }
    }
}

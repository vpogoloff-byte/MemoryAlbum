namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        List<string> listcurrentMonthImages = new List<string>();
        int currentImageIndex = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void startButton_Click(object sender, EventArgs e)
        {

            panel1.Visible = false;
            panelMenu.BringToFront();
            panelMenu.Visible = true;

        }

        private void MonthButton_Click(object sender, EventArgs e)
        {

            string buttonName = ((Button)sender).Name;

            if (sender is Button clickedButton)

            {
                panelMenu.Visible = false;
                panelContent.Visible = true;

                switch (buttonName)
                {
                    case "button1":
                        {
                            currentImageIndex = 0;
                            listcurrentMonthImages = new List<string>();
                            listcurrentMonthImages.Add("Images/january_1.jpg");
                            listcurrentMonthImages.Add("Images/january_2.jpg");
                            listcurrentMonthImages.Add("Images/january_3.jpg");
                            listcurrentMonthImages.Add("Images/january_4.jpg");
                            listcurrentMonthImages.Add("Images/january_5.jpg");
                            listcurrentMonthImages.Add("Images/january_6.jpg");
                            listcurrentMonthImages.Add("Images/january_7.jpg");
                            listcurrentMonthImages.Add("Images/january_8.jpg");
                            listcurrentMonthImages.Add("Images/january_9.jpg");
                            listcurrentMonthImages.Add("Images/january_10.jpg");
                            listcurrentMonthImages.Add("Images/january_11.jpg");
                            pictureBox1.Image = Image.FromFile(listcurrentMonthImages[currentImageIndex]);
                            break;
                        }
                    case "button2":
                        {
                            currentImageIndex = 0;
                            listcurrentMonthImages = new List<string>();
                            listcurrentMonthImages.Add("Images/feb_1.jpg");
                            listcurrentMonthImages.Add("Images/feb_2.jpg");
                            listcurrentMonthImages.Add("Images/feb_3.jpg");
                            listcurrentMonthImages.Add("Images/feb_4.jpg");
                            listcurrentMonthImages.Add("Images/feb_5.jpg");
                            pictureBox1.Image = Image.FromFile(listcurrentMonthImages[currentImageIndex]);
                            break;
                        }
                    case "button3":
                        {
                            currentImageIndex = 0;
                            listcurrentMonthImages = new List<string>();
                            listcurrentMonthImages.Add("Images/mar_1.jpg");
                            listcurrentMonthImages.Add("Images/mar_2.jpg");
                            listcurrentMonthImages.Add("Images/mar_3.jpg");
                            listcurrentMonthImages.Add("Images/mar_4.jpg");
                            listcurrentMonthImages.Add("Images/mar_5.jpg");
                            listcurrentMonthImages.Add("Images/mar_6.jpg");
                            listcurrentMonthImages.Add("Images/mar_7.jpg");
                            listcurrentMonthImages.Add("Images/mar_8.jpg");
                            listcurrentMonthImages.Add("Images/mar_9.jpg");
                            listcurrentMonthImages.Add("Images/mar_10.jpg");
                            listcurrentMonthImages.Add("Images/mar_11.jpg");
                            listcurrentMonthImages.Add("Images/mar_12.jpg");
                            listcurrentMonthImages.Add("Images/mar_13.jpg");
                            listcurrentMonthImages.Add("Images/mar_14.jpg");
                            listcurrentMonthImages.Add("Images/mar_15.jpg");
                            listcurrentMonthImages.Add("Images/mar_16.jpg");
                            listcurrentMonthImages.Add("Images/mar_17.jpg");
                            listcurrentMonthImages.Add("Images/mar_18.jpg");
                            listcurrentMonthImages.Add("Images/mar_19.jpg");
                            listcurrentMonthImages.Add("Images/mar_20.jpg");
                            listcurrentMonthImages.Add("Images/mar_21.jpg");
                            listcurrentMonthImages.Add("Images/mar_22.jpg");
                            listcurrentMonthImages.Add("Images/mar_23.jpg");
                            pictureBox1.Image = Image.FromFile(listcurrentMonthImages[currentImageIndex]);
                            break;
                        }
                    case "button4":
                        {
                            currentImageIndex = 0;
                            listcurrentMonthImages = new List<string>();
                            listcurrentMonthImages.Add("Images/apr_1.jpg");
                            listcurrentMonthImages.Add("Images/apr_2.jpg");
                            listcurrentMonthImages.Add("Images/apr_3.jpg");
                            listcurrentMonthImages.Add("Images/apr_4.jpg");
                            listcurrentMonthImages.Add("Images/apr_5.jpg");
                            listcurrentMonthImages.Add("Images/apr_6.jpg");
                            listcurrentMonthImages.Add("Images/apr_7.jpg");
                            listcurrentMonthImages.Add("Images/apr_8.jpg");
                            listcurrentMonthImages.Add("Images/apr_9.jpg");
                            listcurrentMonthImages.Add("Images/apr_10.jpg");
                            listcurrentMonthImages.Add("Images/apr_11.jpg");
                            listcurrentMonthImages.Add("Images/apr_12.jpg");
                            listcurrentMonthImages.Add("Images/apr_13.jpg");
                            listcurrentMonthImages.Add("Images/apr_14.jpg");
                            pictureBox1.Image = Image.FromFile(listcurrentMonthImages[currentImageIndex]);
                            break;
                        }
                    case "button5":
                        {
                            currentImageIndex = 0;
                            listcurrentMonthImages = new List<string>();
                            listcurrentMonthImages.Add("Images/may_1.jpg");
                            listcurrentMonthImages.Add("Images/may_2.jpg");
                            listcurrentMonthImages.Add("Images/may_3.jpg");
                            listcurrentMonthImages.Add("Images/may_4.jpg");
                            listcurrentMonthImages.Add("Images/may_5.jpg");
                            listcurrentMonthImages.Add("Images/may_6.jpg");
                            listcurrentMonthImages.Add("Images/may_7.jpg");
                            listcurrentMonthImages.Add("Images/may_8.jpg");
                            listcurrentMonthImages.Add("Images/may_9.jpg");
                            listcurrentMonthImages.Add("Images/may_10.jpg");
                            listcurrentMonthImages.Add("Images/may_11.jpg");
                            listcurrentMonthImages.Add("Images/may_12.jpg");
                            listcurrentMonthImages.Add("Images/may_13.jpg");
                            listcurrentMonthImages.Add("Images/may_14.jpg");
                            listcurrentMonthImages.Add("Images/may_15.jpg");
                            listcurrentMonthImages.Add("Images/may_16.jpg");
                            pictureBox1.Image = Image.FromFile(listcurrentMonthImages[currentImageIndex]);
                            break;
                        }
                    case "button6":
                        {
                            currentImageIndex = 0;
                            listcurrentMonthImages = new List<string>();
                            listcurrentMonthImages.Add("Images/jun_1.jpg");
                            listcurrentMonthImages.Add("Images/jun_2.jpg");
                            listcurrentMonthImages.Add("Images/jun_3.jpg");
                            listcurrentMonthImages.Add("Images/jun_4.jpg");
                            listcurrentMonthImages.Add("Images/jun_5.jpg");
                            listcurrentMonthImages.Add("Images/jun_6.jpg");
                            listcurrentMonthImages.Add("Images/jun_7.jpg");
                            listcurrentMonthImages.Add("Images/jun_8.jpg");
                            listcurrentMonthImages.Add("Images/jun_9.jpg");
                            listcurrentMonthImages.Add("Images/jun_10.jpg");
                            listcurrentMonthImages.Add("Images/jun_11.jpg");
                            listcurrentMonthImages.Add("Images/jun_12.jpg");
                            listcurrentMonthImages.Add("Images/jun_13.jpg");
                            listcurrentMonthImages.Add("Images/jun_14.jpg");
                            listcurrentMonthImages.Add("Images/jun_15.jpg");
                            listcurrentMonthImages.Add("Images/jun_16.jpg");
                            listcurrentMonthImages.Add("Images/jun_17.jpg");
                            pictureBox1.Image = Image.FromFile(listcurrentMonthImages[currentImageIndex]);
                            break;
                        }
                    case "button7":
                        {

                            break;
                        }
                    case "button8":
                        {

                            break;
                        }
                    case "button9":
                        {

                            break;
                        }
                    case "button10":
                        {

                            break;
                        }
                    case "button11":
                        {

                            break;
                        }
                    case "button12":
                        {

                            break;
                        }
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            panelContent.Visible = false;
            panelMenu.Visible = true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            currentImageIndex++;
            if (currentImageIndex >= listcurrentMonthImages.Count)
            {
                currentImageIndex = 0;
            }
            pictureBox1.Image = Image.FromFile(listcurrentMonthImages[currentImageIndex]);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            currentImageIndex--;
            if(currentImageIndex < 0)
            {
                currentImageIndex = listcurrentMonthImages.Count - 1;
            }
            pictureBox1.Image = Image.FromFile(listcurrentMonthImages[currentImageIndex]);
        }
    }
}

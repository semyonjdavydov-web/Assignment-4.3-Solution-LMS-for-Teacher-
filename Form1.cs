namespace Assignment_4._3_Solution__LMS_for_Teacher_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Set up event for login button, if it matches, it goes to form 2.
        // Otherwise, show an invalid login message.
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUserId.Text == "Teacher" && txtPassword.Text == "Admin")
            {
                Form2 form = new Form2();

                form.FormClosed += (sender, e) => this.Close();

                form.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password");
            }
        }
    }
}
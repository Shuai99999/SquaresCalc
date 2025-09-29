namespace SquaresCalc
{
    public partial class SquaresCalc : Form
    {
        public SquaresCalc()
        {
            InitializeComponent();
        }

        private void btn_calculate_Click(object sender, EventArgs e)
        {
            int lowerLimit = 0;
            int upperLimit = 0;
            int countBy = 1;

            listbox_result.Items.Clear();

            try
            {
                lowerLimit = int.Parse(txt_lowerLimit.Text);
                upperLimit = int.Parse(txt_upperLimit.Text);
                countBy = int.Parse(txt_countBy.Text);

                if (lowerLimit > upperLimit)
                {
                    int temp = lowerLimit;
                    lowerLimit = upperLimit;
                    upperLimit = temp;
                }

                    for (int x = lowerLimit; x <= upperLimit; x = x + countBy)
                {
                    listbox_result.Items.Add("x = " + x + " squred = " + x * x);
                }
         
            }
            catch
            {
                MessageBox.Show("Please enter valid integers for both limits.");
            }

        }
    }
}

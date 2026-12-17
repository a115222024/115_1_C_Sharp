namespace PassByValueDemo
{
    public partial class Form1 : Form
    {
        private object lblEditingValue;

        public Form1()
        {
            InitializeComponent();
        }

        public object Value { get; private set; }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            int inputValue;
            if (int.TryParse(textBoxOriginalValue.Text, out inputValue))
            {
                modifyValue(ref inputValue);
                labelModifiedValueOutput.Text = inputValue.ToString();
            }
            else
            {
                MessageBox.Show("請輸入有效的整數值。");
            }
        }

        private object modifyValue(ref int inputValue)
        {
            inputValue *= 10;
            lblEditingValue.Text = Value.ToString();
            return Value;
        }
    }
}

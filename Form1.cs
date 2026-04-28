namespace VRC_OSC_Sender
{
    public partial class Form1 : Form
    {
        int _port = 9000;
        string _IP = "127.0.0.1";
        SharpOSC.UDPSender _sender;
        SharpOSC.OscMessage _message;
        float _value = 0.0f;
        public Form1()
        {
            InitializeComponent();
            _sender = new SharpOSC.UDPSender(_IP, _port);
        }

        private void button_Send_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        void SendMessage()
        {
            if (float.TryParse(textBox_Value.Text, out _value))
            {
                _message = new SharpOSC.OscMessage(textBox_Address.Text, _value);
                _sender.Send(_message);
            }
        }

        private void textBox_Value_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                SendMessage();
                e.Handled = true;
            }
        }
    }
}

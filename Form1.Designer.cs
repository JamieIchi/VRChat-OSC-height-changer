namespace VRC_OSC_Sender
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
            textBox_Address = new TextBox();
            textBox_Value = new TextBox();
            button_Send = new Button();
            SuspendLayout();
            // 
            // textBox_Address
            // 
            textBox_Address.Font = new Font("Segoe UI", 14F);
            textBox_Address.Location = new Point(12, 12);
            textBox_Address.Name = "textBox_Address";
            textBox_Address.Size = new Size(347, 32);
            textBox_Address.TabIndex = 0;
            textBox_Address.Text = "/avatar/eyeheight";
            // 
            // textBox_Value
            // 
            textBox_Value.Font = new Font("Segoe UI", 24F);
            textBox_Value.Location = new Point(12, 83);
            textBox_Value.Name = "textBox_Value";
            textBox_Value.Size = new Size(347, 50);
            textBox_Value.TabIndex = 1;
            textBox_Value.Text = "10.0";
            textBox_Value.KeyPress += textBox_Value_KeyPress;
            // 
            // button_Send
            // 
            button_Send.Font = new Font("Segoe UI", 32F);
            button_Send.Location = new Point(12, 178);
            button_Send.Name = "button_Send";
            button_Send.Size = new Size(347, 115);
            button_Send.TabIndex = 2;
            button_Send.Text = "Send";
            button_Send.UseVisualStyleBackColor = true;
            button_Send.Click += button_Send_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(371, 305);
            Controls.Add(button_Send);
            Controls.Add(textBox_Value);
            Controls.Add(textBox_Address);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox_Address;
        private TextBox textBox_Value;
        private Button button_Send;
    }
}

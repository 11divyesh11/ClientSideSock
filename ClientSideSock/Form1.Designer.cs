//namespace ClientSideSock
//{
//    partial class Form1
//    {
//        /// <summary>
//        ///  Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary>
//        ///  Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        /// <summary>
//        ///  Required method for Designer support - do not modify
//        ///  the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            SuspendLayout();
//            // 
//            // Form1
//            // 
//            AutoScaleDimensions = new SizeF(7F, 15F);
//            AutoScaleMode = AutoScaleMode.Font;
//            ClientSize = new Size(479, 134);
//            Name = "Form1";
//            Text = "Form1";
//            ResumeLayout(false);
//        }

//        #endregion
//    }
//}
namespace TcpClientWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtServerAddress;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtResponse;

        private void InitializeComponent()
        {
            txtServerAddress = new TextBox();
            txtPort = new TextBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            txtResponse = new TextBox();
            SuspendLayout();
            // txtServerAddress
            txtServerAddress.Location = new Point(12, 12);
            txtServerAddress.Name = "txtServerAddress";
            txtServerAddress.Size = new Size(100, 20);
            txtServerAddress.TabIndex = 0;
            // txtPort
            txtPort.Location = new Point(118, 12);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(50, 20);
            txtPort.TabIndex = 1;
            // txtMessage
            txtMessage.Location = new Point(12, 38);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(156, 20);
            txtMessage.TabIndex = 2;
            // btnSend
            btnSend.Location = new Point(174, 36);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 23);
            btnSend.TabIndex = 3;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // txtResponse
            txtResponse.Location = new Point(12, 64);
            txtResponse.Multiline = true;
            txtResponse.Name = "txtResponse";
            txtResponse.ScrollBars = ScrollBars.Vertical;
            txtResponse.Size = new Size(237, 185);
            txtResponse.TabIndex = 4;
            // Form1
            ClientSize = new Size(261, 261);
            Controls.Add(txtResponse);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(txtPort);
            Controls.Add(txtServerAddress);
            Name = "Form1";
            Text = "TCP Client";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

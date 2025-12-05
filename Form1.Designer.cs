namespace ATA3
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
        private void InitializeComponent() {
            InputLbl = new Label();
            InputTxtBox = new TextBox();
            SubmitBtn = new Button();
            OutputLbl = new Label();
            OutputBox = new Label();
            CorrectLbl = new Label();
            ThanksMsg = new Label();
            YesBtn = new Button();
            NoBtn = new Button();
            SuspendLayout();
            // 
            // InputLbl
            // 
            InputLbl.AutoSize = true;
            InputLbl.Location = new Point(16, 7);
            InputLbl.Name = "InputLbl";
            InputLbl.Size = new Size(109, 15);
            InputLbl.TabIndex = 0;
            InputLbl.Text = "Enter review below:";
            // 
            // InputTxtBox
            // 
            InputTxtBox.Location = new Point(16, 25);
            InputTxtBox.Multiline = true;
            InputTxtBox.Name = "InputTxtBox";
            InputTxtBox.Size = new Size(359, 23);
            InputTxtBox.TabIndex = 1;
            // 
            // SubmitBtn
            // 
            SubmitBtn.Location = new Point(15, 54);
            SubmitBtn.Name = "SubmitBtn";
            SubmitBtn.Size = new Size(75, 23);
            SubmitBtn.TabIndex = 2;
            SubmitBtn.Text = "Submit";
            SubmitBtn.UseVisualStyleBackColor = true;
            SubmitBtn.Click += SubmitBtn_Click;
            // 
            // OutputLbl
            // 
            OutputLbl.AutoSize = true;
            OutputLbl.Location = new Point(16, 123);
            OutputLbl.Name = "OutputLbl";
            OutputLbl.Size = new Size(48, 15);
            OutputLbl.TabIndex = 4;
            OutputLbl.Text = "Output:";
            // 
            // OutputBox
            // 
            OutputBox.AutoSize = true;
            OutputBox.BorderStyle = BorderStyle.FixedSingle;
            OutputBox.Location = new Point(16, 138);
            OutputBox.Name = "OutputBox";
            OutputBox.Size = new Size(96, 17);
            OutputBox.TabIndex = 5;
            OutputBox.Text = "Nothing entered";
            // 
            // CorrectLbl
            // 
            CorrectLbl.AutoSize = true;
            CorrectLbl.Location = new Point(15, 213);
            CorrectLbl.Name = "CorrectLbl";
            CorrectLbl.Size = new Size(82, 15);
            CorrectLbl.TabIndex = 6;
            CorrectLbl.Text = "Is this correct?";
            CorrectLbl.Visible = false;
            // 
            // ThanksMsg
            // 
            ThanksMsg.AutoSize = true;
            ThanksMsg.Location = new Point(17, 258);
            ThanksMsg.Name = "ThanksMsg";
            ThanksMsg.Size = new Size(124, 15);
            ThanksMsg.TabIndex = 8;
            ThanksMsg.Text = "Thanks for your input!";
            ThanksMsg.Visible = false;
            // 
            // YesBtn
            // 
            YesBtn.Location = new Point(17, 232);
            YesBtn.Name = "YesBtn";
            YesBtn.Size = new Size(75, 23);
            YesBtn.TabIndex = 9;
            YesBtn.Text = "Yes";
            YesBtn.UseVisualStyleBackColor = true;
            YesBtn.Visible = false;
            YesBtn.Click += YesBtn_Click;
            // 
            // NoBtn
            // 
            NoBtn.Location = new Point(98, 232);
            NoBtn.Name = "NoBtn";
            NoBtn.Size = new Size(75, 23);
            NoBtn.TabIndex = 10;
            NoBtn.Text = "No";
            NoBtn.UseVisualStyleBackColor = true;
            NoBtn.Visible = false;
            NoBtn.Click += NoBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 450);
            Controls.Add(NoBtn);
            Controls.Add(YesBtn);
            Controls.Add(ThanksMsg);
            Controls.Add(CorrectLbl);
            Controls.Add(OutputBox);
            Controls.Add(OutputLbl);
            Controls.Add(SubmitBtn);
            Controls.Add(InputTxtBox);
            Controls.Add(InputLbl);
            Name = "Form1";
            Text = "Review Sentiment Analyser";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label InputLbl;
        private TextBox InputTxtBox;
        private Button SubmitBtn;
        private Label OutputLbl;
        private Label OutputBox;
        private Label CorrectLbl;
        private Label ThanksMsg;
        private Button YesBtn;
        private Button NoBtn;
    }
}

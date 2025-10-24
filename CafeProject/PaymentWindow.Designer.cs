namespace CafeProject
{
    partial class PaymentWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.valueTxt = new System.Windows.Forms.Label();
            this.discountTxt = new System.Windows.Forms.Label();
            this.finalValueTxt = new System.Windows.Forms.Label();
            this.stampCheckBtn = new System.Windows.Forms.Button();
            this.registerBtn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.stampUseBtn = new System.Windows.Forms.Button();
            this.cardCheckBtn = new System.Windows.Forms.RadioButton();
            this.cashCheckBtn = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.memberBtn = new System.Windows.Forms.Button();
            this.memberNoBtn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.phoneBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // valueTxt
            // 
            this.valueTxt.AutoSize = true;
            this.valueTxt.Font = new System.Drawing.Font("굴림", 15F);
            this.valueTxt.Location = new System.Drawing.Point(15, 31);
            this.valueTxt.Name = "valueTxt";
            this.valueTxt.Size = new System.Drawing.Size(144, 25);
            this.valueTxt.TabIndex = 1;
            this.valueTxt.Text = "결제 금액 : ";
            // 
            // discountTxt
            // 
            this.discountTxt.AutoSize = true;
            this.discountTxt.Font = new System.Drawing.Font("굴림", 15F);
            this.discountTxt.Location = new System.Drawing.Point(15, 88);
            this.discountTxt.Name = "discountTxt";
            this.discountTxt.Size = new System.Drawing.Size(136, 25);
            this.discountTxt.TabIndex = 2;
            this.discountTxt.Text = "할인 금액 :";
            // 
            // finalValueTxt
            // 
            this.finalValueTxt.AutoSize = true;
            this.finalValueTxt.Font = new System.Drawing.Font("굴림", 15F);
            this.finalValueTxt.Location = new System.Drawing.Point(15, 144);
            this.finalValueTxt.Name = "finalValueTxt";
            this.finalValueTxt.Size = new System.Drawing.Size(194, 25);
            this.finalValueTxt.TabIndex = 3;
            this.finalValueTxt.Text = "최종 결제 금액 :";
            // 
            // stampCheckBtn
            // 
            this.stampCheckBtn.Font = new System.Drawing.Font("굴림", 12F);
            this.stampCheckBtn.Location = new System.Drawing.Point(154, 195);
            this.stampCheckBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.stampCheckBtn.Name = "stampCheckBtn";
            this.stampCheckBtn.Size = new System.Drawing.Size(130, 50);
            this.stampCheckBtn.TabIndex = 6;
            this.stampCheckBtn.Text = "스탬프 조회";
            this.stampCheckBtn.UseVisualStyleBackColor = true;
            this.stampCheckBtn.Click += new System.EventHandler(this.stampCheckBtn_Click);
            // 
            // registerBtn
            // 
            this.registerBtn.Font = new System.Drawing.Font("굴림", 12F);
            this.registerBtn.Location = new System.Drawing.Point(14, 195);
            this.registerBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.registerBtn.Name = "registerBtn";
            this.registerBtn.Size = new System.Drawing.Size(130, 50);
            this.registerBtn.TabIndex = 7;
            this.registerBtn.Text = "회원 가입";
            this.registerBtn.UseVisualStyleBackColor = true;
            this.registerBtn.Click += new System.EventHandler(this.registerBtn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("굴림", 13F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label4.Location = new System.Drawing.Point(14, 656);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(429, 22);
            this.label4.TabIndex = 9;
            this.label4.Text = "※ 회원은 최대 5000원까지 할인 가능 !!!\r\n";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 13F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(14, 614);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(394, 22);
            this.label1.TabIndex = 10;
            this.label1.Text = "※ 스탬프 적립은 2000원 결제 당 1개\r\n";
            // 
            // stampUseBtn
            // 
            this.stampUseBtn.Font = new System.Drawing.Font("굴림", 12F);
            this.stampUseBtn.Location = new System.Drawing.Point(295, 195);
            this.stampUseBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.stampUseBtn.Name = "stampUseBtn";
            this.stampUseBtn.Size = new System.Drawing.Size(130, 50);
            this.stampUseBtn.TabIndex = 8;
            this.stampUseBtn.Text = "스탬프 사용";
            this.stampUseBtn.UseVisualStyleBackColor = true;
            this.stampUseBtn.Click += new System.EventHandler(this.stampUseBtn_Click);
            // 
            // cardCheckBtn
            // 
            this.cardCheckBtn.AutoSize = true;
            this.cardCheckBtn.Checked = true;
            this.cardCheckBtn.Font = new System.Drawing.Font("굴림", 12F);
            this.cardCheckBtn.Location = new System.Drawing.Point(346, 309);
            this.cardCheckBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cardCheckBtn.Name = "cardCheckBtn";
            this.cardCheckBtn.Size = new System.Drawing.Size(70, 24);
            this.cardCheckBtn.TabIndex = 18;
            this.cardCheckBtn.TabStop = true;
            this.cardCheckBtn.Text = "카드";
            this.cardCheckBtn.UseVisualStyleBackColor = true;
            this.cardCheckBtn.CheckedChanged += new System.EventHandler(this.cardCheckBtn_CheckedChanged);
            // 
            // cashCheckBtn
            // 
            this.cashCheckBtn.AutoSize = true;
            this.cashCheckBtn.Font = new System.Drawing.Font("굴림", 12F);
            this.cashCheckBtn.Location = new System.Drawing.Point(261, 309);
            this.cashCheckBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cashCheckBtn.Name = "cashCheckBtn";
            this.cashCheckBtn.Size = new System.Drawing.Size(70, 24);
            this.cashCheckBtn.TabIndex = 17;
            this.cashCheckBtn.Text = "현금";
            this.cashCheckBtn.UseVisualStyleBackColor = true;
            this.cashCheckBtn.CheckedChanged += new System.EventHandler(this.cashCheckBtn_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("굴림", 12F);
            this.label3.ForeColor = System.Drawing.Color.LightSeaGreen;
            this.label3.Location = new System.Drawing.Point(274, 270);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 20);
            this.label3.TabIndex = 16;
            this.label3.Text = "<결제 방식>";
            // 
            // memberBtn
            // 
            this.memberBtn.Font = new System.Drawing.Font("굴림", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.memberBtn.Location = new System.Drawing.Point(54, 491);
            this.memberBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.memberBtn.Name = "memberBtn";
            this.memberBtn.Size = new System.Drawing.Size(330, 94);
            this.memberBtn.TabIndex = 15;
            this.memberBtn.Text = "회원 결제";
            this.memberBtn.UseVisualStyleBackColor = true;
            this.memberBtn.Click += new System.EventHandler(this.memberBtn_Click);
            // 
            // memberNoBtn
            // 
            this.memberNoBtn.Font = new System.Drawing.Font("굴림", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.memberNoBtn.Location = new System.Drawing.Point(54, 372);
            this.memberNoBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.memberNoBtn.Name = "memberNoBtn";
            this.memberNoBtn.Size = new System.Drawing.Size(330, 94);
            this.memberNoBtn.TabIndex = 14;
            this.memberNoBtn.Text = "비회원 결제";
            this.memberNoBtn.UseVisualStyleBackColor = true;
            this.memberNoBtn.Click += new System.EventHandler(this.memberNoBtn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("굴림", 12F);
            this.label2.ForeColor = System.Drawing.Color.LightSeaGreen;
            this.label2.Location = new System.Drawing.Point(37, 270);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(211, 20);
            this.label2.TabIndex = 13;
            this.label2.Text = "<스탬프 적립할 계정>";
            // 
            // phoneBox
            // 
            this.phoneBox.Font = new System.Drawing.Font("굴림", 12F);
            this.phoneBox.Location = new System.Drawing.Point(104, 304);
            this.phoneBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.phoneBox.Name = "phoneBox";
            this.phoneBox.Size = new System.Drawing.Size(137, 30);
            this.phoneBox.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("굴림", 12F);
            this.label5.Location = new System.Drawing.Point(16, 311);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 20);
            this.label5.TabIndex = 11;
            this.label5.Text = "전화번호";
            // 
            // PaymentWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(439, 701);
            this.Controls.Add(this.cardCheckBtn);
            this.Controls.Add(this.cashCheckBtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.memberBtn);
            this.Controls.Add(this.memberNoBtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.phoneBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.stampUseBtn);
            this.Controls.Add(this.registerBtn);
            this.Controls.Add(this.stampCheckBtn);
            this.Controls.Add(this.finalValueTxt);
            this.Controls.Add(this.discountTxt);
            this.Controls.Add(this.valueTxt);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "PaymentWindow";
            this.Text = "최종 결제";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label valueTxt;
        private System.Windows.Forms.Label discountTxt;
        private System.Windows.Forms.Label finalValueTxt;
        private System.Windows.Forms.Button stampCheckBtn;
        private System.Windows.Forms.Button registerBtn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button stampUseBtn;
        private System.Windows.Forms.RadioButton cardCheckBtn;
        private System.Windows.Forms.RadioButton cashCheckBtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button memberBtn;
        private System.Windows.Forms.Button memberNoBtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox phoneBox;
        private System.Windows.Forms.Label label5;
    }
}
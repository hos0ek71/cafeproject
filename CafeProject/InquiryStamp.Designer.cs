namespace CafeProject
{
    partial class InquiryStamp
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.btn_check = new System.Windows.Forms.Button();
            this.btnJ_calcel = new System.Windows.Forms.Button();
            this.btn_AddStamp = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 12F);
            this.label1.Location = new System.Drawing.Point(38, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "휴대폰번호를 입력해주세요";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("굴림", 12F);
            this.txtPhone.Location = new System.Drawing.Point(41, 55);
            this.txtPhone.Multiline = true;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(201, 22);
            this.txtPhone.TabIndex = 4;
            this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_check
            // 
            this.btn_check.Font = new System.Drawing.Font("굴림", 12F);
            this.btn_check.Location = new System.Drawing.Point(41, 93);
            this.btn_check.Name = "btn_check";
            this.btn_check.Size = new System.Drawing.Size(85, 30);
            this.btn_check.TabIndex = 5;
            this.btn_check.Text = "확인";
            this.btn_check.UseVisualStyleBackColor = true;
            this.btn_check.Click += new System.EventHandler(this.btn_check_Click);
            // 
            // btnJ_calcel
            // 
            this.btnJ_calcel.Font = new System.Drawing.Font("굴림", 12F);
            this.btnJ_calcel.Location = new System.Drawing.Point(147, 93);
            this.btnJ_calcel.Name = "btnJ_calcel";
            this.btnJ_calcel.Size = new System.Drawing.Size(85, 30);
            this.btnJ_calcel.TabIndex = 6;
            this.btnJ_calcel.Text = "취소";
            this.btnJ_calcel.UseVisualStyleBackColor = true;
            this.btnJ_calcel.Click += new System.EventHandler(this.btnJ_calcel_Click);
            // 
            // btn_AddStamp
            // 
            this.btn_AddStamp.Location = new System.Drawing.Point(90, 129);
            this.btn_AddStamp.Name = "btn_AddStamp";
            this.btn_AddStamp.Size = new System.Drawing.Size(101, 23);
            this.btn_AddStamp.TabIndex = 7;
            this.btn_AddStamp.Text = "임시 50개 적립";
            this.btn_AddStamp.UseVisualStyleBackColor = true;
            this.btn_AddStamp.Click += new System.EventHandler(this.btn_AddStamp_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 161);
            this.Controls.Add(this.btn_AddStamp);
            this.Controls.Add(this.btnJ_calcel);
            this.Controls.Add(this.btn_check);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.label1);
            this.Name = "Form4";
            this.Text = "스탬프 조회";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Button btn_check;
        private System.Windows.Forms.Button btnJ_calcel;
        private System.Windows.Forms.Button btn_AddStamp;
    }
}
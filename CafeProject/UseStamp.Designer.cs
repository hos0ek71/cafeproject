namespace CafeProject
{
    partial class UseStamp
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
            this.phoneBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.stampCnt = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.okBtn = new System.Windows.Forms.Button();
            this.ccBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.stampCnt)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 12F);
            this.label1.Location = new System.Drawing.Point(17, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "전화번호";
            // 
            // phoneBox
            // 
            this.phoneBox.Font = new System.Drawing.Font("굴림", 12F);
            this.phoneBox.Location = new System.Drawing.Point(98, 32);
            this.phoneBox.Name = "phoneBox";
            this.phoneBox.Size = new System.Drawing.Size(168, 26);
            this.phoneBox.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("굴림", 12F);
            this.label2.Location = new System.Drawing.Point(17, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "사용할 스탬프 :";
            // 
            // stampCnt
            // 
            this.stampCnt.Font = new System.Drawing.Font("굴림", 12F);
            this.stampCnt.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.stampCnt.Location = new System.Drawing.Point(137, 69);
            this.stampCnt.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.stampCnt.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.stampCnt.Name = "stampCnt";
            this.stampCnt.Size = new System.Drawing.Size(45, 26);
            this.stampCnt.TabIndex = 3;
            this.stampCnt.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("굴림", 12F);
            this.label3.Location = new System.Drawing.Point(185, 74);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "개";
            // 
            // okBtn
            // 
            this.okBtn.Font = new System.Drawing.Font("굴림", 12F);
            this.okBtn.Location = new System.Drawing.Point(30, 110);
            this.okBtn.Name = "okBtn";
            this.okBtn.Size = new System.Drawing.Size(95, 35);
            this.okBtn.TabIndex = 5;
            this.okBtn.Text = "확인";
            this.okBtn.UseVisualStyleBackColor = true;
            this.okBtn.Click += new System.EventHandler(this.okBtn_Click);
            // 
            // ccBtn
            // 
            this.ccBtn.Font = new System.Drawing.Font("굴림", 12F);
            this.ccBtn.Location = new System.Drawing.Point(155, 110);
            this.ccBtn.Name = "ccBtn";
            this.ccBtn.Size = new System.Drawing.Size(95, 35);
            this.ccBtn.TabIndex = 6;
            this.ccBtn.Text = "취소";
            this.ccBtn.UseVisualStyleBackColor = true;
            this.ccBtn.Click += new System.EventHandler(this.ccBtn_Click);
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 161);
            this.Controls.Add(this.ccBtn);
            this.Controls.Add(this.okBtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.stampCnt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.phoneBox);
            this.Controls.Add(this.label1);
            this.Name = "Form5";
            this.Text = "스탬프 사용";
            ((System.ComponentModel.ISupportInitialize)(this.stampCnt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox phoneBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown stampCnt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button okBtn;
        private System.Windows.Forms.Button ccBtn;
    }
}
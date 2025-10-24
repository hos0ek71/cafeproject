namespace CafeProject
{
    partial class ChoiceProduct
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
            this.cntField = new System.Windows.Forms.NumericUpDown();
            this.menuName = new System.Windows.Forms.Label();
            this.goCartBtn = new System.Windows.Forms.Button();
            this.cancelBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.cntField)).BeginInit();
            this.SuspendLayout();
            // 
            // cntField
            // 
            this.cntField.Font = new System.Drawing.Font("굴림", 15F);
            this.cntField.Location = new System.Drawing.Point(171, 84);
            this.cntField.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cntField.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.cntField.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.cntField.Name = "cntField";
            this.cntField.Size = new System.Drawing.Size(51, 36);
            this.cntField.TabIndex = 0;
            this.cntField.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // menuName
            // 
            this.menuName.AutoSize = true;
            this.menuName.Font = new System.Drawing.Font("굴림", 15F);
            this.menuName.Location = new System.Drawing.Point(120, 31);
            this.menuName.Name = "menuName";
            this.menuName.Size = new System.Drawing.Size(75, 25);
            this.menuName.TabIndex = 1;
            this.menuName.Text = "Name";
            // 
            // goCartBtn
            // 
            this.goCartBtn.Font = new System.Drawing.Font("굴림", 13F);
            this.goCartBtn.Location = new System.Drawing.Point(171, 156);
            this.goCartBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.goCartBtn.Name = "goCartBtn";
            this.goCartBtn.Size = new System.Drawing.Size(143, 62);
            this.goCartBtn.TabIndex = 2;
            this.goCartBtn.Text = "장바구니에 넣기\r\n";
            this.goCartBtn.UseVisualStyleBackColor = true;
            this.goCartBtn.Click += new System.EventHandler(this.goCartBtn_Click);
            // 
            // cancelBtn
            // 
            this.cancelBtn.Font = new System.Drawing.Font("굴림", 13F);
            this.cancelBtn.Location = new System.Drawing.Point(11, 156);
            this.cancelBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(143, 62);
            this.cancelBtn.TabIndex = 3;
            this.cancelBtn.Text = "취소하기";
            this.cancelBtn.UseVisualStyleBackColor = true;
            this.cancelBtn.Click += new System.EventHandler(this.cancelBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 15F);
            this.label1.Location = new System.Drawing.Point(23, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "구매할 개수 :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("굴림", 15F);
            this.label2.Location = new System.Drawing.Point(229, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "개";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("굴림", 15F);
            this.label3.Location = new System.Drawing.Point(23, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "상품명 : ";
            // 
            // ChoiceProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(325, 232);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cancelBtn);
            this.Controls.Add(this.goCartBtn);
            this.Controls.Add(this.menuName);
            this.Controls.Add(this.cntField);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ChoiceProduct";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.cntField)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown cntField;
        private System.Windows.Forms.Label menuName;
        private System.Windows.Forms.Button goCartBtn;
        private System.Windows.Forms.Button cancelBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}
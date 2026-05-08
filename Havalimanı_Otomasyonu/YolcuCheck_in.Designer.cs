namespace Havalimanı_Otomasyonu
{
    partial class YolcuCheck_in
    {
        /// <summary> 
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YolcuCheck_in));
            this.label2 = new System.Windows.Forms.Label();
            this.TxtUcusNo = new System.Windows.Forms.TextBox();
            this.TxtTC = new System.Windows.Forms.TextBox();
            this.BtnCheck = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(194, 244);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "TC:";
            // 
            // TxtUcusNo
            // 
            this.TxtUcusNo.Location = new System.Drawing.Point(244, 194);
            this.TxtUcusNo.Name = "TxtUcusNo";
            this.TxtUcusNo.Size = new System.Drawing.Size(216, 36);
            this.TxtUcusNo.TabIndex = 2;
            // 
            // TxtTC
            // 
            this.TxtTC.Location = new System.Drawing.Point(244, 236);
            this.TxtTC.Name = "TxtTC";
            this.TxtTC.Size = new System.Drawing.Size(216, 36);
            this.TxtTC.TabIndex = 3;
            // 
            // BtnCheck
            // 
            this.BtnCheck.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.BtnCheck.Location = new System.Drawing.Point(244, 278);
            this.BtnCheck.Name = "BtnCheck";
            this.BtnCheck.Size = new System.Drawing.Size(216, 43);
            this.BtnCheck.TabIndex = 4;
            this.BtnCheck.Text = "Check-in Yap";
            this.BtnCheck.UseVisualStyleBackColor = false;
            this.BtnCheck.Click += new System.EventHandler(this.BtnCheck_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Segoe Script", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(122, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(347, 55);
            this.label3.TabIndex = 5;
            this.label3.Text = "Check-in İşlemleri";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(141, 202);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 28);
            this.label4.TabIndex = 6;
            this.label4.Text = "Ucuş No:";
            // 
            // YolcuCheck_in
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.BtnCheck);
            this.Controls.Add(this.TxtTC);
            this.Controls.Add(this.TxtUcusNo);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("Corbel", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "YolcuCheck_in";
            this.Size = new System.Drawing.Size(604, 555);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TxtUcusNo;
        private System.Windows.Forms.TextBox TxtTC;
        private System.Windows.Forms.Button BtnCheck;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

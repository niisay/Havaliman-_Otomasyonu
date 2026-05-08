namespace Havalimanı_Otomasyonu
{
    partial class YolcuAnaSayfa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YolcuAnaSayfa));
            this.label5 = new System.Windows.Forms.Label();
            this.MskGidisTarihi = new System.Windows.Forms.MaskedTextBox();
            this.CmbNereye = new System.Windows.Forms.ComboBox();
            this.CmbNerden = new System.Windows.Forms.ComboBox();
            this.BtnUcusAra = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("Segoe Script", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(200, 92);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(204, 55);
            this.label5.TabIndex = 5;
            this.label5.Text = "Ana Sayfa";
            // 
            // MskGidisTarihi
            // 
            this.MskGidisTarihi.Location = new System.Drawing.Point(266, 279);
            this.MskGidisTarihi.Mask = "00/00/0000";
            this.MskGidisTarihi.Name = "MskGidisTarihi";
            this.MskGidisTarihi.Size = new System.Drawing.Size(197, 36);
            this.MskGidisTarihi.TabIndex = 22;
            this.MskGidisTarihi.ValidatingType = typeof(System.DateTime);
            // 
            // CmbNereye
            // 
            this.CmbNereye.FormattingEnabled = true;
            this.CmbNereye.Location = new System.Drawing.Point(266, 237);
            this.CmbNereye.Name = "CmbNereye";
            this.CmbNereye.Size = new System.Drawing.Size(197, 36);
            this.CmbNereye.TabIndex = 21;
            // 
            // CmbNerden
            // 
            this.CmbNerden.FormattingEnabled = true;
            this.CmbNerden.Location = new System.Drawing.Point(266, 195);
            this.CmbNerden.Name = "CmbNerden";
            this.CmbNerden.Size = new System.Drawing.Size(197, 36);
            this.CmbNerden.TabIndex = 17;
            // 
            // BtnUcusAra
            // 
            this.BtnUcusAra.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.BtnUcusAra.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BtnUcusAra.Location = new System.Drawing.Point(266, 321);
            this.BtnUcusAra.Name = "BtnUcusAra";
            this.BtnUcusAra.Size = new System.Drawing.Size(197, 39);
            this.BtnUcusAra.TabIndex = 20;
            this.BtnUcusAra.Text = "Uçuş Ara";
            this.BtnUcusAra.UseVisualStyleBackColor = false;
            this.BtnUcusAra.Click += new System.EventHandler(this.BtnUcusAra_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(141, 287);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 28);
            this.label6.TabIndex = 19;
            this.label6.Text = "Gidiş Tarihi:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(174, 245);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 28);
            this.label7.TabIndex = 18;
            this.label7.Text = "Nereye:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(161, 203);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(99, 28);
            this.label8.TabIndex = 16;
            this.label8.Text = "Nereden:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(59, 142);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 28);
            this.label1.TabIndex = 23;
            this.label1.Visible = false;
            // 
            // YolcuAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.MskGidisTarihi);
            this.Controls.Add(this.CmbNereye);
            this.Controls.Add(this.CmbNerden);
            this.Controls.Add(this.BtnUcusAra);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label5);
            this.Font = new System.Drawing.Font("Corbel", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "YolcuAnaSayfa";
            this.Size = new System.Drawing.Size(604, 555);
            this.Load += new System.EventHandler(this.YolcuAnaSayfa_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.MaskedTextBox MskGidisTarihi;
        private System.Windows.Forms.ComboBox CmbNereye;
        private System.Windows.Forms.ComboBox CmbNerden;
        private System.Windows.Forms.Button BtnUcusAra;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
    }
}

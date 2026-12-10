using MaterialSkin.Controls;

namespace Sinema_Paneli
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnSec = new MaterialButton();
            btnSil = new MaterialButton();
            lblDurum = new MaterialLabel();
            lblBilgi = new MaterialLabel();
            SuspendLayout();
            // 
            // btnSec
            // 
            btnSec.AutoSize = false;
            btnSec.Depth = 0;
            btnSec.Location = new Point(590, 82);
            btnSec.Margin = new Padding(4, 6, 4, 6);
            btnSec.MouseState = MaterialSkin.MouseState.HOVER;
            btnSec.Name = "btnSec";
            btnSec.Size = new Size(185, 48);
            btnSec.TabIndex = 0;
            btnSec.Text = "BİLET ONAYLA";
            btnSec.Type = MaterialButton.MaterialButtonType.Contained;
            btnSec.UseAccentColor = false;
            btnSec.UseVisualStyleBackColor = true;
            btnSec.Click += btnSec_Click;
            // 
            // btnSil
            // 
            btnSil.AutoSize = false;
            btnSil.Depth = 0;
            btnSil.Location = new Point(590, 144);
            btnSil.Margin = new Padding(4, 6, 4, 6);
            btnSil.MouseState = MaterialSkin.MouseState.HOVER;
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(185, 48);
            btnSil.TabIndex = 1;
            btnSil.Text = "BİLET İPTAL ET";
            btnSil.Type = MaterialButton.MaterialButtonType.Outlined;
            btnSil.UseAccentColor = false;
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Depth = 0;
            lblDurum.FontType = MaterialSkin.MaterialSkinManager.fontType.Body1;
            lblDurum.Location = new Point(590, 215);
            lblDurum.MouseState = MaterialSkin.MouseState.HOVER;
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(180, 19);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "Boş: 50 | Seçili: 0 | Dolu: 0";
            // 
            // lblBilgi
            // 
            lblBilgi.AutoSize = false;
            lblBilgi.Depth = 0;
            lblBilgi.FontType = MaterialSkin.MaterialSkinManager.fontType.Caption;
            lblBilgi.Location = new Point(590, 250);
            lblBilgi.MouseState = MaterialSkin.MouseState.HOVER;
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(210, 90);
            lblBilgi.TabIndex = 3;
            lblBilgi.Text = "Beyaz: Boş koltuk\r\nYeşil: Seçili (onay bekleyen)\r\nKırmızı: Satılmış\r\nTuruncu: İptal için seçili";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 380);
            Controls.Add(lblBilgi);
            Controls.Add(lblDurum);
            Controls.Add(btnSil);
            Controls.Add(btnSec);
            MaximizeBox = false;
            Name = "Form1";
            Sizable = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sinema Bilet Otomasyonu";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private MaterialButton btnSec;
        private MaterialButton btnSil;
        private MaterialLabel lblDurum;
        private MaterialLabel lblBilgi;
    }
}

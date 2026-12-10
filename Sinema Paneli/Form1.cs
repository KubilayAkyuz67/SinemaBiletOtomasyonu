using MaterialSkin;
using MaterialSkin.Controls;

namespace Sinema_Paneli
{
    public partial class Form1 : MaterialForm
    {
        private readonly List<Button> koltuklar = new List<Button>();

        public Form1()
        {
            InitializeComponent();

            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Indigo700,
                Primary.Indigo900,
                Primary.Indigo500,
                Accent.LightBlue200,
                TextShade.WHITE
            );
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            char[] satirlar = { 'A', 'B', 'C', 'D', 'E' };
            for (int d = 0; d < 5; d++)
            {
                for (int y = 1; y <= 10; y++)
                {
                    Button btnKoltuk = new Button();
                    btnKoltuk.Text = satirlar[d] + y.ToString();
                    btnKoltuk.Width = 50;
                    btnKoltuk.Height = 50;
                    btnKoltuk.Left = ((y - 1) * 55) + 20;
                    btnKoltuk.Top = (d * 55) + 82;
                    btnKoltuk.FlatStyle = FlatStyle.Flat;
                    btnKoltuk.FlatAppearance.BorderColor = Color.Silver;
                    btnKoltuk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    btnKoltuk.BackColor = Color.White;
                    btnKoltuk.Click += Koltuk_Tiklandi;

                    koltuklar.Add(btnKoltuk);
                    this.Controls.Add(btnKoltuk);
                }
            }

            DurumGuncelle();
        }

        private void Koltuk_Tiklandi(object? sender, EventArgs e)
        {
            if (sender is not Button basilanKoltuk) return;

            if (basilanKoltuk.BackColor == Color.White)
                basilanKoltuk.BackColor = Color.SeaGreen;
            else if (basilanKoltuk.BackColor == Color.SeaGreen)
                basilanKoltuk.BackColor = Color.White;
            else if (basilanKoltuk.BackColor == Color.Crimson)
                basilanKoltuk.BackColor = Color.DarkOrange;
            else if (basilanKoltuk.BackColor == Color.DarkOrange)
                basilanKoltuk.BackColor = Color.Crimson;

            DurumGuncelle();
        }

        private void btnSec_Click(object sender, EventArgs e)
        {
            int onaylanan = 0;
            foreach (Button b in koltuklar)
            {
                if (b.BackColor == Color.SeaGreen)
                {
                    b.BackColor = Color.Crimson;
                    onaylanan++;
                }
            }

            DurumGuncelle();

            if (onaylanan > 0)
                MessageBox.Show($"{onaylanan} adet bilet başarıyla onaylandı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Lütfen önce boş (beyaz) koltuk seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int iptal = 0;
            foreach (Button b in koltuklar)
            {
                if (b.BackColor == Color.DarkOrange)
                {
                    b.BackColor = Color.White;
                    iptal++;
                }
            }

            DurumGuncelle();

            if (iptal == 0)
                MessageBox.Show("İptal etmek için önce dolu (kırmızı) bir koltuğa tıklayınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void DurumGuncelle()
        {
            int bos = 0, secili = 0, dolu = 0;
            foreach (Button b in koltuklar)
            {
                if (b.BackColor == Color.SeaGreen) secili++;
                else if (b.BackColor == Color.Crimson || b.BackColor == Color.DarkOrange) dolu++;
                else bos++;
            }

            lblDurum.Text = $"Boş: {bos}  |  Seçili: {secili}  |  Dolu: {dolu}";
        }
    }
}

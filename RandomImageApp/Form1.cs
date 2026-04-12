using System;
using System.Drawing;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RandomImageApp
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient httpClient = new HttpClient();
        private PictureBox pictureBox;
        private Button btnGetImage;
        private Label lblAuthor;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Случайные картинки";
            this.Size = new Size(700, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245);

            lblAuthor = new Label
            {
                Text = "Кофтоногов Вадим",
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Gray
            };

            pictureBox = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 430,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnGetImage = new Button
            {
                Text = "Получить случайную картинку",
                Dock = DockStyle.Bottom,
                Height = 50,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGetImage.FlatAppearance.BorderSize = 0;
            btnGetImage.Click += BtnGetImage_Click;

            this.Controls.Add(pictureBox);
            this.Controls.Add(lblAuthor);
            this.Controls.Add(btnGetImage);
        }

        private async void BtnGetImage_Click(object sender, EventArgs e)
        {
            btnGetImage.Enabled = false;
            btnGetImage.Text = "Загрузка...";
            pictureBox.Image = null;

            try
            {
                // Получаем случайный URL картинки через dog.ceo API
                string apiResponse = await httpClient.GetStringAsync("https://dog.ceo/api/breeds/image/random");
                using var json = JsonDocument.Parse(apiResponse);
                string imageUrl = json.RootElement.GetProperty("message").GetString()!;

                // Загружаем саму картинку
                byte[] imageData = await httpClient.GetByteArrayAsync(imageUrl);
                using var ms = new System.IO.MemoryStream(imageData);
                pictureBox.Image = Image.FromStream(ms);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGetImage.Enabled = true;
                btnGetImage.Text = "Получить случайную картинку";
            }
        }
    }
}

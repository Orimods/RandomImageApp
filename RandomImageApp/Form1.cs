using System;
using System.Drawing;
using System.IO;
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
        private Button btnDownload;
        private Label lblAuthor;
        private Label lblImageInfo;
        private ComboBox cmbBreed;
        private Panel topPanel;
        private Panel bottomPanel;

        private byte[]? currentImageData;
        private string currentImageUrl = "";

        // Список пород — аналог выбора "размера" из v1, но теперь это фильтр по категории
        private readonly string[] breedEndpoints = {
            "https://dog.ceo/api/breeds/image/random",       // Любая порода
            "https://dog.ceo/api/breed/husky/images/random", // Хаски
            "https://dog.ceo/api/breed/labrador/images/random", // Лабрадор
            "https://dog.ceo/api/breed/poodle/images/random",   // Пудель
            "https://dog.ceo/api/breed/beagle/images/random",   // Бигль
        };

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Случайные картинки v2.0";
            this.Size = new Size(750, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245);

            // Верхняя панель
            topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(44, 62, 80),
                Padding = new Padding(10, 5, 10, 5)
            };

            lblAuthor = new Label
            {
                Text = "Кофтоногов Вадим |  Случайные картинки v2.0",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White
            };
            topPanel.Controls.Add(lblAuthor);

            // PictureBox
            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };

            // Нижняя панель
            bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 110,
                BackColor = Color.FromArgb(236, 240, 241),
                Padding = new Padding(15, 10, 15, 10)
            };

            lblImageInfo = new Label
            {
                Text = "Нажмите кнопку, чтобы загрузить случайную картинку",
                Dock = DockStyle.Top,
                Height = 25,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            var controlsPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55
            };

            // Выбор категории (вместо размера — выбор породы)
            var lblBreed = new Label
            {
                Text = "Порода:",
                Location = new Point(0, 15),
                Size = new Size(60, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10)
            };

            cmbBreed = new ComboBox
            {
                Location = new Point(65, 13),
                Size = new Size(140, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbBreed.Items.AddRange(new object[] {
                "Любая", "Хаски", "Лабрадор", "Пудель", "Бигль"
            });
            cmbBreed.SelectedIndex = 0;

            btnGetImage = new Button
            {
                Text = "▶  Случайная картинка",
                Location = new Point(220, 8),
                Size = new Size(210, 40),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGetImage.FlatAppearance.BorderSize = 0;
            btnGetImage.Click += BtnGetImage_Click;

            btnDownload = new Button
            {
                Text = "⬇  Скачать картинку",
                Location = new Point(440, 8),
                Size = new Size(190, 40),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnDownload.FlatAppearance.BorderSize = 0;
            btnDownload.Click += BtnDownload_Click;

            controlsPanel.Controls.Add(lblBreed);
            controlsPanel.Controls.Add(cmbBreed);
            controlsPanel.Controls.Add(btnGetImage);
            controlsPanel.Controls.Add(btnDownload);

            bottomPanel.Controls.Add(controlsPanel);
            bottomPanel.Controls.Add(lblImageInfo);

            this.Controls.Add(pictureBox);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(topPanel);
        }

        private async void BtnGetImage_Click(object sender, EventArgs e)
        {
            btnGetImage.Enabled = false;
            btnDownload.Enabled = false;
            btnGetImage.Text = "⏳  Загрузка...";
            pictureBox.Image = null;
            currentImageData = null;
            lblImageInfo.Text = "Загрузка изображения...";

            try
            {
                string endpoint = breedEndpoints[cmbBreed.SelectedIndex];

                // Получаем URL картинки через API
                string apiResponse = await httpClient.GetStringAsync(endpoint);
                using var json = JsonDocument.Parse(apiResponse);
                currentImageUrl = json.RootElement.GetProperty("message").GetString()!;

                // Загружаем картинку
                byte[] data = await httpClient.GetByteArrayAsync(currentImageUrl);
                currentImageData = data;

                using var ms = new MemoryStream(data);
                var img = Image.FromStream(ms);
                pictureBox.Image = img;

                string breedName = cmbBreed.Text;
                lblImageInfo.Text = $"Порода: {breedName}  |  Размер файла: {data.Length / 1024} КБ  |  Источник: dog.ceo";
                btnDownload.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки изображения:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblImageInfo.Text = "Ошибка загрузки. Попробуйте снова.";
            }
            finally
            {
                btnGetImage.Enabled = true;
                btnGetImage.Text = "▶  Случайная картинка";
            }
        }

        private void BtnDownload_Click(object sender, EventArgs e)
        {
            if (currentImageData == null) return;

            string fileName = Path.GetFileName(new Uri(currentImageUrl).LocalPath);

            using var saveDialog = new SaveFileDialog
            {
                Title = "Сохранить картинку",
                FileName = fileName,
                Filter = "JPEG изображение (*.jpg)|*.jpg|PNG изображение (*.png)|*.png",
                DefaultExt = "jpg"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllBytes(saveDialog.FileName, currentImageData);
                    MessageBox.Show($"Картинка успешно сохранена!\n{saveDialog.FileName}",
                        "Сохранено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения:\n" + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

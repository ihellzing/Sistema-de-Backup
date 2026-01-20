using System;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace BackupSystem
{
    public partial class MainForm : Form
    {
        private Settings _settings;
        private BackupService _backupService;
        private System.Windows.Forms.Timer _backupTimer;
        private System.Windows.Forms.Timer _statusTimer;

        private TextBox txtIntervalSeconds;
        private TextBox txtSourceDirectory;
        private TextBox txtDestinationDirectory;
        private Button btnBrowseSource;
        private Button btnBrowseDestination;
        private Button btnSaveSettings;
        private Button btnStartBackup;
        private Button btnStopBackup;
        private Label lblStatus;
        private Label lblLastBackup;
        private DateTime? _lastBackupTime;
        private int _elapsedSeconds = 0;

        public MainForm()
        {
            InitializeComponent();
            LoadSettings();
            InitializeBackupService();
        }

        private void InitializeComponent()
        {
            this.Text = "Sistema de Backup";
            this.Size = new System.Drawing.Size(700, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Label e TextBox para Intervalo
            Label lblInterval = new Label
            {
                Text = "Intervalo do Backup (segundos):",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(200, 20),
                AutoSize = true
            };
            this.Controls.Add(lblInterval);

            txtIntervalSeconds = new TextBox
            {
                Location = new System.Drawing.Point(20, 45),
                Size = new System.Drawing.Size(200, 25),
                Text = "3600"
            };
            this.Controls.Add(txtIntervalSeconds);

            // Label e TextBox para Diretório Fonte
            Label lblSource = new Label
            {
                Text = "Diretório a ser zipado:",
                Location = new System.Drawing.Point(20, 85),
                Size = new System.Drawing.Size(200, 20),
                AutoSize = true
            };
            this.Controls.Add(lblSource);

            txtSourceDirectory = new TextBox
            {
                Location = new System.Drawing.Point(20, 110),
                Size = new System.Drawing.Size(500, 25)
            };
            this.Controls.Add(txtSourceDirectory);

            btnBrowseSource = new Button
            {
                Text = "Procurar...",
                Location = new System.Drawing.Point(530, 108),
                Size = new System.Drawing.Size(100, 30)
            };
            btnBrowseSource.Click += BtnBrowseSource_Click;
            this.Controls.Add(btnBrowseSource);

            // Label e TextBox para Diretório Destino
            Label lblDestination = new Label
            {
                Text = "Diretório de destino do backup:",
                Location = new System.Drawing.Point(20, 150),
                Size = new System.Drawing.Size(200, 20),
                AutoSize = true
            };
            this.Controls.Add(lblDestination);

            txtDestinationDirectory = new TextBox
            {
                Location = new System.Drawing.Point(20, 175),
                Size = new System.Drawing.Size(500, 25)
            };
            this.Controls.Add(txtDestinationDirectory);

            btnBrowseDestination = new Button
            {
                Text = "Procurar...",
                Location = new System.Drawing.Point(530, 173),
                Size = new System.Drawing.Size(100, 30)
            };
            btnBrowseDestination.Click += BtnBrowseDestination_Click;
            this.Controls.Add(btnBrowseDestination);

            // Botões de controle
            btnSaveSettings = new Button
            {
                Text = "Salvar Configurações",
                Location = new System.Drawing.Point(20, 220),
                Size = new System.Drawing.Size(150, 35),
                BackColor = System.Drawing.Color.LightGreen
            };
            btnSaveSettings.Click += BtnSaveSettings_Click;
            this.Controls.Add(btnSaveSettings);

            btnStartBackup = new Button
            {
                Text = "Iniciar Backup",
                Location = new System.Drawing.Point(180, 220),
                Size = new System.Drawing.Size(120, 35),
                BackColor = System.Drawing.Color.LightBlue
            };
            btnStartBackup.Click += BtnStartBackup_Click;
            this.Controls.Add(btnStartBackup);

            btnStopBackup = new Button
            {
                Text = "Parar Backup",
                Location = new System.Drawing.Point(310, 220),
                Size = new System.Drawing.Size(120, 35),
                BackColor = System.Drawing.Color.LightCoral,
                Enabled = false
            };
            btnStopBackup.Click += BtnStopBackup_Click;
            this.Controls.Add(btnStopBackup);

            // Labels de status
            lblStatus = new Label
            {
                Text = "Status: Parado",
                Location = new System.Drawing.Point(20, 270),
                Size = new System.Drawing.Size(600, 20),
                AutoSize = true
            };
            this.Controls.Add(lblStatus);

            lblLastBackup = new Label
            {
                Text = "Último backup: Nenhum",
                Location = new System.Drawing.Point(20, 295),
                Size = new System.Drawing.Size(600, 20),
                AutoSize = true
            };
            this.Controls.Add(lblLastBackup);
        }

        private void LoadSettings()
        {
            _settings = Settings.Load();
            txtIntervalSeconds.Text = _settings.BackupIntervalSeconds.ToString();
            txtSourceDirectory.Text = _settings.SourceDirectory;
            txtDestinationDirectory.Text = _settings.DestinationDirectory;
        }

        private void InitializeBackupService()
        {
            _backupService = new BackupService(_settings);
        }

        private void BtnBrowseSource_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Selecione o diretório a ser zipado";
                dialog.SelectedPath = txtSourceDirectory.Text;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtSourceDirectory.Text = dialog.SelectedPath;
                }
            }
        }

        private void BtnBrowseDestination_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Selecione o diretório de destino do backup";
                dialog.SelectedPath = txtDestinationDirectory.Text;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtDestinationDirectory.Text = dialog.SelectedPath;
                }
            }
        }

        private void BtnSaveSettings_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtIntervalSeconds.Text, out int interval) || interval <= 0)
                {
                    MessageBox.Show(
                        "Por favor, insira um intervalo válido em segundos (número maior que 0).",
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtSourceDirectory.Text))
                {
                    MessageBox.Show(
                        "Por favor, selecione um diretório fonte.",
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDestinationDirectory.Text))
                {
                    MessageBox.Show(
                        "Por favor, selecione um diretório de destino.",
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                _settings.BackupIntervalSeconds = interval;
                _settings.SourceDirectory = txtSourceDirectory.Text;
                _settings.DestinationDirectory = txtDestinationDirectory.Text;
                _settings.Save();

                _backupService.UpdateSettings(_settings);

                // Atualizar timer se estiver rodando
                if (_backupTimer != null && _backupTimer.Enabled)
                {
                    _backupTimer.Interval = interval * 1000;
                }

                MessageBox.Show(
                    "Configurações salvas com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao salvar configurações: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnStartBackup_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtIntervalSeconds.Text, out int interval) || interval <= 0)
                {
                    MessageBox.Show(
                        "Por favor, configure um intervalo válido antes de iniciar.",
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Salvar configurações antes de iniciar
                _settings.BackupIntervalSeconds = interval;
                _settings.SourceDirectory = txtSourceDirectory.Text;
                _settings.DestinationDirectory = txtDestinationDirectory.Text;
                _settings.Save();
                _backupService.UpdateSettings(_settings);

                // Resetar contador
                _elapsedSeconds = 0;

                // Criar e iniciar o timer de backup
                _backupTimer = new System.Windows.Forms.Timer();
                _backupTimer.Interval = interval * 1000;
                _backupTimer.Tick += BackupTimer_Tick;
                _backupTimer.Start();

                // Criar timer de status para atualizar a interface
                _statusTimer = new System.Windows.Forms.Timer();
                _statusTimer.Interval = 1000; // Atualizar a cada segundo
                _statusTimer.Tick += StatusTimer_Tick;
                _statusTimer.Start();

                // Executar backup imediatamente
                _ = PerformBackupAsync();

                btnStartBackup.Enabled = false;
                btnStopBackup.Enabled = true;
                txtIntervalSeconds.Enabled = false;
                txtSourceDirectory.Enabled = false;
                txtDestinationDirectory.Enabled = false;
                btnBrowseSource.Enabled = false;
                btnBrowseDestination.Enabled = false;

                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao iniciar backup: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnStopBackup_Click(object sender, EventArgs e)
        {
            if (_backupTimer != null)
            {
                _backupTimer.Stop();
                _backupTimer.Dispose();
                _backupTimer = null;
            }

            if (_statusTimer != null)
            {
                _statusTimer.Stop();
                _statusTimer.Dispose();
                _statusTimer = null;
            }

            btnStartBackup.Enabled = true;
            btnStopBackup.Enabled = false;
            txtIntervalSeconds.Enabled = true;
            txtSourceDirectory.Enabled = true;
            txtDestinationDirectory.Enabled = true;
            btnBrowseSource.Enabled = true;
            btnBrowseDestination.Enabled = true;

            _elapsedSeconds = 0;
            lblStatus.Text = "Status: Parado";
        }

        private void BackupTimer_Tick(object sender, EventArgs e)
        {
            _elapsedSeconds = 0; // Resetar contador quando o backup é executado
            _ = PerformBackupAsync();
        }

        private void StatusTimer_Tick(object sender, EventArgs e)
        {
            _elapsedSeconds++;
            UpdateStatus();
        }

        private async Task PerformBackupAsync()
        {
            bool success = await _backupService.PerformBackupAsync();
            if (success)
            {
                _lastBackupTime = DateTime.Now;
                UpdateStatus();
            }
        }

        private void UpdateStatus()
        {
            if (_backupTimer != null && _backupTimer.Enabled)
            {
                int remaining = _settings.BackupIntervalSeconds - (_elapsedSeconds % _settings.BackupIntervalSeconds);
                
                TimeSpan remainingTime = TimeSpan.FromSeconds(remaining);
                string timeString = $"{remainingTime.Hours:D2}:{remainingTime.Minutes:D2}:{remainingTime.Seconds:D2}";
                
                lblStatus.Text = $"Status: Executando - Próximo backup em {timeString}";
                
                if (_lastBackupTime.HasValue)
                {
                    lblLastBackup.Text = $"Último backup: {_lastBackupTime.Value:dd/MM/yyyy HH:mm:ss}";
                }
            }
            else
            {
                lblStatus.Text = "Status: Parado";
            }
        }
    }
}

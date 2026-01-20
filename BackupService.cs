using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace BackupSystem
{
    public class BackupService
    {
        private Settings _settings;

        public BackupService(Settings settings)
        {
            _settings = settings;
        }

        public void UpdateSettings(Settings settings)
        {
            _settings = settings;
        }

        public async Task<bool> PerformBackupAsync()
        {
            try
            {
                // Verificar se o diretório fonte existe
                if (!Directory.Exists(_settings.SourceDirectory))
                {
                    throw new DirectoryNotFoundException(
                        $"Diretório fonte não encontrado: {_settings.SourceDirectory}"
                    );
                }

                // Verificar se o diretório de destino existe, se não, criar
                if (!Directory.Exists(_settings.DestinationDirectory))
                {
                    Directory.CreateDirectory(_settings.DestinationDirectory);
                }

                // Criar nome do arquivo com timestamp
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                string zipFileName = $"Backup_{timestamp}.zip";
                string zipFilePath = Path.Combine(_settings.DestinationDirectory, zipFileName);

                // Criar o arquivo ZIP
                await Task.Run(() =>
                {
                    ZipFile.CreateFromDirectory(_settings.SourceDirectory, zipFilePath);
                });

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Erro ao realizar backup: {ex.Message}",
                    "Erro no Backup",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error
                );
                return false;
            }
        }

        public string GetStatusMessage()
        {
            if (!Directory.Exists(_settings.SourceDirectory))
            {
                return $"Aguardando... (Diretório fonte não encontrado)";
            }

            return $"Próximo backup em: {_settings.BackupIntervalSeconds} segundos";
        }
    }
}

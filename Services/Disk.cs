using Microsoft.Extensions.Options;
using PortafolioPideky.Model;
using PortafolioPideky.Services.IServices;
using System.Text;

namespace PortafolioPideky.Services
{
    public class Disk : IDisk
    {
        private readonly ILogger<SendFile> _logger;
        private readonly Settings _settings;
        private readonly INotification _notification;

        public Disk(ILogger<SendFile> logger,
            IOptionsSnapshot<Settings> settings,
            INotification notification)
        {
            _logger = logger;
            _settings = settings.Value;
            _notification = notification;
        }

        public async Task<bool> DiskSpaceAvailable()
        {
            bool result = false;
            StringBuilder disks = new StringBuilder();

            try
            {
                foreach (DriveInfo drive in DriveInfo.GetDrives())
                {
                    if (drive.IsReady)
                    {
                        double freePercentege = (double)drive.AvailableFreeSpace / drive.TotalSize * 100;

                        if (freePercentege <= _settings.percentageDiskFree)
                            disks.Append($"{drive} - ");
                    }
                }

                if (disks.Length > 0)
                    await _notification.NotificationDefault("Notificacion Portafolio Pideky",
                        $"Por favor validar el espacio libre del disco {disks.Remove(disks.Length - 3, 3).ToString()}.",
                        _settings.DiskNotifyEmail);

                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

            return result;
        }
    }
}

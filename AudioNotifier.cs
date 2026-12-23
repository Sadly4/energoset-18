using System;
using System.IO;
using System.Media;

namespace EnergoSet
{
    internal sealed class AudioNotifier : IDisposable
    {
        private readonly SoundPlayer player = new SoundPlayer();

        public void Play(string fileName)
        {
            try
            {
                player.Stop();
                player.SoundLocation = Path.Combine(AppContext.BaseDirectory, "media", fileName);
                player.Play();
            }
            catch (Exception failure) when (failure is IOException || failure is InvalidOperationException
                || failure is TimeoutException || failure is UnauthorizedAccessException)
            {
                // The interface already shows the corresponding event.
            }
        }

        public void Dispose()
        {
            player.Dispose();
        }
    }
}

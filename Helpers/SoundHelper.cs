using System;
using System.Media;

namespace AIPESAS.Helpers
{
    public static class SoundHelper
    {
        public static void PlaySuccess()
        {
            try
            {
                SystemSounds.Asterisk.Play();
            }
            catch { }
        }

        public static void PlayWarning()
        {
            try
            {
                SystemSounds.Exclamation.Play();
            }
            catch { }
        }

        public static void PlayError()
        {
            try
            {
                SystemSounds.Hand.Play();
            }
            catch { }
        }
    }
}

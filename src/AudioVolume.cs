using System;
using System.Runtime.InteropServices;

namespace DragLaunch
{
    /// <summary>
    /// Lautstärke des Standard-Ausgabegeräts (Windows Core Audio). Das Gerät wird bei jedem Aufruf neu geholt,
    /// damit ein Wechsel (z. B. Kopfhörer ↔ Lautsprecher, VR-Headset) sofort gilt.
    /// </summary>
    public static class AudioVolume
    {
        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumerator { }

        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            [PreserveSig] int EnumAudioEndpoints(int dataFlow, int stateMask, out IntPtr devices);
            [PreserveSig] int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice device);
        }

        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig] int Activate(ref Guid iid, int clsCtx, IntPtr activationParams, [MarshalAs(UnmanagedType.IUnknown)] out object obj);
        }

        [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioEndpointVolume
        {
            [PreserveSig] int RegisterControlChangeNotify(IntPtr notify);
            [PreserveSig] int UnregisterControlChangeNotify(IntPtr notify);
            [PreserveSig] int GetChannelCount(out uint count);
            [PreserveSig] int SetMasterVolumeLevel(float levelDb, ref Guid context);
            [PreserveSig] int SetMasterVolumeLevelScalar(float level, ref Guid context);
            [PreserveSig] int GetMasterVolumeLevel(out float levelDb);
            [PreserveSig] int GetMasterVolumeLevelScalar(out float level);
            [PreserveSig] int SetChannelVolumeLevel(uint channel, float levelDb, ref Guid context);
            [PreserveSig] int SetChannelVolumeLevelScalar(uint channel, float level, ref Guid context);
            [PreserveSig] int GetChannelVolumeLevel(uint channel, out float levelDb);
            [PreserveSig] int GetChannelVolumeLevelScalar(uint channel, out float level);
            [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool mute, ref Guid context);
            [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool mute);
        }

        private const int eRender = 0, eConsole = 0, CLSCTX_ALL = 0x17;
        private static Guid _ctx = Guid.Empty;

        private static IAudioEndpointVolume Endpoint()
        {
            try
            {
                var en = (IMMDeviceEnumerator)new MMDeviceEnumerator();
                if (en.GetDefaultAudioEndpoint(eRender, eConsole, out IMMDevice dev) != 0 || dev == null) return null;
                Guid iid = typeof(IAudioEndpointVolume).GUID;
                if (dev.Activate(ref iid, CLSCTX_ALL, IntPtr.Zero, out object o) != 0) return null;
                return o as IAudioEndpointVolume;
            }
            catch (Exception ex) { Log.Write("Lautstärke", ex); return null; }
        }

        /// <summary>Aktuelle Lautstärke 0–100 und Stummschaltung. false = kein Ausgabegerät.</summary>
        public static bool TryGet(out int percent, out bool muted)
        {
            percent = 0; muted = false;
            var ep = Endpoint();
            if (ep == null) return false;
            try
            {
                if (ep.GetMasterVolumeLevelScalar(out float v) != 0) return false;
                ep.GetMute(out muted);
                percent = (int)Math.Round(v * 100);
                return true;
            }
            catch { return false; }
        }

        /// <summary>Lautstärke um delta Prozentpunkte ändern (hebt die Stummschaltung beim Lauterstellen auf).</summary>
        public static void Change(int delta)
        {
            var ep = Endpoint();
            if (ep == null) return;
            try
            {
                if (ep.GetMasterVolumeLevelScalar(out float v) != 0) return;
                int p = (int)Math.Round(v * 100) + delta;
                p = Math.Max(0, Math.Min(100, p));
                ep.SetMasterVolumeLevelScalar(p / 100f, ref _ctx);
                if (delta > 0) ep.SetMute(false, ref _ctx);
            }
            catch (Exception ex) { Log.Write("Lautstärke ändern", ex); }
        }

        /// <summary>Stummschaltung umschalten.</summary>
        public static void ToggleMute()
        {
            var ep = Endpoint();
            if (ep == null) return;
            try
            {
                if (ep.GetMute(out bool m) == 0) ep.SetMute(!m, ref _ctx);
            }
            catch (Exception ex) { Log.Write("Stummschalten", ex); }
        }
    }
}

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Charge5UsbController
{
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDeviceEnumerator
    {
        int EnumAudioEndpoints(int dataFlow, int dwStateMask, out IMMDeviceCollection ppDevices);
        int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
        int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string pwstrId, out IMMDevice ppDevice);
    }

    [Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDeviceCollection
    {
        int GetCount(out uint pcDevices);
        int Item(uint nDevice, out IMMDevice ppDevice);
    }

    [Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDevice
    {
        int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
        int OpenPropertyStore(int stgmAccess, out IPropertyStore ppProperties);
        int GetId([MarshalAs(UnmanagedType.LPWStr)] out string ppstrId);
    }

    [Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPropertyStore
    {
        int GetCount(out uint cProps);
        int GetAt(uint iProp, out PROPERTYKEY pkey);
        int GetValue(ref PROPERTYKEY key, out PROPVARIANT pv);
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PROPERTYKEY
    {
        public Guid fmtid;
        public uint pid;
    }

    [StructLayout(LayoutKind.Explicit)]
    struct PROPVARIANT
    {
        [FieldOffset(0)] public ushort vt;
        [FieldOffset(8)] public IntPtr pszVal;
    }

    [Guid("657804FA-D6AD-4496-8A60-352752AF4F89"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioEndpointVolumeCallback
    {
        [PreserveSig]
        int OnNotify(IntPtr pNotifyData);
    }

    [Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioEndpointVolume
    {
        int RegisterControlChangeNotify(IAudioEndpointVolumeCallback pNotify);
        int UnregisterControlChangeNotify(IAudioEndpointVolumeCallback pNotify);
        int GetChannelCount(out uint pnChannelCount);
        int SetMasterVolumeLevel(float fLevelDB, ref Guid pguidEventContext);
        int SetMasterVolumeLevelScalar(float fLevel, ref Guid pguidEventContext);
        int GetMasterVolumeLevel(out float pfLevelDB);
        int GetMasterVolumeLevelScalar(out float pfLevel);
        int SetChannelVolumeLevel(uint nChannel, float fLevelDB, ref Guid pguidEventContext);
        int SetChannelVolumeLevelScalar(uint nChannel, float fLevel, ref Guid pguidEventContext);
        int GetChannelVolumeLevel(uint nChannel, out float pfLevelDB);
        int GetChannelVolumeLevelScalar(uint nChannel, out float pfLevel);
        int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, ref Guid pguidEventContext);
        int GetMute([MarshalAs(UnmanagedType.Bool)] out bool pbMute);
    }

    [Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionManager2
    {
        int GetAudioSessionControl(IntPtr AudioSessionGuid, uint StreamFlags, out IntPtr SessionControl);
        int GetSimpleAudioVolume(IntPtr AudioSessionGuid, uint StreamFlags, out IntPtr AudioVolume);
        int GetSessionEnumerator(out IAudioSessionEnumerator SessionEnum);
    }

    [Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionEnumerator
    {
        int GetCount(out int SessionCount);
        int GetSession(int SessionCount, out IAudioSessionControl Session);
    }

    [Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionControl
    {
        int GetState(out int pRetVal);
    }

    [Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ISimpleAudioVolume
    {
        int SetMasterVolume(float fLevel, ref Guid EventContext);
        int GetMasterVolume(out float pfLevel);
        int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, ref Guid EventContext);
        int GetMute([MarshalAs(UnmanagedType.Bool)] out bool pbMute);
    }

    [Guid("f8679f50-850a-41cf-9c72-430f290290c8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPolicyConfig
    {
        int m1(); int m2(); int m3(); int m4(); int m5(); int m6(); int m7(); int m8(); int m9(); int m10();
        int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, int role);
    }

    class VolumeNotifyHandler : IAudioEndpointVolumeCallback
    {
        private readonly Action _onChanged;
        public VolumeNotifyHandler(Action onChanged) { _onChanged = onChanged; }
        public int OnNotify(IntPtr pNotifyData)
        {
            try { _onChanged(); } catch { }
            return 0;
        }
    }

    public class VolumePopupForm : Form
    {
        public TrackBar Slider;
        public Label PercentLabel;
        public CheckBox MuteCheck;
        public Label ModeLabel;
        public RadioButton SafeRadio;
        public RadioButton LoudRadio;

        public VolumePopupForm()
        {
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(305, 165);
            BackColor = Color.FromArgb(30, 30, 34);
            ForeColor = Color.White;
            Text = "JBL Charge 5 USB Controller";

            ModeLabel = new Label
            {
                Text = "Zgmicro AUDIO (48 kHz / 16-bit PCM)",
                Location = new Point(12, 8),
                Size = new Size(275, 18),
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(180, 180, 190)
            };

            Slider = new TrackBar
            {
                Minimum = 0,
                Maximum = 100,
                TickFrequency = 10,
                Location = new Point(10, 30),
                Size = new Size(225, 36)
            };

            PercentLabel = new Label
            {
                Text = "35%",
                Location = new Point(238, 34),
                Size = new Size(48, 24),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            MuteCheck = new CheckBox
            {
                Text = "Silenciar (Mute)",
                Location = new Point(14, 68),
                Size = new Size(130, 20),
                Font = new Font("Segoe UI", 8.5f)
            };

            var ceilingTitle = new Label
            {
                Text = "Tope maximo (proteccion):",
                Location = new Point(14, 94),
                Size = new Size(160, 18),
                Font = new Font("Segoe UI", 8.2f),
                ForeColor = Color.FromArgb(170, 170, 180)
            };

            SafeRadio = new RadioButton
            {
                Text = "Seguro (-12 dB)",
                Location = new Point(16, 113),
                Size = new Size(135, 22),
                Font = new Font("Segoe UI", 8.5f),
                Checked = true
            };

            LoudRadio = new RadioButton
            {
                Text = "Fuerte (-6 dB)",
                Location = new Point(158, 113),
                Size = new Size(125, 22),
                Font = new Font("Segoe UI", 8.5f),
                Checked = false
            };

            Controls.Add(ModeLabel);
            Controls.Add(Slider);
            Controls.Add(PercentLabel);
            Controls.Add(MuteCheck);
            Controls.Add(ceilingTitle);
            Controls.Add(SafeRadio);
            Controls.Add(LoudRadio);

            Deactivate += (s, e) => Hide();
            FormClosing += (s, e) => { e.Cancel = true; Hide(); };
        }
    }

    public class Charge5TrayApp : ApplicationContext
    {
        [DllImport("ole32.dll")]
        static extern int PropVariantClear(ref PROPVARIANT pvar);

        private const string RunRegPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "Charge5UsbController";

        private readonly NotifyIcon _trayIcon;
        private readonly ToolStripMenuItem _statusItem;
        private readonly ToolStripMenuItem _safeCeilingItem;
        private readonly ToolStripMenuItem _partyCeilingItem;
        private readonly ToolStripMenuItem _startupItem;
        private readonly VolumePopupForm _popup;

        private IMMDeviceEnumerator _enumerator;
        private IAudioEndpointVolume _bridgeVolume;
        private string _bridgeDeviceId = "";
        private VolumeNotifyHandler _callback;

        private readonly object _lock = new object();
        private volatile bool _running = true;
        private bool _wasZgmicroPresent = false;
        private bool _usingVirtualBridge = false;
        private bool _safeCeilingMode = true; // true = -12 dB max, false = -6 dB max
        private float _standaloneVolume = 0.35f;
        private bool _standaloneMute = false;
        private bool _updatingPopup = false;

        public Charge5TrayApp()
        {
            _popup = new VolumePopupForm();
            _popup.Slider.Value = 35;
            _popup.Slider.Scroll += (s, e) => OnPopupVolumeChanged();
            _popup.MuteCheck.CheckedChanged += (s, e) => OnPopupVolumeChanged();
            _popup.SafeRadio.CheckedChanged += (s, e) => { if (!_updatingPopup && _popup.SafeRadio.Checked) SetCeilingMode(true); };
            _popup.LoudRadio.CheckedChanged += (s, e) => { if (!_updatingPopup && _popup.LoudRadio.Checked) SetCeilingMode(false); };

            _statusItem = new ToolStripMenuItem("JBL Charge 5 USB: Escaneando...") { Enabled = false };
            var openSliderItem = new ToolStripMenuItem("Control de volumen...", null, (s, e) => ShowPopup());

            _safeCeilingItem = new ToolStripMenuItem("Tope: Seguro (-12 dB) [Recomendado]", null, (s, e) => SetCeilingMode(true)) { Checked = true };
            _partyCeilingItem = new ToolStripMenuItem("Tope: Fuerte (-6 dB)", null, (s, e) => SetCeilingMode(false)) { Checked = false };

            _startupItem = new ToolStripMenuItem("Iniciar con Windows", null, (s, e) => ToggleStartup())
            {
                Checked = IsStartupEnabled()
            };

            var exitItem = new ToolStripMenuItem("Salir", null, (s, e) => ExitApp());

            var menu = new ContextMenuStrip();
            menu.Items.Add(_statusItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(openSliderItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_safeCeilingItem);
            menu.Items.Add(_partyCeilingItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_startupItem);
            menu.Items.Add(exitItem);

            _trayIcon = new NotifyIcon
            {
                Icon = CreateSpeakerIcon(false),
                Text = "JBL Charge 5 USB Controller",
                ContextMenuStrip = menu,
                Visible = true
            };
            _trayIcon.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) ShowPopup();
            };

            var worker = new Thread(WorkerLoop) { IsBackground = true };
            worker.SetApartmentState(ApartmentState.MTA);
            worker.Start();
        }

        private Icon CreateSpeakerIcon(bool connected)
        {
            using (var bmp = new Bitmap(16, 16))
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                var bg = connected ? Color.FromArgb(255, 85, 0) : Color.FromArgb(110, 110, 120);
                using (var br = new SolidBrush(bg))
                {
                    g.FillEllipse(br, 1, 1, 14, 14);
                }
                using (var pen = new Pen(Color.White, 1.6f))
                {
                    g.DrawLine(pen, 5, 6, 5, 10);
                    g.DrawLine(pen, 5, 6, 8, 4);
                    g.DrawLine(pen, 5, 10, 8, 12);
                    g.DrawLine(pen, 8, 4, 8, 12);
                    if (connected)
                    {
                        g.DrawArc(pen, 9, 5, 4, 6, -50, 100);
                    }
                }
                return Icon.FromHandle(bmp.GetHicon());
            }
        }

        private void SetCeilingMode(bool safe)
        {
            _safeCeilingMode = safe;
            _safeCeilingItem.Checked = safe;
            _partyCeilingItem.Checked = !safe;
            _updatingPopup = true;
            _popup.SafeRadio.Checked = safe;
            _popup.LoudRadio.Checked = !safe;
            _updatingPopup = false;
            SyncNow();
        }

        private bool IsStartupEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunRegPath, false))
                    return key != null && key.GetValue(RunValueName) != null;
            }
            catch { return false; }
        }

        private void ToggleStartup()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunRegPath, true))
                {
                    if (key == null) return;
                    if (IsStartupEnabled())
                    {
                        key.DeleteValue(RunValueName, false);
                        _startupItem.Checked = false;
                    }
                    else
                    {
                        key.SetValue(RunValueName, "\"" + Application.ExecutablePath + "\"");
                        _startupItem.Checked = true;
                    }
                }
            }
            catch { }
        }

        private void ShowPopup()
        {
            float vol;
            bool muted;
            GetCurrentControlState(out vol, out muted);

            _updatingPopup = true;
            int pct = Math.Max(0, Math.Min(100, (int)Math.Round(vol * 100.0f)));
            _popup.Slider.Value = pct;
            _popup.PercentLabel.Text = pct + "%";
            _popup.MuteCheck.Checked = muted;
            _popup.SafeRadio.Checked = _safeCeilingMode;
            _popup.LoudRadio.Checked = !_safeCeilingMode;
            _popup.ModeLabel.Text = _wasZgmicroPresent
                ? (_usingVirtualBridge ? "Conectado (Sincronizado con Windows)" : "Conectado (Modo USB directo)")
                : "Esperando JBL Charge 5 (Zgmicro AUDIO)...";
            _updatingPopup = false;

            var wa = Screen.PrimaryScreen.WorkingArea;
            _popup.Location = new Point(wa.Right - _popup.Width - 12, wa.Bottom - _popup.Height - 12);
            _popup.Show();
            _popup.Activate();
        }

        private void OnPopupVolumeChanged()
        {
            if (_updatingPopup) return;
            float v = _popup.Slider.Value / 100.0f;
            bool m = _popup.MuteCheck.Checked;
            _popup.PercentLabel.Text = _popup.Slider.Value + "%";

            lock (_lock)
            {
                _standaloneVolume = v;
                _standaloneMute = m;
                if (_usingVirtualBridge && _bridgeVolume != null)
                {
                    try
                    {
                        Guid ctx = Guid.Empty;
                        _bridgeVolume.SetMasterVolumeLevelScalar(v, ref ctx);
                        _bridgeVolume.SetMute(m, ref ctx);
                    }
                    catch { }
                }
            }
            SyncNow();
        }

        private void GetCurrentControlState(out float vol, out bool muted)
        {
            lock (_lock)
            {
                if (_usingVirtualBridge && _bridgeVolume != null)
                {
                    try
                    {
                        _bridgeVolume.GetMasterVolumeLevelScalar(out vol);
                        _bridgeVolume.GetMute(out muted);
                        return;
                    }
                    catch { }
                }
                vol = _standaloneVolume;
                muted = _standaloneMute;
            }
        }

        private float ComputeCharge5Gain(float pcScalar, bool pcMuted, out bool outMute)
        {
            if (pcMuted || pcScalar <= 0.005f)
            {
                outMute = true;
                return 0.0f;
            }
            outMute = false;
            double clamped = Math.Max(0.0, Math.Min(1.0, pcScalar));
            double minDb = -56.0;
            double maxDb = _safeCeilingMode ? -12.0 : -6.0;
            double db = minDb + ((maxDb - minDb) * clamped);
            double gain = Math.Pow(10.0, db / 20.0);
            double maxGain = _safeCeilingMode ? 0.2512 : 0.5012;
            if (gain < 0.0005) gain = 0.0005;
            if (gain > maxGain) gain = maxGain;
            return (float)gain;
        }

        private static string GetFriendlyName(IMMDevice dev)
        {
            try
            {
                IPropertyStore store;
                dev.OpenPropertyStore(0, out store);
                PROPERTYKEY pk = new PROPERTYKEY
                {
                    fmtid = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"),
                    pid = 14
                };
                PROPVARIANT pv;
                store.GetValue(ref pk, out pv);
                string name = pv.pszVal != IntPtr.Zero ? Marshal.PtrToStringUni(pv.pszVal) : "";
                PropVariantClear(ref pv);
                return name ?? "";
            }
            catch { return ""; }
        }

        private void SyncNow()
        {
            lock (_lock)
            {
                try
                {
                    if (_enumerator == null) return;
                    float vol;
                    bool muted;
                    if (_usingVirtualBridge && _bridgeVolume != null)
                    {
                        _bridgeVolume.GetMasterVolumeLevelScalar(out vol);
                        _bridgeVolume.GetMute(out muted);
                    }
                    else
                    {
                        vol = _standaloneVolume;
                        muted = _standaloneMute;
                    }

                    bool targetMute;
                    float targetGain = ComputeCharge5Gain(vol, muted, out targetMute);

                    IMMDeviceCollection col;
                    _enumerator.EnumAudioEndpoints(0, 1, out col);
                    uint count;
                    col.GetCount(out count);
                    Guid iidSessionMgr = new Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F");
                    Guid ctx = Guid.Empty;

                    for (uint i = 0; i < count; i++)
                    {
                        IMMDevice dev;
                        col.Item(i, out dev);
                        string name = GetFriendlyName(dev);
                        if (name.IndexOf("Zgmicro", StringComparison.OrdinalIgnoreCase) < 0)
                            continue;

                        object mgrObj;
                        dev.Activate(ref iidSessionMgr, 23, IntPtr.Zero, out mgrObj);
                        var mgr = (IAudioSessionManager2)mgrObj;
                        IAudioSessionEnumerator sesEnum;
                        mgr.GetSessionEnumerator(out sesEnum);
                        int sc;
                        sesEnum.GetCount(out sc);

                        for (int j = 0; j < sc; j++)
                        {
                            IAudioSessionControl ctrl;
                            sesEnum.GetSession(j, out ctrl);
                            var sav = (ISimpleAudioVolume)ctrl;
                            float curV;
                            bool curM;
                            sav.GetMasterVolume(out curV);
                            sav.GetMute(out curM);
                            if (Math.Abs(curV - targetGain) > 0.0001f)
                                sav.SetMasterVolume(targetGain, ref ctx);
                            if (curM != targetMute)
                                sav.SetMute(targetMute, ref ctx);
                        }
                    }
                }
                catch { }
            }
        }

        private void RefreshDevices()
        {
            bool changedStatus = false;
            bool nowPresent = false;
            bool nowBridge = false;

            lock (_lock)
            {
                try
                {
                    IMMDeviceCollection col;
                    _enumerator.EnumAudioEndpoints(0, 1, out col);
                    uint count;
                    col.GetCount(out count);

                    string fxId = null;
                    for (uint i = 0; i < count; i++)
                    {
                        IMMDevice d;
                        col.Item(i, out d);
                        string nm = GetFriendlyName(d);
                        if (nm.IndexOf("Zgmicro", StringComparison.OrdinalIgnoreCase) >= 0)
                            nowPresent = true;
                        else if (nm.IndexOf("FxSound", StringComparison.OrdinalIgnoreCase) >= 0)
                            d.GetId(out fxId);
                    }

                    IMMDevice defDev;
                    _enumerator.GetDefaultAudioEndpoint(0, 0, out defDev);
                    if (defDev != null)
                    {
                        string defId;
                        defDev.GetId(out defId);
                        string defName = GetFriendlyName(defDev);

                        if (nowPresent && defName.IndexOf("Zgmicro", StringComparison.OrdinalIgnoreCase) >= 0 && !string.IsNullOrEmpty(fxId))
                        {
                            try
                            {
                                var pc = (IPolicyConfig)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")));
                                pc.SetDefaultEndpoint(fxId, 0);
                                pc.SetDefaultEndpoint(fxId, 1);
                                pc.SetDefaultEndpoint(fxId, 2);
                                _enumerator.GetDevice(fxId, out defDev);
                                defId = fxId;
                                defName = GetFriendlyName(defDev);
                            }
                            catch { }
                        }

                        nowBridge = defName.IndexOf("Zgmicro", StringComparison.OrdinalIgnoreCase) < 0;
                        if (nowBridge)
                        {
                            if (defId != _bridgeDeviceId || _bridgeVolume == null)
                            {
                                if (_bridgeVolume != null && _callback != null)
                                {
                                    try { _bridgeVolume.UnregisterControlChangeNotify(_callback); } catch { }
                                }
                                Guid iidVol = new Guid("5CDF2C82-841E-4546-9722-0CF74078229A");
                                object volObj;
                                defDev.Activate(ref iidVol, 23, IntPtr.Zero, out volObj);
                                _bridgeVolume = (IAudioEndpointVolume)volObj;
                                _bridgeDeviceId = defId;
                                if (_callback == null)
                                    _callback = new VolumeNotifyHandler(SyncNow);
                                _bridgeVolume.RegisterControlChangeNotify(_callback);
                            }

                            if (nowPresent && !_wasZgmicroPresent && _bridgeVolume != null)
                            {
                                float curPcVol;
                                _bridgeVolume.GetMasterVolumeLevelScalar(out curPcVol);
                                if (curPcVol > 0.45f)
                                {
                                    Guid ctx = Guid.Empty;
                                    _bridgeVolume.SetMasterVolumeLevelScalar(0.35f, ref ctx);
                                }
                            }
                        }
                    }

                    if (nowPresent != _wasZgmicroPresent || nowBridge != _usingVirtualBridge)
                        changedStatus = true;

                    _wasZgmicroPresent = nowPresent;
                    _usingVirtualBridge = nowBridge;
                }
                catch { }
            }

            if (changedStatus)
            {
                try
                {
                    _trayIcon.Icon = CreateSpeakerIcon(nowPresent);
                    _statusItem.Text = nowPresent
                        ? (nowBridge ? "JBL Charge 5 USB: Conectado (Sync Windows)" : "JBL Charge 5 USB: Conectado (Volumen App)")
                        : "JBL Charge 5 USB: No conectado";
                    _trayIcon.Text = nowPresent
                        ? "JBL Charge 5 USB: Activo (48kHz/16-bit)"
                        : "JBL Charge 5 USB: Esperando parlante...";
                }
                catch { }
            }
        }

        private void WorkerLoop()
        {
            var clsid = Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E"));
            _enumerator = (IMMDeviceEnumerator)Activator.CreateInstance(clsid);
            RefreshDevices();
            SyncNow();

            while (_running)
            {
                Thread.Sleep(_wasZgmicroPresent ? 250 : 800);
                RefreshDevices();
                if (_wasZgmicroPresent) SyncNow();
            }
        }

        private void ExitApp()
        {
            _running = false;
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            Application.Exit();
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            bool createdNew;
            using (var mutex = new Mutex(true, @"Local\JBLCharge5UsbVolumeSync", out createdNew))
            {
                if (!createdNew) return;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Charge5TrayApp());
            }
        }
    }
}

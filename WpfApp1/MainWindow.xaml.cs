using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using WindowsDesktop;

namespace FloatingWindowDemo
{
    public partial class MainWindow : Window
    {
        private Point _mouseDownPos;
        private bool _isDragging = false;
        private DateTime _mouseDownTime;
        private double _opacityWhenMouseLeave = 0.5;
        private double _opacityWhenMouseEnter = 1.0;

        private IntPtr _hwnd;
        private const int WM_NCLBUTTONDOWN = 0x00A1;
        private const int HTCAPTION = 0x02;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);

        public MainWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => {
                _hwnd = new WindowInteropHelper(this).Handle;
                this.Pin();
                AnimateWindowIn();
            };

            // 初始设置
            Cursor = Cursors.Hand;
            Opacity = _opacityWhenMouseLeave;

            // 事件处理
            MouseLeftButtonDown += OnMouseLeftButtonDown;
            MouseLeftButtonUp += OnMouseLeftButtonUp;
            MouseMove += OnMouseMove;
            MouseEnter += OnMouseEnter;
            MouseLeave += OnMouseLeave;
            MouseRightButtonDown += OnMouseRightButtonDown;
            MouseDown += OnMouseDown;
        }

        private void OnMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            
            //OnClosed(e);
        }

        private void OnMouseEnter(object sender, MouseEventArgs e)
        {
            // 鼠标进入时显示完整透明度
            AnimateOpacityChange(_opacityWhenMouseEnter);
            // 总是显示手型光标（无论是否拖动）
            Cursor = Cursors.Hand;
        }

        private void OnMouseLeave(object sender, MouseEventArgs e)
        {
            // 鼠标离开时降低透明度
            AnimateOpacityChange(_opacityWhenMouseLeave);

            // 如果不是拖动状态，恢复默认光标
            if (!_isDragging)
            {
                Cursor = Cursors.Arrow;
            }
        }

        private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _mouseDownPos = e.GetPosition(this);
            _mouseDownTime = DateTime.Now;
            _isDragging = false;
            CaptureMouse();
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && IsMouseCaptured)
            {
                var pos = e.GetPosition(this);
                var diff = pos - _mouseDownPos;

                if (!_isDragging && (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                                    Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance))
                {
                    _isDragging = true;
                    // 加载嵌入资源的光标
                    var uri = new Uri("Resources/Cursor_drag_move.cur", UriKind.Relative);
                    Cursor = new Cursor(Application.GetResourceStream(uri).Stream);
                    ReleaseMouseCapture();
                    ReleaseCapture();
                    SendMessage(_hwnd, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
                    Cursor = Cursors.Hand;
                }
            }
        }

        private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (IsMouseCaptured)
            {
                ReleaseMouseCapture();

                if (!_isDragging && (DateTime.Now - _mouseDownTime).TotalMilliseconds < 300)
                {
                    SwitchToNextDesktop();
                }
            }

            if (_isDragging)
            {
                _isDragging = false;
                Cursor = Cursors.Hand;
            }
        }

        private void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.MiddleButton == MouseButtonState.Pressed)
            {
                // Handle the mouse wheel button press here
                Debug.WriteLine("Mouse wheel button pressed!");
                OnClosed(e);
            }
        }

        private void SwitchToNextDesktop()
        {
            var desktops = VirtualDesktop.GetDesktops();
            var currentDesktop = VirtualDesktop.Current;
            if (desktops.Length >= 2)
            {
                if (desktops[0].Equals(currentDesktop))
                {
                    desktops[1].Switch();
                }
                else
                {
                    desktops[0].Switch();
                }
            }
        }

        private void AnimateOpacityChange(double targetOpacity)
        {
            var animation = new DoubleAnimation
            {
                To = targetOpacity,
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            BeginAnimation(OpacityProperty, animation);
        }

        private void AnimateWindowIn()
        {
            // 窗口进入动画
            var opacityAnim = new DoubleAnimation
            {
                From = 0,
                To = _opacityWhenMouseLeave,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            BeginAnimation(OpacityProperty, opacityAnim);
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            Application.Current.Shutdown();
        }
    }
}
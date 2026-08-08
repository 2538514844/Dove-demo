using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using AduMusic.API;
using AduMusic.Controls;

namespace AduMusic.Views
{
    /// <summary>
    /// 首页（Home）—— 官方 Page 结构；环形进度条 + 一言 emo 名句展示
    /// · 换句节奏：非手动换句只由固定间隔的定时器驱动（间隔=轮换间隔，不提前不滞后）
    /// · 手动点击"换一句"后重置定时器，下一次自动轮换从点击时刻起重新计满 15s
    /// · 后台预取/补货只填充缓存，绝不立即显示 → 不会出现"一下换很多个"
    /// · 全程保证与当前显示不重复
    /// </summary>
    public partial class Home : Page
    {
        private const int PrefetchCount = 10;   // 预取句数
        private const int RefillThreshold = 3;  // 缓存低于此值触发补货
        private static readonly TimeSpan RotateInterval = TimeSpan.FromSeconds(15); // 自动轮换间隔

        private string _currentText = "";       // 当前显示的名句正文（不重复依据）
        private DispatcherTimer _rotator;

        public Home()
        {
            InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            AnimateTo(RingA, 100);
            AnimateTo(RingB, 65);
            AnimateTo(RingC, 30);
            AnimateTo(RingD, 88);

            ShowBuiltin();                      // 先兜底：显示内置句
            StartRotator();                     // 15s 后第一次自动轮换（间隔恒定）
            await PrefillAsync();               // 后台预取 10 条，只填缓存、不立即显示
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            StopRotator();
        }

        /* ================= 定时器：自动轮换（非手动换句的唯一入口） ================= */

        private void StartRotator()
        {
            if (_rotator != null) return;
            _rotator = new DispatcherTimer { Interval = RotateInterval };
            _rotator.Tick += OnRotateTick;
            _rotator.Start();
        }

        // 手动刷新后调用：从当前时刻重新计满一个轮换间隔
        private void RestartRotator()
        {
            StopRotator();
            StartRotator();
        }

        private void StopRotator()
        {
            if (_rotator == null) return;
            _rotator.Stop();
            _rotator.Tick -= OnRotateTick;
            _rotator = null;
        }

        private void OnRotateTick(object sender, EventArgs e)
        {
            // 严格按固定间隔换一句；缓存空或重复则跳过本次（触发补货，等下一 tick）
            var next = HitokotoApi.PopFromCache();
            if (next == null) { _ = PrefillAsync(); return; }
            if (next.Text == _currentText) { _ = PrefillAsync(); return; }
            Show(next);
            if (HitokotoApi.CacheCount < RefillThreshold) _ = PrefillAsync();
        }

        /* ================= 后台预取（只填缓存，不显示） ================= */

        private async Task PrefillAsync()
        {
            await HitokotoApi.PrefetchAsync(PrefetchCount);
        }

        /* ================= 手动点击"换一句"（缓存秒换；缓存空转圈） ================= */

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            if (_spinning) return;   // 转圈中忽略重复点击

            SetSpinner(true);        // 点击必转圈：无论缓存命中还是网络拉取
            try
            {
                var next = HitokotoApi.PopFromCache();
                if (next != null)
                {
                    // 缓存命中 → 秒换；仍转一圈（0.8s）作为点击反馈
                    if (next.Text == _currentText) ShowBuiltin();
                    else Show(next);
                    if (HitokotoApi.CacheCount < RefillThreshold) _ = PrefillAsync();
                    await Task.Delay(800);
                }
                else
                {
                    // 缓存空 → 转圈拉取，期间保持当前句子
                    var h = await HitokotoApi.GetSentenceAsync();
                    if (h == null) ShowBuiltin();
                    else if (h.Text == _currentText) ShowBuiltin();
                    else Show(h);
                    _ = PrefillAsync();
                }
            }
            finally
            {
                SetSpinner(false);   // 停转并归零
            }

            RestartRotator();   // 手动换后，下一次自动轮换重新计满 15s
        }

        /* ================= 展示 ================= */

        private void Show(Hitokoto h)
        {
            TxtHitokoto.Text = h.Text;
            TxtHitokotoFrom.Text = string.IsNullOrEmpty(h.From) ? "" : "—— " + h.From;
            _currentText = h.Text;
        }

        private void ShowBuiltin()
        {
            var b = HitokotoApi.GetBuiltinSentence(_currentText);
            TxtHitokoto.Text = b.Text;
            TxtHitokotoFrom.Text = string.IsNullOrEmpty(b.From) ? "" : "—— " + b.From;
            _currentText = b.Text;
        }

        /* ================= 刷新图标转圈 ================= */

        private bool _spinning;
        private void SetSpinner(bool on)
        {
            if (_spinning == on || RefreshSpin == null) return;
            _spinning = on;
            if (on)
            {
                var anim = new DoubleAnimation(0, 360, TimeSpan.FromSeconds(0.8))
                {
                    RepeatBehavior = RepeatBehavior.Forever,
                };
                RefreshSpin.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, anim);
            }
            else
            {
                RefreshSpin.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, null);
                RefreshSpin.Angle = 0;
            }
        }

        private static void AnimateTo(RingProgress ring, double value)
        {
            var anim = new DoubleAnimation(value, TimeSpan.FromSeconds(1.2))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };
            ring.BeginAnimation(RingProgress.PercentProperty, anim);
        }
    }
}

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace AduMusic.Views
{
    /// <summary>
    /// 自动回复页（MvPage）—— 官方 Page 结构；过渡容器载入特效 + 勾选对象 + Metro 进度条 + 操作按钮
    /// </summary>
    public partial class MvPage : Page
    {
        public MvPage()
        {
            InitializeComponent();
        }

        // 启动回复：进度条以缓动动画平滑推进到 100%（EaseOut：起步快、结尾慢，不卡顿）
        private void BtnStartReply_Click(object sender, RoutedEventArgs e)
        {
            var anim = new DoubleAnimation(0, 100, TimeSpan.FromSeconds(1.8))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };
            Progress.BeginAnimation(ProgressBar.ValueProperty, anim);
        }

        // 启动脚本：预留
        private void BtnStartScript_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}

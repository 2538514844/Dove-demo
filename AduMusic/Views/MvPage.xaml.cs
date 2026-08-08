using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace AduMusic.Views
{
    /// <summary>
    /// 自动回复页（MvPage）—— 官方 Page 结构；过渡容器载入特效 + 勾选对象 + Metro 进度条 + 操作按钮
    /// </summary>
    public partial class MvPage : Page
    {
        private DispatcherTimer _replyTimer;

        public MvPage()
        {
            InitializeComponent();
        }

        // 启动回复：模拟回复进度从 0 走到 100
        private void BtnStartReply_Click(object sender, RoutedEventArgs e)
        {
            if (_replyTimer != null) return;
            Progress.Value = 0;
            _replyTimer = new DispatcherTimer { Interval = System.TimeSpan.FromMilliseconds(100) };
            _replyTimer.Tick += (s, ev) =>
            {
                Progress.Value += 2;
                if (Progress.Value >= Progress.Maximum)
                {
                    _replyTimer.Stop();
                    _replyTimer = null;
                }
            };
            _replyTimer.Start();
        }

        // 启动脚本：预留
        private void BtnStartScript_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}

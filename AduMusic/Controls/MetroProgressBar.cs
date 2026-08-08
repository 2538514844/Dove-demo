using System.Windows;
using System.Windows.Controls;

namespace AduMusic.Controls
{
    /// <summary>进度条状态</summary>
    public enum ProgressBarState
    {
        None,
        Error,
        Wait
    }

    /// <summary>
    /// Metro 风格进度条（移植自 aduskin/AduSkin 的 MetroProgressBar）
    /// · Title：顶部标题；Hint：内部文字（默认自动显示百分比）
    /// · ProgressBarState：None 正常 / Wait 转为不确定等待（黄色）/ Error 错误（红色）
    /// </summary>
    public class MetroProgressBar : ProgressBar
    {
        public static readonly DependencyProperty ProgressBarStateProperty = ElementBase.Property<MetroProgressBar, ProgressBarState>("ProgressBarStateProperty");
        public static readonly DependencyProperty CornerRadiusProperty = ElementBase.Property<MetroProgressBar, CornerRadius>("CornerRadiusProperty");
        public static readonly DependencyProperty TitleProperty = ElementBase.Property<MetroProgressBar, string>("TitleProperty");
        public static readonly DependencyProperty HintProperty = ElementBase.Property<MetroProgressBar, string>("HintProperty");
        public static readonly DependencyProperty ProgressBarHeightProperty = ElementBase.Property<MetroProgressBar, double>("ProgressBarHeightProperty");
        public static readonly DependencyProperty TextHorizontalAlignmentProperty = ElementBase.Property<MetroProgressBar, HorizontalAlignment>("TextHorizontalAlignmentProperty");

        public ProgressBarState ProgressBarState { get { return (ProgressBarState)GetValue(ProgressBarStateProperty); } set { SetValue(ProgressBarStateProperty, value); } }
        public CornerRadius CornerRadius { get { return (CornerRadius)GetValue(CornerRadiusProperty); } set { SetValue(CornerRadiusProperty, value); } }
        public string Title { get { return (string)GetValue(TitleProperty); } set { SetValue(TitleProperty, value); } }
        public string Hint { get { return (string)GetValue(HintProperty); } set { SetValue(HintProperty, value); } }
        public double ProgressBarHeight { get { return (double)GetValue(ProgressBarHeightProperty); } set { SetValue(ProgressBarHeightProperty, value); } }
        public HorizontalAlignment TextHorizontalAlignment { get { return (HorizontalAlignment)GetValue(TextHorizontalAlignmentProperty); } set { SetValue(TextHorizontalAlignmentProperty, value); } }

        public MetroProgressBar()
        {
            ValueChanged += delegate
            {
                if (Hint == null || Hint.EndsWith(" %"))
                {
                    Hint = ((int)(Value / Maximum * 100)).ToString() + " %";
                }
            };
        }

        static MetroProgressBar()
        {
            ElementBase.DefaultStyle<MetroProgressBar>(DefaultStyleKeyProperty);
        }
    }
}

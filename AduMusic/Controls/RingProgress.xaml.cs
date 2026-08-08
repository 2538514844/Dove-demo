using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AduMusic.Controls
{
    /// <summary>
    /// 环形进度条控件（官方仓库无此控件，自研，配色贴合官方 NorTheme 主色）
    /// · Percent：0~100，从 12 点方向顺时针
    /// · RingBrush：进度弧颜色（默认官方主色 #FF917B）
    /// · TrackBrush：底环颜色（默认半透明白）
    /// · 中心自动显示百分比文字
    /// </summary>
    public partial class RingProgress : UserControl
    {
        // 设计尺寸 112×112（四周留边距，避免描边/线帽被裁切），环半径 48
        private const double CX = 56;
        private const double CY = 56;
        private const double R = 48;

        public static readonly DependencyProperty PercentProperty =
            DependencyProperty.Register(nameof(Percent), typeof(double), typeof(RingProgress),
                new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender, OnPercentChanged));

        public static readonly DependencyProperty RingBrushProperty =
            DependencyProperty.Register(nameof(RingBrush), typeof(Brush), typeof(RingProgress),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty TrackBrushProperty =
            DependencyProperty.Register(nameof(TrackBrush), typeof(Brush), typeof(RingProgress),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public double Percent
        {
            get { return (double)GetValue(PercentProperty); }
            set { SetValue(PercentProperty, value); }
        }

        public Brush RingBrush
        {
            get { return (Brush)GetValue(RingBrushProperty); }
            set { SetValue(RingBrushProperty, value); }
        }

        public Brush TrackBrush
        {
            get { return (Brush)GetValue(TrackBrushProperty); }
            set { SetValue(TrackBrushProperty, value); }
        }

        public RingProgress()
        {
            InitializeComponent();

            // 默认配色：贴近官方 NorTheme 主色 #FF917B + 半透明白底环
            if (RingBrush == null)
                RingBrush = new SolidColorBrush(Color.FromRgb(255, 145, 123));
            if (TrackBrush == null)
                TrackBrush = new SolidColorBrush(Color.FromArgb(51, 255, 255, 255));

            Update();
        }

        private static void OnPercentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((RingProgress)d).Update();
        }

        private void Update()
        {
            if (ArcPath == null || TxtPercent == null) return;

            double p = Math.Max(0, Math.Min(100, Percent));

            if (p < 0.05)
            {
                // 0%：不画弧，只显示底环
                ArcPath.Data = null;
            }
            else
            {
                bool full = p >= 99.9;   // ~100% 时底环即完整圆
                double angle = full ? 359.9 : p / 100.0 * 360.0;
                double rad = (angle - 90) * Math.PI / 180.0;   // 0° 在 12 点方向，顺时针
                double x = CX + R * Math.Cos(rad);
                double y = CY + R * Math.Sin(rad);

                var seg = new ArcSegment(new Point(x, y), new Size(R, R), 0,
                                         angle > 180, SweepDirection.Clockwise, true);
                var fig = new PathFigure(new Point(CX, CY - R), new[] { seg }, false);
                ArcPath.Data = new PathGeometry(new[] { fig });

                // ~100% 时弧首尾几乎闭合，改用平头线帽避免 12 点方向圆帽鼓包（被挡住感）
                if (full)
                {
                    ArcPath.StrokeStartLineCap = PenLineCap.Flat;
                    ArcPath.StrokeEndLineCap = PenLineCap.Flat;
                }
                else
                {
                    ArcPath.StrokeStartLineCap = PenLineCap.Round;
                    ArcPath.StrokeEndLineCap = PenLineCap.Round;
                }
            }

            TxtPercent.Text = $"{p:0}%";
        }
    }
}

using System.Windows;
using System.Windows.Media;

namespace AduMusic.Controls.Attach
{
    /// <summary>图标颜色附加属性（移植自 AduSkin.Controls.Attach.PathBrushAttach，仅保留用到的）</summary>
    public class PathBrushAttach
    {
        public static readonly DependencyProperty NormalPathColorProperty = DependencyProperty.RegisterAttached(
            "NormalPathColor", typeof(Brush), typeof(PathBrushAttach), new PropertyMetadata(default(Brush)));

        public static void SetNormalPathColor(DependencyObject element, Brush value)
            => element.SetValue(NormalPathColorProperty, value);

        public static Brush GetNormalPathColor(DependencyObject element)
            => (Brush)element.GetValue(NormalPathColorProperty);

        public static readonly DependencyProperty SelectedPathColorProperty = DependencyProperty.RegisterAttached(
            "SelectedPathColor", typeof(Brush), typeof(PathBrushAttach), new PropertyMetadata(default(Brush)));

        public static void SetSelectedPathColor(DependencyObject element, Brush value)
            => element.SetValue(SelectedPathColorProperty, value);

        public static Brush GetSelectedPathColor(DependencyObject element)
            => (Brush)element.GetValue(SelectedPathColorProperty);
    }
}

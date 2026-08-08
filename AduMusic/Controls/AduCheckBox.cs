using System.Windows.Controls;

namespace AduMusic.Controls
{
    /// <summary>
    /// Metro 风格勾选框（移植自 aduskin/AduSkin 的 AduCheckBox）
    /// 勾选图标切换带缓动动画（CubicEase 缩放弹出）
    /// </summary>
    public class AduCheckBox : CheckBox
    {
        static AduCheckBox()
        {
            ElementBase.DefaultStyle<AduCheckBox>(DefaultStyleKeyProperty);
        }
    }
}

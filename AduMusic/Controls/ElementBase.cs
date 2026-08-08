using System.Windows;
using System.Windows.Input;

namespace AduMusic.Controls
{
    /// <summary>
    /// 控件工具基类（移植自 AduSkin.Utility.Element.ElementBase）
    /// 仅保留本工程用到的部分：属性注册 / 默认样式 / 状态切换
    /// </summary>
    public static class ElementBase
    {
        public static DependencyProperty Property<thisType, propertyType>(string name, propertyType defaultValue)
        {
            return DependencyProperty.Register(name.Replace("Property", ""), typeof(propertyType), typeof(thisType), new PropertyMetadata(defaultValue));
        }

        public static DependencyProperty Property<thisType, propertyType>(string name)
        {
            return DependencyProperty.Register(name.Replace("Property", ""), typeof(propertyType), typeof(thisType));
        }

        public static void DefaultStyle<thisType>(DependencyProperty dp)
        {
            dp.OverrideMetadata(typeof(thisType), new FrameworkPropertyMetadata(typeof(thisType)));
        }

        public static string GoToState(FrameworkElement element, string state)
        {
            VisualStateManager.GoToState(element, state, false);
            return state;
        }
    }
}

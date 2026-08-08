using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AduMusic.Controls
{
    /// <summary>过渡方向（与模板中 VisualState 名称对应）</summary>
    public enum TransitionMode
    {
        Right2Left,
        Left2Right,
        Bottom2Top,
        Top2Bottom,
        Right2LeftWithFade,
        Left2RightWithFade,
        Bottom2TopWithFade,
        Top2BottomWithFade,
        Fade
    }

    /// <summary>
    /// 过渡容器（移植自 aduskin/AduSkin 的 AduTransitioningContentControl）
    /// 内容加载/可见时自动播放过渡动画，用作载入特效
    /// </summary>
    public class AduTransitioningContentControl : ContentControl
    {
        private FrameworkElement _contentPresenter;

        public AduTransitioningContentControl()
        {
            Loaded += TransitioningContentControl_Loaded;
            IsVisibleChanged += TransitioningContentControl_IsVisibleChanged;
        }

        public static readonly DependencyProperty TransitionModeProperty = DependencyProperty.Register(
            "TransitionMode", typeof(TransitionMode), typeof(AduTransitioningContentControl));

        public TransitionMode TransitionMode
        {
            get => (TransitionMode)GetValue(TransitionModeProperty);
            set
            {
                StartTransition();
                SetValue(TransitionModeProperty, value);
            }
        }

        public static readonly DependencyProperty TransitionStoryboardProperty = DependencyProperty.Register(
            "TransitionStoryboard", typeof(Storyboard), typeof(AduTransitioningContentControl), new PropertyMetadata(default(Storyboard)));

        public Storyboard TransitionStoryboard
        {
            get => (Storyboard)GetValue(TransitionStoryboardProperty);
            set => SetValue(TransitionStoryboardProperty, value);
        }

        private void TransitioningContentControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e) => StartTransition();

        private void TransitioningContentControl_Loaded(object sender, RoutedEventArgs e) => StartTransition();

        static AduTransitioningContentControl()
        {
            ElementBase.DefaultStyle<AduTransitioningContentControl>(DefaultStyleKeyProperty);
        }

        private void StartTransition()
        {
            if (Visibility != Visibility.Visible || _contentPresenter == null) return;

            ElementBase.GoToState(this, "InitTransition");
            if (TransitionStoryboard != null)
                TransitionStoryboard.Begin(_contentPresenter);
            else
                ElementBase.GoToState(this, $"{TransitionMode.ToString()}Transition");
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _contentPresenter = VisualTreeHelper.GetChild(this, 0) as FrameworkElement;
            if (_contentPresenter != null)
            {
                _contentPresenter.RenderTransformOrigin = new Point(0.5, 0.5);
                _contentPresenter.RenderTransform = new TransformGroup
                {
                    Children =
                    {
                        new ScaleTransform(),
                        new SkewTransform(),
                        new RotateTransform(),
                        new TranslateTransform()
                    }
                };
            }
        }
    }
}

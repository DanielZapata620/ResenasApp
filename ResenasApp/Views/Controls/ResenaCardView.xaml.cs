using System.Windows.Input;

namespace ResenasApp.Views.Controls
{
    public partial class ResenaCardView : ContentView
    {
        public static readonly BindableProperty LikeCommandProperty =
            BindableProperty.Create(nameof(LikeCommand), typeof(ICommand), typeof(ResenaCardView));

        public static readonly BindableProperty DislikeCommandProperty =
            BindableProperty.Create(nameof(DislikeCommand), typeof(ICommand), typeof(ResenaCardView));

        public static readonly BindableProperty EditarCommandProperty =
            BindableProperty.Create(nameof(EditarCommand), typeof(ICommand), typeof(ResenaCardView));

        public static readonly BindableProperty EliminarCommandProperty =
            BindableProperty.Create(nameof(EliminarCommand), typeof(ICommand), typeof(ResenaCardView));

        public ResenaCardView()
        {
            InitializeComponent();
        }

        public ICommand? LikeCommand
        {
            get => (ICommand?)GetValue(LikeCommandProperty);
            set => SetValue(LikeCommandProperty, value);
        }

        public ICommand? DislikeCommand
        {
            get => (ICommand?)GetValue(DislikeCommandProperty);
            set => SetValue(DislikeCommandProperty, value);
        }

        public ICommand? EditarCommand
        {
            get => (ICommand?)GetValue(EditarCommandProperty);
            set => SetValue(EditarCommandProperty, value);
        }

        public ICommand? EliminarCommand
        {
            get => (ICommand?)GetValue(EliminarCommandProperty);
            set => SetValue(EliminarCommandProperty, value);
        }
    }
}

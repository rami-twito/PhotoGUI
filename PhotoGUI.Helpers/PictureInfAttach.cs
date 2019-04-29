using System.Windows;
using System.Windows.Media;
using PhotosLoader.Data;

namespace PhotoGUI.Helpers
{
    public class PictureInfAttach
    {
        #region Image dependency property

        /// <summary>
        /// An attached dependency property which provides an
        /// <see cref="ImageSource" /> for arbitrary WPF elements.
        /// </summary>
        public static readonly DependencyProperty PictureInfAttachProperty;

        /// <summary>
        /// Gets the <see cref="ImageProperty"/> for a given
        /// <see cref="DependencyObject"/>, which provides an
        /// <see cref="ImageSource" /> for arbitrary WPF elements.
        /// </summary>
        public static PictureInf GetPictureInf(DependencyObject obj)
        {
            return (PictureInf)obj.GetValue(PictureInfAttachProperty);
        }

        /// <summary>
        /// Sets the attached <see cref="ImageProperty"/> for a given
        /// <see cref="DependencyObject"/>, which provides an
        /// <see cref="ImageSource" /> for arbitrary WPF elements.
        /// </summary>
        public static void SetPictureInf(DependencyObject obj, PictureInf value)
        {
            obj.SetValue(PictureInfAttachProperty, value);
        }

        #endregion

        static PictureInfAttach()
        {
            //register attached dependency property
            var metadata = new FrameworkPropertyMetadata((ImageSource)null);
            PictureInfAttachProperty = DependencyProperty.RegisterAttached("PictureInf",
                                                                typeof(PictureInf),
                                                                typeof(PictureInfAttach), metadata);
        }
    }
}

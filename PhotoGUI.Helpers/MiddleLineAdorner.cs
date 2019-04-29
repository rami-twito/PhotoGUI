namespace PhotoGUI.Helpers
{
    using System.Windows.Media;
    using System.Windows.Documents;
    using System.Windows;
    using System.Windows.Controls;
    public class MiddleLineAdorner : Adorner
    {
        // Be sure to call the base class constructor.
        public MiddleLineAdorner(UIElement adornedElement)
            : base(adornedElement)
        {
        }




        // A common way to implement an adorner's rendering behavior is to override the OnRender
        // method, which is called by the layout system as part of a rendering pass.
        protected override void OnRender(DrawingContext drawingContext)
        {

            Image image = AdornedElement as Image;

            Rect rectAroundImage = new Rect(new Size(image.ActualWidth, image.ActualHeight));


            // Some arbitrary drawing implements.
            SolidColorBrush renderBrush = new SolidColorBrush(Colors.Green);
            renderBrush.Opacity = 0.8;
            Pen renderPen = new Pen(new SolidColorBrush(Colors.Navy), 10);
            renderPen.DashStyle = DashStyles.Dash;
            //double renderRadius = 5.0;

            // Draw a circle at each corner.
            //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.TopLeft, renderRadius, renderRadius);
            //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.TopRight, renderRadius, renderRadius);
            //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.BottomLeft, renderRadius, renderRadius);
            //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.BottomRight, renderRadius, renderRadius);

            drawingContext.DrawLine(renderPen, new Point(image.ActualWidth / 2, 0), new Point(image.ActualWidth / 2, image.ActualHeight));

        }




    }
}
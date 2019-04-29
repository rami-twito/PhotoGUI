using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace WpfCustomContols
{
    public partial class NumericUpDown : System.Windows.Controls.UserControl
    {
        public static DependencyProperty ValueProperty;
        public static RoutedCommand _increaseCommand;
        public static RoutedCommand _decreaseCommand;


        static NumericUpDown()
        {
            _increaseCommand = new RoutedCommand("IncrementCommand", typeof(NumericUpDown));
            _decreaseCommand = new RoutedCommand("DecrementCommand", typeof(NumericUpDown));
            CommandManager.RegisterClassCommandBinding(typeof(NumericUpDown), new CommandBinding(_increaseCommand, OnIncreaseCommand,increaseCanExecute));
            CommandManager.RegisterClassInputBinding(typeof(NumericUpDown), new InputBinding(_increaseCommand, new KeyGesture(Key.Up)));
            CommandManager.RegisterClassCommandBinding(typeof(NumericUpDown), new CommandBinding(_decreaseCommand, OnIncreaseCommand, decreaseCanExecute));
            CommandManager.RegisterClassInputBinding(typeof(NumericUpDown), new InputBinding(_decreaseCommand, new KeyGesture(Key.Down))); 
            DependencyProperty.Register("Value", typeof(Int32), typeof(NumericUpDown),
                new FrameworkPropertyMetadata(1, new PropertyChangedCallback(OnValuePropertyChange)));
           
        }

        public Int32 Value
        {
            get { return (Int32)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        private static void OnIncreaseCommand(object sender, ExecutedRoutedEventArgs e)
        {
            NumericUpDown control = sender as NumericUpDown;
            if (control != null)
            {
                control.OnIncrease();
            }
        }
        private static void OnDecreaseCommand(object sender, ExecutedRoutedEventArgs e)
        {
            NumericUpDown control = sender as NumericUpDown;
            if (control != null)
            {
                control.OnDecrease();
            }
        }

        private static void increaseCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            NumericUpDown control = sender as NumericUpDown;
            if (control != null)
            {
                e.CanExecute = control.Value < 1000;
            }
        }
        private static void decreaseCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            NumericUpDown control = sender as NumericUpDown;
            if (control != null)
            {
                e.CanExecute = control.Value >= 0;
            }
        }

        protected virtual void OnIncrease()
        {
            Value++;
        }
        protected virtual void OnDecrease()
        {
            Value--;
        }

        private static void OnValuePropertyChange(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {

        }

        private void btnUpCommand_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnDownCommand_Click(object sender, RoutedEventArgs e)
        {

        }

    }
}

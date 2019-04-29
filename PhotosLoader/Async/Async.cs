using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Threading;

namespace PhotosLoader.Async
{


    /// <summary>
    /// DoEvents delegate.
    /// </summary>
    public delegate void DoEvents(object arg);

    /// <summary>
    /// Thread Dispatcher class.
    /// </summary>
    public class ThreadDispatcherUtility
    {
        #region Fields

        /// <summary>
        /// ThreadDispatcherUtility object.
        /// </summary>
        private static ThreadDispatcherUtility dispatcher;

        /// <summary>
        /// Dispatcher readonly object.
        /// </summary>
        private readonly Dispatcher uiDispatcher;

        #endregion

        #region Private Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadDispatcherUtility"/> class.
        /// </summary>
        private ThreadDispatcherUtility()
        {
            uiDispatcher = Dispatcher.CurrentDispatcher;
        }

        #endregion

        #region Singleton

        /// <summary>
        /// Gets the instance.
        /// </summary>
        /// <value>The instance.</value>

        public static ThreadDispatcherUtility Instance
        {
            get
            {
                if (dispatcher == null)
                    InitializeDispatcher();

                return dispatcher;

            }
        }

        /// <summary>
        /// Initializes the dispatcher.
        /// </summary>
        private static void InitializeDispatcher()
        {
            dispatcher = new ThreadDispatcherUtility();
        }

        #endregion

        #region Invoke Methods

        /// <summary>
        /// Begins the invoke.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="method">The method.</param>
        public virtual DispatcherOperation BeginInvoke(DispatcherPriority priority, Delegate method)
        {
            if (!uiDispatcher.HasShutdownStarted)
                return uiDispatcher.BeginInvoke(priority, method);
            return null;
        }

        /// <summary>
        /// Begins the invoke.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="method">The method.</param>
        /// <param name="arg">The arg.</param>
        public virtual DispatcherOperation BeginInvoke(DispatcherPriority priority, Delegate method, object arg)
        {
            if (!uiDispatcher.HasShutdownStarted)
                return uiDispatcher.BeginInvoke(priority, method, arg);
            return null;
        }

        /// <summary>
        /// Begins the invoke.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="method">The method.</param>
        /// <param name="arg">The arg.</param>
        /// <param name="param">The param.</param>
        public DispatcherOperation BeginInvoke(DispatcherPriority priority, Delegate method, object arg, params object[] param)
        {
            if (!uiDispatcher.HasShutdownStarted)
                return uiDispatcher.BeginInvoke(priority, method, arg, param);
            return null;
        }

        /// <summary>
        /// Begins the invoke.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="method">The method.</param>
        /// <param name="arg">The arg.</param>
        /// <param name="param">The param.</param>
        public DispatcherOperation BeginInvoke(DispatcherPriority priority, Delegate method, params object[] param)
        {
            if (!uiDispatcher.HasShutdownStarted)
                return uiDispatcher.BeginInvoke(method, priority, param);
            return null;
        }

        /// <summary>
        /// Begins the invoke.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="action">The action.</param>
        /// <param name="arg">The arg.</param>
        public DispatcherOperation BeginInvoke(DispatcherPriority priority, Func<object, object> action, object arg)
        {
            if (!uiDispatcher.HasShutdownStarted)
            {
                return uiDispatcher.BeginInvoke(priority, action, arg);
            }
            return null;
        }

        /// <summary>
        /// Begins the invoke.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="action">The action.</param>
        public DispatcherOperation BeginInvoke(DispatcherPriority priority, Action action)
        {
            if (!uiDispatcher.HasShutdownStarted)
            {
                return uiDispatcher.BeginInvoke(priority, action);
            }
            return null;

        }

        /// <summary>
        /// Invokes the specified priority.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="method">The method.</param>
        /// <param name="arg">The arg.</param>
        /// <param name="param">The param.</param>
        public virtual void Invoke(DispatcherPriority priority, Delegate method, object arg, params object[] param)
        {
            if (!uiDispatcher.HasShutdownStarted)
                uiDispatcher.Invoke(priority, method, arg, param);

        }

        /// <summary>
        /// Invokes the specified priority.
        /// </summary>/// <param name="priority">The priority.</param>
        /// <param name="method">The method.</param>
        /// <param name="arg">The arg.</param>
        public virtual void Invoke(DispatcherPriority priority, Delegate method, object arg)
        {
            if (!uiDispatcher.HasShutdownStarted)
            {
                if (arg == null)
                {
                    uiDispatcher.Invoke(priority, method);
                }
                else
                {
                    uiDispatcher.Invoke(priority, method, arg);
                }
            }

        }

        /// <summary>
        /// Invokes the specified priority.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="method">The method.</param>
        public virtual void Invoke(DispatcherPriority priority, Delegate method)
        {
            Invoke(priority, method, null);
        }

        /// <summary>
        /// Invokes the specified priority.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="action">The action.</param>
        /// <param name="arg">The arg.</param>
        public virtual void Invoke(DispatcherPriority priority, Action<object> action, object arg)
        {
            if (!uiDispatcher.HasShutdownStarted)
            {
                if (arg == null)
                {
                    uiDispatcher.Invoke(priority, action);
                }
                else
                {
                    uiDispatcher.Invoke(priority, action, arg);
                }
            }
        }

        /// <summary>
        /// Invokes the specified priority.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="action">The action.</param>
        public virtual void Invoke(DispatcherPriority priority, Action<object> action)
        {
            Invoke(priority, action, null);
        }

        #endregion

        #region DoEvents

        /// <summary>
        /// Does the events.
        /// </summary>
        public void DoEvents()
        {
            var frame = new DispatcherFrame();
            BeginInvoke(DispatcherPriority.Loaded, new DoEvents(arg =>
            {
                var f = arg as DispatcherFrame;
                if (f != null)
                    f.Continue = false;
            }
            ), frame);

            Dispatcher.PushFrame(frame);
        }

        #endregion
    }
}


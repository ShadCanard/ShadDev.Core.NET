using System;
using System.Windows;

namespace ShadDev.Core.NET.Infrastructure.Attributes
{
    /// <summary>
    /// Defines the width and the height of a Generic Window
    /// </summary>
    [System.AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class DisposableWindowAttribute : Attribute
    {
        readonly double width;
        readonly double height;
        readonly string title;
        readonly WindowStartupLocation startupLocation;

        public DisposableWindowAttribute(double Width = 800, 
                                    double Height = 450, 
                                    string Title = "Window", 
                                    WindowStartupLocation StartupLocation = WindowStartupLocation.CenterScreen
                                    )
        {
            width = Width;
            height = Height;
            title = Title;
            startupLocation = StartupLocation;
        }

        /// <summary>
        /// Desired Width
        /// </summary>
        public double Width { get { return width; } }

        /// <summary>
        /// Desired Height
        /// </summary>
        public double Height { get { return height; } }

        /// <summary>
        /// Window Title
        /// </summary>
        public string Title { get { return title; } }

        /// <summary>
        /// Window Startup Location
        /// </summary>
        public WindowStartupLocation StartupLocation { get { return startupLocation; } }

    }
}

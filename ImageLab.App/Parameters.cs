using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Media.Imaging;

namespace ImageLab.App
{
    internal class Parameters
    {
        public BitmapImage Src;
        IntPtr ptr;
        int width;
        int height;
        int bpp;

        
        public Parameters()
        {
            Src = new BitmapImage();
        }
    }
}

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using ScanbotSDK.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ScanbotSDK.Example.WinUI3
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        /*
         * A trial license key is required for evaluation or testing!
         * You can get a free "no-strings-attached" trial license.
         * Please use the trial license form on our website: https://scanbot.io/trial/
         * You will need to provide the following package ID of this
         * example app: "io.scanbot.example.sdk.barcode.windows"
         */
        private const string LICENSE_KEY = "jmUZFC1xUW+Yec5YfGZP5nPBEy2Zgt"
                                        + "+I5zEeoJP7G9d3lkP4RazrM/X6Y7Nu"
                                        + "pZyMCFGKpCcv6FER7mJHge94OorX71"
                                        + "geap0Mlht7bsJQ1v2aZ4GpSlMSd9RJ"
                                        + "z4w+O9kkwiurKVd/OdyxmiPSoRF87T"
                                        + "4PCUkNFIqX7SO5kTKF2gsf7gNYaW3r"
                                        + "y/ixDftNUDB3iZCOi0x4qjZqNVpv8J"
                                        + "Xwwp40VEVuwz4mBahYQWm4seRFhoz/"
                                        + "2homP0X/G7gglz+DjD/B1thlC6DPG7"
                                        + "cAuM0HxuyPsjUPdbltA8RMOpaYIhkI"
                                        + "Vnf1Oo8t5m20uxQFW7SDycLJoakuLK"
                                        + "SP+2jbj3kAJA==\nU2NhbmJvdFNESw"
                                        + "ppby5zY2FuYm90LmV4YW1wbGUuc2Rr"
                                        + "LmJhcmNvZGUud2luZG93cwoxNzczOT"
                                        + "Y0Nzk5CjgzODg2MDcKMTY=\n";

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            Barcode.BarcodeSDK.Initialize(LICENSE_KEY);
            m_window = new MainWindow();
            m_window.Activate();
        }

        private Window? m_window;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonPlatform.Native
{
    public class FujiCameraConstants
    {
        // DSC connect I/F
        public const int XSDK_DSC_IF_USB = 0x00000001;  // USB
        public const int XSDK_DSC_IF_WIFI_LOCAL = 0x00000010;  // Wi-Fi within local segment
        public const int XSDK_DSC_IF_WIFI_IP = 0x00000020;  // Wi-Fi specified IPv4 address

        // CameraMode
        public const int XSDK_DSC_MODE_TETHER = 0x0001;
        public const int XSDK_DSC_MODE_RAW = 0x0002;
        public const int XSDK_DSC_MODE_BR = 0x0004;
        public const int XSDK_DSC_MODE_WEBCAM = 0x0008;

    }
}

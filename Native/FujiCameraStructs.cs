using System;
using System.Runtime.InteropServices;

namespace CommonPlatform.Native
{
    /// <summary>
    /// 画像情報構造体
    /// </summary>
    public struct XSDK_ImageInfomation
    {
        public string strInternalName;  // file name
        public long lFormat;            // Image format
        public long lDataSize;          // Data size(file size)
        public long lImagePixHeight;    // Image pixel height
        public long lImagePixWidth;     // Image pixel width
        public long lImageBitDepth;     // Image bit depth
        public long lPreviewSize;       // Size of preview image
        public IntPtr hImage;           // XSDK_HANDLE hImage;
    }

    /// <summary>
    /// デバイス情報構造体
    /// </summary>
    public struct XSDK_DeviceInfomation
    {
        public string strVendor;        // The name of the camera vendor (e.g. “FUJIFILM”)
        public string strManufacturer;  // The name of the camera manufacturer (e.g. “FUJIFILM”)
        public string strProduct;       // The camera model name (e.g. “GFX100S”)
        public string strFirmware;      // The camera firmware version (e.g. “1.00”)
        public string strDeviceType;
        public string strSerialNo;      // The camera serial number
        public string strFramework;     // The interface type (“USB” or “Wi-Fi”)
        public byte bDeviceId;
        public string strDeviceName;    // A unique name set using XSDK_WriteDeviceName char strYNo[32];
        public string strYNo;           // Reserved
    }
}

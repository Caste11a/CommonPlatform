using System.Runtime.InteropServices;

namespace CommonPlatform.Native
{
    public static class FujiCameraNative
    {
        public enum RESULT
        {
            XSDK_COMPLETE = 0,
            XSDK_ERROR    = -1
        };

        #region XAPI.dll

        // クラス内部だけで利用するのでプロパティではなくフィールド変数のみ
        private static IntPtr _cameraHandle = IntPtr.Zero;

        /// <summary>
        /// MainのAPIライブラリ
        /// </summary>
        /// <returns></returns>
        [DllImport("XAPI.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int XSDK_Init(IntPtr hLib);
        //XSDK_APIENTRY XSDK_Init(LIB_HANDLE hLib);

        [DllImport("XAPI.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int XSDK_Exit();
        //XSDK_Exit(void );

        /// <summary>
        /// 利用可能なカメラを列挙し、接続されているカメラのリストを生成する。
        /// </summary>
        /// <param name="lInterface">インターフェースはBIT-ORを使って次のように定義されます</param>
        /// <param name="pInterface">lInterfaceのXSDK_DSC_IF_WIFI_IPがオンの場合、pInterfaceはターゲットカメラの検索場所を指定する。それ以外はNullを設定。</param>
        /// <param name="pDeviceName">検索対象となるデバイスの名前。利用可能なすべてのデバイスを列挙するにはNullを設定する。</param>
        /// <param name="plCount">検出したデバイスの数を返却する</param>
        [DllImport("XAPI.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int XSDK_Detect(int lInterface, byte[] pInterface, byte[] pDeviceName, out int plCount);
        //XSDK_Detect(long lInterface, LPSTR pInterface, LPSTR pDeviceName, long* plCount);

        /// <summary>
        /// デバイスとPC間のセッションを作成する
        /// </summary>
        /// <param name="pDevice">検出したデバイスのインデックス。ENUM:<number></param>
        /// <param name="phCamera">デバイスのハンドルを返却</param>
        /// <param name="plCameraMode">テザリング操作と互換性のあるカメラ機能のビットマップを返却</param>
        /// <param name="pOption">nullを設定</param>
        [DllImport("XAPI.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int XSDK_OpenEx(string pDevice, out IntPtr phCamera, out int plCameraMode, IntPtr? pOption);
        //XSDK_OpenEx(LPSTR pDevice, XSDK_HANDLE* phCamera, long* plCameraMode, void* pOption);

        [DllImport("XAPI.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int XSDK_Close(IntPtr hCamera);
        //XSDK_Close(XSDK_HANDLE hCamera);


        /// <summary>
        /// Gets the error details of the last called function.
        /// </summary>
        /// <param name="hCamera">カメラハンドル</param>
        /// <param name="plAPICode">呼び出した最新のAPIコード</param>
        /// <param name="plERRCode">エラーコード</param>
        /// <returns>成功/失敗</returns>
        [DllImport("XAPI.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int XSDK_GetErrorNumber(IntPtr hCamera, out int plAPICode, out int plERRCode);

        /// <summary>
        /// Gets information about the connected camera.
        /// </summary>
        /// <returns></returns>
        [DllImport("XAPI.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int XSDK_GetDeviceInfo(IntPtr hCamera, out XSDK_DeviceInfomation pDevInfo);


        /// <summary>
        /// カメラ内バッファの先頭から画像情報処理
        /// </summary>
        /// <param name="hCamera">カメラハンドル</param>
        /// <param name="pImgInfo">画像情報</param>
        [DllImport("XAPI.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int XSDK_ReadImageInfo(IntPtr hCamera, out XSDK_ImageInfomation pImgInfo);
        //XSDK_ReadImageInfo(XSDK_HANDLE hCamera, XSDK_ImageInformation* pImgInfo);

        /// <summary>
        /// カメラ内バッファの先頭からの低解像度画像取得処理（バッファからは削除なし）
        /// </summary>
        /// <param name="hCamera">カメラハンドル</param>
        /// <param name="pData">読み込み画像のバッファ</param>
        /// <param name="lDataSize">バイト数</param>
        [DllImport("XAPI.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int XSDK_ReadPreview(IntPtr hCamera, out byte[] pData, int lDataSize);
        //XSDK_ReadPreview(XSDK_HANDLE hCamera, unsigned char* pData, unsigned long lDataSize);

        /// <summary>
        /// カメラ内バッファの先頭から画像を取得取得処理（バッファから削除あり）
        /// </summary>
        /// <param name="hCamera">カメラハンドル</param>
        /// <param name="pData">読み込み画像のバッファ</param>
        /// <param name="lDataSize">バイト数</param>
        /// <returns></returns>
        [DllImport("XAPI.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int XSDK_ReadImage(IntPtr hCamera, out byte[] pData, int lDataSize);
        //XSDK_ReadImage(XSDK_HANDLE hCamera, unsigned char* pData, unsigned long lDataSize);

        #endregion

        #region FTLPTP.dll
        ///// <summary>
        ///// PTP通信制御
        ///// </summary>
        ///// <returns></returns>
        //[DllImport("FTLPTP.dll")]
        #endregion

        #region FTLPTP.dll
        ///// <summary>
        ///// Wi-fi経由PTP通信制御用
        ///// </summary>
        ///// <returns></returns>
        //[DllImport("FTLPTPIP.dll")]
        #endregion


        /// <summary>
        /// Initilaize Library
        /// </summary>
        /// <returns>成功/失敗を返却する</returns>
        public static int CallXsdkInit()
        {
            IntPtr hLib = IntPtr.Zero; // C++のNullに相当
            return XSDK_Init(hLib);
        }

        /// <summary>
        /// SDKの終了
        /// </summary>
        /// <returns>成功/失敗を返却する</returns>
        public static int CallXsdkExit()
        {
            return XSDK_Exit();
        }

        /// <summary>
        /// 接続デバイスの検出処理
        /// </summary>
        /// <returns></returns>
        public static int CallXsdkDetect(out int plCount)
        {
            // TODO:USB接続限定で記述しているためwifi接続などを加味する必要あり
            return XSDK_Detect(FujiCameraConstants.XSDK_DSC_IF_USB, null, null, out plCount);
        }

        /// <summary>
        /// セッション作成処理
        /// </summary>
        /// <param name="phCamera"></param>
        /// <param name="plCameraMode"></param>
        /// <returns></returns>
        public static int CallXsdkOpenEx(out int plCameraMode)
        {
            // TODO:検出機器の数が複数の場合
            return XSDK_OpenEx("ENUM:0", out _cameraHandle, out plCameraMode, null);
        }

        /// <summary>
        /// セッションを終了する
        /// </summary>
        public static int CallXsdkClose()
        {
            return XSDK_Close(_cameraHandle);
        }

        /// <summary>
        /// 最後に呼びだした関数の詳細取得処理
        /// </summary>
        /// <returns>成功/失敗</returns>
        public static int CallGetErrorNumber()
        {
            return XSDK_GetErrorNumber(_cameraHandle, out int apiCode, out int errCode);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static int CallXSDK_GetDeviceInfo()
        {
            return XSDK_GetDeviceInfo(_cameraHandle, out XSDK_DeviceInfomation pDevInfo);
        }


        /// <summary>
        /// カメラ内バッファの先頭から画像情報処理
        /// </summary>
        public static int CallXsdkReadImageInfo()
        {
            return XSDK_ReadImageInfo(_cameraHandle, out XSDK_ImageInfomation pImgInfo);
        }

        /// <summary>
        /// カメラ内バッファの先頭からの低解像度画像取得処理（バッファからは削除なし）
        /// </summary>
        public static int CallXsdkReadPreview()
        {
            byte[] pData = new byte[Byte.MaxValue];
            int lDataSize = 1024;

            return XSDK_ReadPreview(_cameraHandle, out pData, lDataSize);
        }

        /// <summary>
        /// カメラ内バッファの先頭から画像を取得取得処理（バッファから削除あり）
        /// </summary>
        public static int CallXsdkReadImage()
        {
            byte[] pData = new byte[Byte.MaxValue];
            int lDataSize = 1024;
            return XSDK_ReadImage(_cameraHandle, out pData, lDataSize);
        }
    }
}
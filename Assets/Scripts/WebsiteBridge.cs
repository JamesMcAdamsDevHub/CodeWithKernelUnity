public static class WebsiteBridge
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern void CodeWithKernelExitActivity();
#endif

    public static void ExitActivity()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        CodeWithKernelExitActivity();
#elif UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        UnityEngine.Application.Quit();
#endif
    }
}

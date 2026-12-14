using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace ItalianGame.Game.UI
{
    /// <summary>
    /// Shows a short native Android toast. Toasts don't exist in the Editor
    /// or other platforms, so there the message is logged instead.
    /// </summary>
    public static class AndroidToast
    {
        public static void Show(string message)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            // Toasts must be created on Android's UI thread, not Unity's.
            AndroidApplication.InvokeOnUIThread(() =>
            {
                using var toastClass = new AndroidJavaClass("android.widget.Toast");
                using var toast = toastClass.CallStatic<AndroidJavaObject>(
                    "makeText",
                    AndroidApplication.currentActivity,
                    message,
                    toastClass.GetStatic<int>("LENGTH_SHORT"));
                toast.Call("show");
            });
#else
            Debug.Log($"[Toast] {message}");
#endif
        }
    }
}

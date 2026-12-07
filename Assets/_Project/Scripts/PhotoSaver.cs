using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

/// <summary>
/// The "Then & Now" photo, step 4: saves the print to the phone's gallery as a JPEG and shares it.
///
/// Android: MediaStore (Pictures/The Arch of Time), which needs no permission from Android 10 (the app's minimum);
/// the file stays hidden from the gallery (IS_PENDING) until it is written. Sharing sends that content:// address
/// to Android's share sheet, so no FileProvider is needed. Own code through AndroidJavaObject, no plugin.
/// Editor: the JPEG goes to the app's files folder (Photos), and sharing only logs.
/// </summary>
public static class PhotoSaver
{
    const int JpegQuality = 90;
    const string Folder = "Pictures/The Arch of Time";
    const string MimeType = "image/jpeg";

    /// <summary>
    /// Encodes the picture (off the main thread) and saves it; then calls done with where it went (a content://
    /// address on Android, a file path in the Editor), or null if it couldn't be saved. The pixels are copied at
    /// once: the caller may destroy the texture after this call.
    /// </summary>
    public static IEnumerator Save(Texture2D picture, Action<string> done)
    {
        if (picture == null)
        {
            done?.Invoke(null);
            yield break;
        }
        byte[] raw = picture.GetRawTextureData();
        GraphicsFormat format = picture.graphicsFormat;
        uint width = (uint)picture.width, height = (uint)picture.height;
        float started = Time.realtimeSinceStartup;
        var encoding = Task.Run(() => ImageConversion.EncodeArrayToJPG(raw, format, width, height, 0, JpegQuality));
        while (!encoding.IsCompleted) yield return null;
        if (encoding.IsFaulted || encoding.Result == null || encoding.Result.Length == 0)
        {
            string reason = encoding.Exception?.GetBaseException().Message;
            Debug.LogWarning($"[PhotoSaver] The JPEG could not be made: {reason}");
            done?.Invoke(null);
            yield break;
        }

        byte[] jpeg = encoding.Result;
        string name = $"TheArchOfTime-{DateTime.Now:yyyyMMdd-HHmmss}.jpg";
        string where = Write(jpeg, name);
        if (where != null)
            Debug.Log($"[PhotoSaver] Saved {name}: {jpeg.Length / 1024} KB, " +
                      $"{(Time.realtimeSinceStartup - started) * 1000f:0} ms");
        done?.Invoke(where);
    }

    /// <summary>Opens Android's share sheet for a saved picture (the address Save gave).</summary>
    public static bool Share(string where, string title)
    {
        if (string.IsNullOrEmpty(where)) return false;
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using var uriClass = new AndroidJavaClass("android.net.Uri");
            using var uri = uriClass.CallStatic<AndroidJavaObject>("parse", where);
            using var intent = new AndroidJavaObject("android.content.Intent", "android.intent.action.SEND");
            intent.Call<AndroidJavaObject>("setType", MimeType).Dispose();
            intent.Call<AndroidJavaObject>("putExtra", "android.intent.extra.STREAM", uri).Dispose();
            using (var clipClass = new AndroidJavaClass("android.content.ClipData"))
            using (var clip = clipClass.CallStatic<AndroidJavaObject>("newRawUri", "", uri))
                intent.Call("setClipData", clip);
            intent.Call<AndroidJavaObject>("addFlags", 1).Dispose(); // FLAG_GRANT_READ_URI_PERMISSION
            using var intentClass = new AndroidJavaClass("android.content.Intent");
            using var chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, title);
            using var activity = CurrentActivity();
            activity.Call("startActivity", chooser);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[PhotoSaver] Could not open the share sheet: {e.Message}");
            return false;
        }
#else
        Debug.Log($"[PhotoSaver] Share (Editor: no share sheet): {where}");
        return true;
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    static string Write(byte[] jpeg, string name)
    {
        AndroidJavaObject resolver = null, uri = null;
        try
        {
            using var activity = CurrentActivity();
            resolver = activity.Call<AndroidJavaObject>("getContentResolver");
            using var mediaClass = new AndroidJavaClass("android.provider.MediaStore$Images$Media");
            using var collection = mediaClass.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI");
            using var values = new AndroidJavaObject("android.content.ContentValues");
            values.Call("put", "_display_name", name);
            values.Call("put", "mime_type", MimeType);
            values.Call("put", "relative_path", Folder);
            using (var pending = new AndroidJavaObject("java.lang.Integer", 1))
                values.Call("put", "is_pending", pending);
            uri = resolver.Call<AndroidJavaObject>("insert", collection, values);
            if (uri == null)
            {
                Debug.LogWarning("[PhotoSaver] The gallery refused a new picture.");
                return null;
            }

            using (var stream = resolver.Call<AndroidJavaObject>("openOutputStream", uri))
            {
                var bytes = new sbyte[jpeg.Length];
                Buffer.BlockCopy(jpeg, 0, bytes, 0, jpeg.Length);
                stream.Call("write", bytes);
                stream.Call("close");
            }

            values.Call("clear");
            using (var done = new AndroidJavaObject("java.lang.Integer", 0))
                values.Call("put", "is_pending", done);
            CallWithNoSelection(resolver, "update",
                "(Landroid/net/Uri;Landroid/content/ContentValues;Ljava/lang/String;[Ljava/lang/String;)I", uri, values);
            string where = uri.Call<string>("toString");
            uri.Dispose();
            uri = null;
            return where;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[PhotoSaver] Could not save to the gallery: {e.Message}");
            if (resolver != null && uri != null)
            {
                try
                {
                    CallWithNoSelection(resolver, "delete", "(Landroid/net/Uri;Ljava/lang/String;[Ljava/lang/String;)I",
                        uri, null);
                }
                catch (Exception) { }
            }
            return null;
        }
        finally
        {
            uri?.Dispose();
            resolver?.Dispose();
        }
    }

    // ContentResolver.update / delete with a null selection and null selection arguments: called through raw JNI,
    // because AndroidJavaObject can't pick an overload from null arguments.
    static int CallWithNoSelection(AndroidJavaObject resolver, string method, string signature,
        AndroidJavaObject uri, AndroidJavaObject values)
    {
        IntPtr id = AndroidJNIHelper.GetMethodID(resolver.GetRawClass(), method, signature);
        var args = values != null
            ? new jvalue[] { new() { l = uri.GetRawObject() }, new() { l = values.GetRawObject() },
                new() { l = IntPtr.Zero }, new() { l = IntPtr.Zero } }
            : new jvalue[] { new() { l = uri.GetRawObject() }, new() { l = IntPtr.Zero }, new() { l = IntPtr.Zero } };
        int result = AndroidJNI.CallIntMethod(resolver.GetRawObject(), id, args);
        if (AndroidJNI.ExceptionOccurred() != IntPtr.Zero)
        {
            AndroidJNI.ExceptionClear();
            throw new Exception($"ContentResolver.{method} failed");
        }
        return result;
    }

    static AndroidJavaObject CurrentActivity()
    {
        using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        return player.GetStatic<AndroidJavaObject>("currentActivity");
    }
#else
    static string Write(byte[] jpeg, string name)
    {
        try
        {
            string folder = Path.Combine(Application.persistentDataPath, "Photos");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, name);
            File.WriteAllBytes(path, jpeg);
            return path;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[PhotoSaver] Could not save the picture: {e.Message}");
            return null;
        }
    }
#endif
}

using AOT;
using System.Runtime.InteropServices;
using System;
using Debug = UnityEngine.Debug;

namespace VRT.NativeLibraries.Webrtc
{
    /// <summary>
    /// Receive counters of one stream (a tile of a client, or a client's audio), cumulative since initialize()
    /// (jvdrhoof/WebRTCConnector#14). Same layout as struct receive_stats in the connector's plugin.h: fields are
    /// only ever added at the end. Create one with Create(), which sets struct_size.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct receive_stats
    {
        public UInt32 struct_size;
        public UInt32 reserved;
        public UInt64 packets;            // packets received from the peer
        public UInt64 bytes;              // bytes in those packets
        public UInt64 frames_complete;    // frames of which all packets arrived
        public UInt64 frames_incomplete;  // some packets arrived; discarded when a newer frame was complete
        public UInt64 frames_missing;     // no packet arrived (gaps in the frame numbers)
        public UInt64 frames_skipped;     // complete, but replaced by a newer one before the reader asked
        public UInt64 frames_late;        // complete, but older than a frame the reader already took
        public UInt64 packets_rejected;   // malformed, not fitting their frame, or duplicates; not used (also counted in packets)

        public static receive_stats Create()
        {
            return new receive_stats { struct_size = (UInt32)Marshal.SizeOf<receive_stats>() };
        }
    }

    public unsafe class WebRTCConnectorPinvoke
    {
        /// <summary>
        /// The connector API version this wrapper is written for (jvdrhoof/WebRTCConnector#16). initialize() passes
        /// it by default: the version check is between this wrapper and the native library, which the caller
        /// needn't know about. The connector accepts the same major version with a minor version that isn't
        /// higher than its own.
        /// </summary>
        public const string api_version = "1.1";

        // Create string param callback delegate
        public delegate void debugCallback(IntPtr request, int console_level, int color, int size);

        enum Color { red, green, blue, black, white, yellow, orange };

        [MonoPInvokeCallback(typeof(debugCallback))]
        static void OnDebugCallback(IntPtr message, int console_level, int color, int size)
        {
            // Ptr to string
            string debug_string;
            try {
                debug_string = Marshal.PtrToStringAnsi(message, size);
            }
            catch(ArgumentException) {
                debug_string = $"OnDebugCallback: Marshal.PtrToStringAnsi() raised an exception (string size={size})";
            }
            // Add specified color
            debug_string = $"WebRTCConnectorPinvoke: <color={((Color)color).ToString()}>{debug_string}</color>";
            // Output the message
            if (console_level == 0)
            {
                Debug.Log(debug_string);
            } else if (console_level == 1)
            {
                Debug.LogWarning(debug_string);
            } else
            {
                Debug.LogError(debug_string);
            }
        }

        public static void ConfigureDebug(string logFileDirectory, int debugLevel)
        {
            Debug.Log($"WebRTCConnector: Installing message callback");
            WebRTCConnectorPinvoke.RegisterDebugCallback(OnDebugCallback);
            WebRTCConnectorPinvoke.set_logging(logFileDirectory, debugLevel);
        }
        
        // Logging in Unity
        [DllImport("WebRTCConnector")]
        public static extern void set_logging(string log_directory, int logLevel);
        [DllImport("WebRTCConnector", CallingConvention = CallingConvention.Cdecl)]
        public static extern void RegisterDebugCallback(debugCallback cb);

        // Initialization and cleanup
        [DllImport("WebRTCConnector")]
        public static extern int initialize(string ip_send, UInt32 port_send, string ip_recv, UInt32 port_recv,
            UInt32 number_of_tiles, UInt32 client_id, string api_version = WebRTCConnectorPinvoke.api_version);
        [DllImport("WebRTCConnector")]
        public static extern void clean_up();

        // Video data
        [DllImport("WebRTCConnector")]
        public static extern int send_tile(byte* data, UInt32 size, UInt32 tile_number, UInt32 quality);
        [DllImport("WebRTCConnector")]
        public static extern int get_tile_size(UInt32 client_id, UInt32 tile_number);
        [DllImport("WebRTCConnector")]
        public static extern void retrieve_tile(byte* buffer, UInt32 size, UInt32 client_id, UInt32 tile_number);

        // Audio data
        [DllImport("WebRTCConnector")]
        public static extern int send_audio(byte* data, UInt32 size);
        [DllImport("WebRTCConnector")]
        public static extern int get_audio_size(UInt32 client_id);
        [DllImport("WebRTCConnector")]
        public static extern void retrieve_audio(byte* buffer, UInt32 size, UInt32 client_id);

        // Control messages (e.g., quality decision-making)
        [DllImport("WebRTCConnector")]
        public static extern int send_control_packet(byte* data, UInt32 size);

        // Whether the Golang peer is ready; until then send_tile(), send_audio() and send_control_packet() refuse
        // data (API 1.1, jvdrhoof/WebRTCConnector#15). Returns 1 when ready, 0 when not (or not initialized).
        [DllImport("WebRTCConnector")]
        public static extern int is_peer_ready();

        // Receive counters (API 1.1, jvdrhoof/WebRTCConnector#14). Pass a receive_stats made with
        // receive_stats.Create(). Return 0, or -1 if not initialized or nothing of that stream has arrived yet.
        [DllImport("WebRTCConnector")]
        public static extern int get_tile_receive_stats(UInt32 client_id, UInt32 tile_number, ref receive_stats stats);
        [DllImport("WebRTCConnector")]
        public static extern int get_audio_receive_stats(UInt32 client_id, ref receive_stats stats);
    }
}

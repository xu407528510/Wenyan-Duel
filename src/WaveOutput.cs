using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Wenyan
{
    internal sealed class WaveOutput : IDisposable
    {
        private const uint DefaultDevice = 0xffffffff;
        private const uint EventCallback = 0x00050000;
        private const uint HeaderDone = 0x00000001;
        private static readonly uint HeaderSize = (uint)Marshal.SizeOf(typeof(WaveHeader));
        private readonly AutoResetEvent wake = new AutoResetEvent(false);
        private readonly Func<short[], bool> fill;
        private readonly Thread worker;
        private IntPtr device;
        private volatile bool stopping;
        public volatile bool Available;

        public WaveOutput(int sampleRate, Func<short[], bool> fill)
        {
            this.fill = fill;
            var format = new WaveFormat
            {
                Format = 1, Channels = 2, SamplesPerSecond = (uint)sampleRate,
                BytesPerSecond = (uint)sampleRate * 4, BlockAlign = 4, BitsPerSample = 16
            };
            if (waveOutOpen(out device, DefaultDevice, ref format, wake.SafeWaitHandle.DangerousGetHandle(),
                IntPtr.Zero, EventCallback) != 0)
                return;
            Available = true;
            var samples = new short[sampleRate / 35 * 2];
            worker = new Thread(delegate() { Stream(samples); }) { IsBackground = true, Name = "Quiz audio" };
            worker.Start();
        }

        public void Signal()
        {
            wake.Set();
        }

        private void Stream(short[] samples)
        {
            var buffers = new[] { new AudioBuffer(samples.Length), new AudioBuffer(samples.Length), new AudioBuffer(samples.Length) };
            try
            {
                foreach (var buffer in buffers)
                {
                    if (waveOutPrepareHeader(device, buffer.Header, HeaderSize) != 0)
                        return;
                    buffer.Prepared = true;
                }
                while (!stopping)
                {
                    foreach (var buffer in buffers)
                    {
                        if (buffer.Queued && (Marshal.ReadInt32(buffer.Header, WaveHeader.FlagsOffset) & HeaderDone) == 0)
                            continue;
                        if (!fill(samples))
                            break;
                        Marshal.Copy(samples, 0, buffer.Data, samples.Length);
                        if (waveOutWrite(device, buffer.Header, HeaderSize) != 0)
                            return;
                        buffer.Queued = true;
                    }
                    wake.WaitOne();
                }
            }
            finally
            {
                Available = false;
                waveOutReset(device);
                foreach (var buffer in buffers)
                {
                    if (buffer.Prepared)
                        waveOutUnprepareHeader(device, buffer.Header, HeaderSize);
                    buffer.Dispose();
                }
                waveOutClose(device);
            }
        }

        public void Dispose()
        {
            stopping = true;
            Signal();
            if (worker != null)
                worker.Join();
            wake.Dispose();
        }

        [StructLayout(LayoutKind.Sequential, Pack = 2)]
        private struct WaveFormat
        {
            public ushort Format, Channels;
            public uint SamplesPerSecond, BytesPerSecond;
            public ushort BlockAlign, BitsPerSample, ExtraSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WaveHeader
        {
            public IntPtr Data;
            public uint Length, Recorded;
            public UIntPtr User;
            public uint Flags, Loops;
            public IntPtr Next;
            public UIntPtr Reserved;

            public static readonly int FlagsOffset = Marshal.OffsetOf(typeof(WaveHeader), "Flags").ToInt32();
        }

        private sealed class AudioBuffer : IDisposable
        {
            public readonly IntPtr Data;
            public readonly IntPtr Header;
            public bool Prepared;
            public bool Queued;

            public AudioBuffer(int sampleCount)
            {
                uint length = (uint)sampleCount * sizeof(short);
                Data = Marshal.AllocHGlobal((int)length);
                Header = Marshal.AllocHGlobal((int)HeaderSize);
                Marshal.StructureToPtr(new WaveHeader { Data = Data, Length = length }, Header, false);
            }

            public void Dispose()
            {
                Marshal.FreeHGlobal(Header);
                Marshal.FreeHGlobal(Data);
            }
        }

        [DllImport("winmm.dll")]
        private static extern uint waveOutOpen(out IntPtr device, uint deviceId, ref WaveFormat format, IntPtr callback, IntPtr instance, uint flags);
        [DllImport("winmm.dll")]
        private static extern uint waveOutPrepareHeader(IntPtr device, IntPtr header, uint size);
        [DllImport("winmm.dll")]
        private static extern uint waveOutWrite(IntPtr device, IntPtr header, uint size);
        [DllImport("winmm.dll")]
        private static extern uint waveOutReset(IntPtr device);
        [DllImport("winmm.dll")]
        private static extern uint waveOutUnprepareHeader(IntPtr device, IntPtr header, uint size);
        [DllImport("winmm.dll")]
        private static extern uint waveOutClose(IntPtr device);
    }
}

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace GA
{
	public static class PlatformProfiler
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public readonly struct ScopedSample : IDisposable
		{
			public ScopedSample(string name)
			{
			}

			public void Dispose()
			{
			}
		}

		public static ScopedSample Scoped(string name)
		{
			return new ScopedSample(name);
		}

		[Conditional("GA_PROFILER")]
		public static void Begin(string name)
		{
		}

		[Conditional("GA_PROFILER")]
		public static void End(string name)
		{
		}

		[Conditional("GA_PROFILER")]
		public static void TickFrame()
		{
		}

		[Conditional("GA_PROFILER")]
		public static void LogMemory()
		{
		}

		[Conditional("GA_PROFILER")]
		public static void LogReport()
		{
		}

		[Conditional("GA_PROFILER")]
		public static void Reset()
		{
		}
	}
}

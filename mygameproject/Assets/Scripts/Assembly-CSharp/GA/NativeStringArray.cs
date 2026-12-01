using System;
using System.Runtime.InteropServices;

namespace GA
{
	public static class NativeStringArray
	{
		public static IntPtr ToNative(string[] strings, out IntPtr[] stringPtrs)
		{
			if (strings == null || strings.Length == 0)
			{
				stringPtrs = Array.Empty<IntPtr>();
				return IntPtr.Zero;
			}
			stringPtrs = new IntPtr[strings.Length];
			for (int i = 0; i < strings.Length; i++)
			{
				stringPtrs[i] = Marshal.StringToHGlobalAnsi(strings[i]);
			}
			IntPtr intPtr = Marshal.AllocHGlobal(IntPtr.Size * strings.Length);
			Marshal.Copy(stringPtrs, 0, intPtr, strings.Length);
			return intPtr;
		}

		public static void Free(IntPtr arrayPtr, IntPtr[] stringPtrs)
		{
			if (stringPtrs != null)
			{
				for (int i = 0; i < stringPtrs.Length; i++)
				{
					if (stringPtrs[i] != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(stringPtrs[i]);
					}
				}
			}
			if (arrayPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(arrayPtr);
			}
		}
	}
}

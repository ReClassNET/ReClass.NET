using System;
using System.Collections.Generic;
using fartclassNET.Extensions;

namespace fartclassNET.Util
{
	public class IntPtrComparer : IComparer<IntPtr>
	{
		public static IntPtrComparer Instance { get; } = new IntPtrComparer();

		public int Compare(IntPtr x, IntPtr y)
		{
			return x.CompareTo(y);
		}
	}
}

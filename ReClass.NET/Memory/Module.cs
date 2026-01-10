using System;

namespace fartclassNET.Memory
{
	public class Module
	{
		public IntPtr Start { get; set; }
		public IntPtr End { get; set; }
		public IntPtr Size { get; set; }
		public string Name { get; set; }
		public string Path { get; set; }
	}
}

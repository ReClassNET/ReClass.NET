using System;
using fartclassNET.Memory;

namespace fartclassNET.AddressParser
{
	public interface IExecutor
	{
		IntPtr Execute(IExpression expression, IProcessReader processReader);
	}
}

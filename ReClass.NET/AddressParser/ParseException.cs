using System;

namespace fartclassNET.AddressParser
{
	public class ParseException : Exception
	{
		public ParseException(string message)
			: base(message)
		{

		}
	}
}

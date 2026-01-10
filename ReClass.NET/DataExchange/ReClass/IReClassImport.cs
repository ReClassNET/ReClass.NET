using System;
using System.Diagnostics.Contracts;
using fartclassNET.Logger;

namespace fartclassNET.DataExchange.fartclass
{
	[ContractClass(typeof(fartclassImportContract))]
	public interface IfartclassImport
	{
		void Load(string filePath, ILogger logger);
	}

	[ContractClassFor(typeof(IfartclassImport))]
	internal abstract class fartclassImportContract : IfartclassImport
	{
		public void Load(string filePath, ILogger logger)
		{
			Contract.Requires(filePath != null);
			Contract.Requires(logger != null);

			throw new NotImplementedException();
		}
	}
}

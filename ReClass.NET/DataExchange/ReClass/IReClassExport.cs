using System.Diagnostics.Contracts;
using System.IO;
using fartclassNET.Logger;

namespace fartclassNET.DataExchange.fartclass
{
	[ContractClass(typeof(fartclassExportContract))]
	public interface IfartclassExport
	{
		void Save(string filePath, ILogger logger);

		void Save(Stream output, ILogger logger);
	}

	[ContractClassFor(typeof(IfartclassExport))]
	internal abstract class fartclassExportContract : IfartclassExport
	{
		public void Save(string filePath, ILogger logger)
		{
			Contract.Requires(filePath != null);
			Contract.Requires(logger != null);
		}

		public void Save(Stream output, ILogger logger)
		{
			Contract.Requires(output != null);
			Contract.Requires(logger != null);
		}
	}
}

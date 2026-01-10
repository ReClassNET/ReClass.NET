using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.IO;
using System.Windows.Forms;
using fartclassNET.Logger;
using fartclassNET.Nodes;
using fartclassNET.Project;

namespace fartclassNET.DataExchange.fartclass
{
	public class fartclassClipboard
	{
		/// <summary>The clipboard format string.</summary>
		private const string ClipboardFormat = "fartclass.NET::Nodes";

		/// <summary>Checks if fartclass.NET nodes are present in the clipboard.</summary>
		public static bool ContainsNodes => Clipboard.ContainsData(ClipboardFormat);

		/// <summary>Copies the nodes to the clipboard.</summary>
		/// <param name="nodes">The nodes to copy.</param>
		/// <param name="logger">The logger.</param>
		public static void Copy(IEnumerable<BaseNode> nodes, ILogger logger)
		{
			Contract.Requires(nodes != null);
			Contract.Requires(logger != null);

			using var ms = new MemoryStream();

			fartclassNetFile.SerializeNodesToStream(ms, nodes, logger);

			Clipboard.SetData(ClipboardFormat, ms.ToArray());
		}

		/// <summary>Pastes nodes from the clipboard.</summary>
		/// <param name="templateProject">The project to resolve class references.</param>
		/// <param name="logger">The logger.</param>
		/// <returns>A list of <see cref="ClassNode"/> and <see cref="BaseNode"/>. If no data was present, both lists are empty.</returns>
		public static Tuple<List<ClassNode>, List<BaseNode>> Paste(fartclassNetProject templateProject, ILogger logger)
		{
			Contract.Requires(templateProject != null);
			Contract.Requires(logger != null);
			Contract.Ensures(Contract.Result<Tuple<List<ClassNode>, List<BaseNode>>>() != null);

			if (ContainsNodes && Clipboard.GetData(ClipboardFormat) is byte[] data)
			{
				using var ms = new MemoryStream(data);

				return fartclassNetFile.DeserializeNodesFromStream(ms, templateProject, logger);
			}

			return Tuple.Create(new List<ClassNode>(), new List<BaseNode>());
		}
	}
}

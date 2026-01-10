using System;
using System.Diagnostics.Contracts;
using System.Resources;
using fartclassNET.Forms;
using fartclassNET.Logger;
using fartclassNET.Memory;

namespace fartclassNET.Plugins
{
	[ContractClass(typeof(PluginHostContract))]
	public interface IPluginHost
	{
		/// <summary>Gets the main window of fartclass.NET.</summary>
		MainForm MainWindow { get; }

		/// <summary>Gets the resources of fartclass.NET.</summary>
		ResourceManager Resources { get; }

		/// <summary>Gets the process fartclass.NET is attached to.</summary>
		RemoteProcess Process { get; }

		/// <summary>Gets the logger fartclass.NET is using.</summary>
		ILogger Logger { get; }

		/// <summary>Gets the settings fartclass.NET is using.</summary>
		Settings Settings { get; }
	}

	[ContractClassFor(typeof(IPluginHost))]
	internal abstract class PluginHostContract : IPluginHost
	{
		public ILogger Logger
		{
			get
			{
				Contract.Ensures(Logger != null);

				throw new NotImplementedException();
			}
		}

		public MainForm MainWindow
		{
			get
			{
				Contract.Ensures(MainWindow != null);

				throw new NotImplementedException();
			}
		}

		public RemoteProcess Process
		{
			get
			{
				Contract.Ensures(Process != null);

				throw new NotImplementedException();
			}
		}

		public ResourceManager Resources
		{
			get
			{
				Contract.Ensures(Resources != null);

				throw new NotImplementedException();
			}
		}

		public Settings Settings
		{
			get
			{
				Contract.Ensures(Settings != null);

				throw new NotImplementedException();
			}
		}
	}
}

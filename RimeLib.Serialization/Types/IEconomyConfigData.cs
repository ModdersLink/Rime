///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// EconomyConfigData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IEconomyConfigData :
		IAsset
	{
		/// <remarks>
		/// DefaultContainer: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "_inventory" in Glacier, "" in Kingston.<br/>
		/// </remarks>
		string DefaultContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExportPath: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "Persistence/PersistenceCatalog.json" in Glacier, Kingston.<br/>
		/// </remarks>
		string ExportPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasContainersEnabled: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool HasContainersEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasExchangeEnabled: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool HasExchangeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

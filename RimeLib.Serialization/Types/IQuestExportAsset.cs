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
	/// QuestExportAsset, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IQuestExportAsset :
		IAsset
	{
		/// <remarks>
		/// QuestServiceProducts: 'QuestServiceProduct[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IQuestServiceProduct> QuestServiceProducts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIExportPath: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "Persistence/QuestUiExport.json" in Glacier.<br/>
		/// </remarks>
		string UIExportPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExportPath: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "Persistence/QuestExport.json" in Glacier, Kingston.<br/>
		/// </remarks>
		string ExportPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

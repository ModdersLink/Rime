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
	/// DynamicContentExtraSpawnData, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IDynamicContentExtraSpawnData :
		IDataContainer
	{
		/// <remarks>
		/// AssetBundleRefs: 'BlueprintBundleReference[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IBlueprintBundleReference> AssetBundleRefs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

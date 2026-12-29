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
	/// BFUICodexConfigData, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IBFUICodexConfigData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Categories: 'BFUICodexCategory[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IBFUICodexCategory?> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BFUICodexConfigDataAggregateReference: 'PackedEnumerationInt' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Item: null } in Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt BFUICodexConfigDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

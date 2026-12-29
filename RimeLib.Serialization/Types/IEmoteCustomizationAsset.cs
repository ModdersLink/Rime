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
	/// EmoteCustomizationAsset, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IEmoteCustomizationAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DefaultConfigs: 'EmoteSlot[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IEmoteSlot> DefaultConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalConfigs: 'EmoteConfig[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IEmoteConfig?> AdditionalConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// SwarmSharedShadowsSettings, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISwarmSharedShadowsSettings :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ShadowParts: 'SwarmShadowAppearanceItem[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ISwarmShadowAppearanceItem> ShadowParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

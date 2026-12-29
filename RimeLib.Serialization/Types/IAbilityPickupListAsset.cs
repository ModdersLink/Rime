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
	/// AbilityPickupListAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAbilityPickupListAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Abilities: 'PlayerAbilityAssetBase[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPlayerAbilityAssetBase?> Abilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

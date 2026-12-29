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
	/// BFSPSoldierProxyEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// Default of LogicReferenceObjectData.LocalPlayerId: 0 in Glacier.<br/>
	/// </remarks>
	public interface IBFSPSoldierProxyEntityData :
		IBFSPProxyEntityData
	{
		/// <remarks>
		/// PredefinedCustomizationAssetData: 'PredefinedSoldierCustomizationAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IPredefinedSoldierCustomizationAsset? PredefinedCustomizationAssetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedWeaponIndex: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		int ForcedWeaponIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLocalPlayerCharacter: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseLocalPlayerCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

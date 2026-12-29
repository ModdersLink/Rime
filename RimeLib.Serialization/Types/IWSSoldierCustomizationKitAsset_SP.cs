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
	/// WSSoldierCustomizationKitAsset_SP, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSSoldierCustomizationKitAsset_SP :
		IWSSoldierCustomizationKitAsset
	{
		/// <remarks>
		/// KitID: 'Kit_ID_Player' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { ID: -1 } in Walrus.<br/>
		/// </remarks>
		IKit_ID_Player KitID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Faction: 'WSPlayerCampaignFaction' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		WSPlayerCampaignFaction Faction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

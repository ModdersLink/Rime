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
	/// ItemPartPartyMemberRuntimeAppearance, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IItemPartPartyMemberRuntimeAppearance
	{
		/// <remarks>
		/// AppearanceRuntimeRef: 'ItemBlueprintRuntimeRef' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { DelayLoadBundleHash: 0, Material: { Packed: 0 }, Sound: null, BodyFallSound: null, OnDisplayTimelines: null } in DAI.<br/>
		/// </remarks>
		IItemBlueprintRuntimeRef AppearanceRuntimeRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppearanceID: 'ItemPartyMemberAppearanceIDStruct' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { PartyMemberID: 0, Gender: 0, PartyMemberClassTypeID: 0, ItemRaceID: 0 } in DAI.<br/>
		/// </remarks>
		IItemPartyMemberAppearanceIDStruct AppearanceID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

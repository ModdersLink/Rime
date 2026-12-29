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
	/// PVZVisualUnlockAsset, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZVisualUnlockAsset :
		IVisualUnlockAsset
	{
		/// <remarks>
		/// BoneToAttachEffect: 'GameplayBones' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: -1 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		GameplayBones BoneToAttachEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Layer: 'CustomizationLayer' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 5 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		CustomizationLayer Layer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayersMask: 'CustomizationLayer[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<CustomizationLayer> LayersMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetIds: 'VisualUnlockSetId[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<VisualUnlockSetId> SetIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

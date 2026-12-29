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
	/// RaceCharacterInfoAsset, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IRaceCharacterInfoAsset :
		IUniqueIdAsset
	{
		/// <remarks>
		/// Rig: 'RaceCharacterRig' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		RaceCharacterRig Rig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultVehicle: 'ItemData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IItemData? DefaultVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameIds: 'CString[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<string> NameIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultVehicleTemplate: 'ItemData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IItemData? DefaultVehicleTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueprintBundleId: 'BlueprintBundleId' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Id: 0 } in Roboto.<br/>
		/// </remarks>
		IBlueprintBundleId BlueprintBundleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// VehicleWeaponDatabaseEntityData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IVehicleWeaponDatabaseEntityData :
		IEntityData
	{
		/// <remarks>
		/// WeaponBlueprintReferencePairs: 'VehicleWeaponBlueprintReferencePair[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IVehicleWeaponBlueprintReferencePair> WeaponBlueprintReferencePairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleWeaponAssignments: 'VehicleWeaponAssignment[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IVehicleWeaponAssignment> VehicleWeaponAssignments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

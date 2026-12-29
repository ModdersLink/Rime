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
	/// BlockVehicleDeployEntityData, declared in Glacier, Incom, Kingston, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IBlockVehicleDeployEntityData :
		IEntityData
	{
		/// <remarks>
		/// Position: 'Vec3' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston, { x: 0.0, y: 0.0, z: 0.0 } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleDeploymentUnlocksIdsToBlock: 'UInt32[]' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<uint> VehicleDeploymentUnlocksIdsToBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockAllDeploymentUnlocks: 'Boolean' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: true in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool BlockAllDeploymentUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: true in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleDeploymentUnlocksToBlock: 'WeaponUnlockAsset[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IWeaponUnlockAsset?> VehicleDeploymentUnlocksToBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

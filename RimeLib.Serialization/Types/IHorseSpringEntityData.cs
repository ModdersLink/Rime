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
	/// HorseSpringEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IHorseSpringEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RiderOffset: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 RiderOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsTransform: 'LinearTransform' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Tunguska.<br/>
		/// </remarks>
		ILinearTransform PhysicsTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorseGameStateBinding: 'HorseBinding' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, none in Tunguska.<br/>
		/// Default: { Position: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Rotation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IHorseBinding HorseGameStateBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RiderGameStateBinding: 'RiderBinding' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, none in Tunguska.<br/>
		/// Default: { Position: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Rotation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RiderActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SoldierActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InVehicleNode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IRiderBinding RiderGameStateBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationFactor: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float AccelerationFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionClampValue: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.3 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float PositionClampValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

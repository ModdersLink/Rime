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
	/// PointStrikeWeaponData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IPointStrikeWeaponData :
		IBFWeaponData
	{
		/// <remarks>
		/// Dispersion: 'PointStrikeDispersionData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxAngle: 10.0, DecreasePerSecond: 3.0, DispersionAimMove: 5.0, DispersionDeployment: 5.0, DispersionFiring: 5.0, MinAngle: 0.1, DispersionAimMoveThreshold: 0.01 } in Glacier.<br/>
		/// </remarks>
		IPointStrikeDispersionData Dispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'PointStrikeMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		PointStrikeMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleCheckQueryPreset: 'PhysicsQueryPreset' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1330004512 in Glacier.<br/>
		/// </remarks>
		PhysicsQueryPreset ObstacleCheckQueryPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc210451a: '_type_0x99f1dd85' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0x87075d9f: 0.0 } in Glacier.<br/>
		/// </remarks>
		I_type_0x99f1dd85 _field_0xc210451a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleCheckQueryMaterial: 'MaterialDecl' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Packed: 0 } in Glacier.<br/>
		/// </remarks>
		IMaterialDecl ObstacleCheckQueryMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArcPreference: 'PointStrikeArcPreference' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		PointStrikeArcPreference ArcPreference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleCheckMaxSearchDistance: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1000.0 in Glacier.<br/>
		/// </remarks>
		float ObstacleCheckMaxSearchDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableObstacleCheck: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool EnableObstacleCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

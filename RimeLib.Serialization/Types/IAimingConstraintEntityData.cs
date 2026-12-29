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
	/// AimingConstraintEntityData, declared in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw.<br/>
	/// </remarks>
	public interface IAimingConstraintEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of AimingConstraintEntityData.CommonData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAimingConstraintEntityCommonData?: 'AimingConstraintEntityCommonData' from Havana, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union CommonDataUnion(IAimingConstraintEntityCommonData?, IDataContainer?);

		/// <remarks>
		/// ConstraintPriority: 'Int32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 10 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		int ConstraintPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstraintFollowTransform: 'LinearTransform' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Incom, Tunguska, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform ConstraintFollowTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingConstraints: 'AimingConstraintsData' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston, Tunguska.<br/>
		/// Default: { MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0, MaxPitch: 45.0 } in Casablanca, Incom, Tunguska, Walrus, { MinPitch: -45.0, MaxPitch: 45.0, MinYaw: -180.0, MaxYaw: 180.0 } in Glacier, { MaxPitch: 45.0, MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0 } in Kingston.<br/>
		/// </remarks>
		IAimingConstraintsData AimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinYawIn: 'Float32' in Casablanca, Glacier, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float MinYawIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxYawIn: 'Float32' in Casablanca, Glacier, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float MaxYawIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPitchIn: 'Float32' in Casablanca, Glacier, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float MinPitchIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPitchIn: 'Float32' in Casablanca, Glacier, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float MaxPitchIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableRelativeFollowTransformYaw: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableRelativeFollowTransformYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableRelativeFollowTransformPitch: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableRelativeFollowTransformPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonData: 'AimingConstraintEntityCommonData' in Havana, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Havana, MOHW, Venice, Warsaw.<br/>
		/// </remarks>
		CommonDataUnion CommonData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledInProne: 'Boolean' in Havana, MOHW, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Venice, Warsaw.<br/>
		/// Default: false in Havana, Venice, Warsaw.<br/>
		/// </remarks>
		bool EnabledInProne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

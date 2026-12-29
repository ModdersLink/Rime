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
	/// AutoPlayerDefendObjectiveEntityData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
	/// </remarks>
	public interface IAutoPlayerDefendObjectiveEntityData :
		IAutoPlayerObjectiveEntityData
	{
		/// <remarks>
		/// TargetPosition: 'Vec3' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Casablanca, Dingo, Incom, Morrison, PVZGW3, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 TargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefendAreaRadius: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 10.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float DefendAreaRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTargetReachedAsSoonAsEnteringTargetArea: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool IsTargetReachedAsSoonAsEnteringTargetArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefendCurrentPosition: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DefendCurrentPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRandomPathSpread: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UseRandomPathSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToDefendObjective: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float TimeToDefendObjective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

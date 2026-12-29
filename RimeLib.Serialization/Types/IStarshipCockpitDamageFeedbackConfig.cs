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
	/// StarshipCockpitDamageFeedbackConfig, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipCockpitDamageFeedbackConfig :
		IStarshipCockpitFeedbackConfig
	{
		/// <remarks>
		/// RotationAngleBase: 'Vec3' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Incom.<br/>
		/// </remarks>
		IVec3 RotationAngleBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationAngleMax: 'Vec3' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 10.0, y: 10.0, z: 10.0 } in Incom.<br/>
		/// </remarks>
		IVec3 RotationAngleMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageAreaFeedbackEffects: 'DamageAreaCockpitFxData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IDamageAreaCockpitFxData?> DamageAreaFeedbackEffects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionRandomAngleNoise: 'Vec2' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 10.0, y: 10.0 } in Incom.<br/>
		/// </remarks>
		IVec2 MotionRandomAngleNoise
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMax: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1000.0 in Incom.<br/>
		/// </remarks>
		float DamageMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationMaxDistanceFromCenter: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5.0 in Incom.<br/>
		/// </remarks>
		float RotationMaxDistanceFromCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

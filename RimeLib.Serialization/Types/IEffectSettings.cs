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
	/// EffectSettings, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IEffectSettings
	{
		/// <remarks>
		/// VelocityScale: 'Vec3' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec3 VelocityScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Conditions: 'Condition[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICondition> Conditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Effect: 'EffectBlueprint' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IEffectBlueprint? Effect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocitySetting: 'EmitterVelocitySetting' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		EmitterVelocitySetting VelocitySetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetType: 'TargetId' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		TargetId TargetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactTracking: 'ContactTracking' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		ContactTracking ContactTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetBone: 'BoneId' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 12 in FC25, FC26.<br/>
		/// </remarks>
		BoneId TargetBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVelocity: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 30.0 in FC25, FC26.<br/>
		/// </remarks>
		float MaxVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOnPlatform: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool EnableOnPlatform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeatherSettings: 'WeatherTypeSettings' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Overcast: true, Rain: true, Sunny: true, Flurries: true, Showers: true, Foggy: true, Hazy: true, Cloudy: true, Snow: true } in FC25, FC26.<br/>
		/// </remarks>
		IWeatherTypeSettings WeatherSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchType: 'TouchTypeMask' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Pass: false, Dribble: false, Tackle: false, Trap: false, Shot: false, Catch: false, Deflect: false, Physics: false } in FC25, FC26.<br/>
		/// </remarks>
		ITouchTypeMask TouchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchPart: 'TouchPartMask' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { LeftFoot: false, RightFoot: false, Chest: false, Head: false, LeftHand: false, RightHand: false, BothHands: false } in FC25, FC26.<br/>
		/// </remarks>
		ITouchPartMask TouchPart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactObject: 'ContactObjectMask' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Pitch: false, Player: false, Ball: false, GoalPost: false, GoalNet: false } in FC25, FC26.<br/>
		/// </remarks>
		IContactObjectMask ContactObject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClimateSettings: 'ClimateTypeSettings' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Warm: true, Cold: true } in FC25, FC26.<br/>
		/// </remarks>
		IClimateTypeSettings ClimateSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDebug: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableDebug
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

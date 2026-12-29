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
	/// OverrideEvasionVolume, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IOverrideEvasionVolume
	{
		/// <remarks>
		/// EvasionData: 'EvasionShapeData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { NavObstacleHalfExtent: { NonTweakableValue: { X: 1.0, Y: 1.0, Z: 1.0 }, TweakableValue: { X: 0.0, Y: 0.0, Z: 0.0, TweakableVec3AggregateReference: { Item: null } }, ValueType: 1 }, BoxHalfExtent: { NonTweakableValue: { X: 1.0, Y: 1.0, Z: 1.0 }, TweakableValue: { X: 0.0, Y: 0.0, Z: 0.0, TweakableVec3AggregateReference: { Item: null } }, ValueType: 1 }, ShapeSetting: { AffectOwnerTeam: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: 1, NonTweakableValue: true }, ClearDistance: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: 0.0 }, NonTweakableValue: 10.0, ValueType: 1 }, _field_0xe95f546b: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: 1, NonTweakableValue: true }, IgnoreHeight: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: 1, NonTweakableValue: false }, _field_0x77074b64: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: 1, NonTweakableValue: true }, VolumeLifeTime: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: 0.0 }, NonTweakableValue: -1.0, ValueType: 1 }, ShapeType: 0, ExitType: 0 }, SphereRadius: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: 0.0 }, NonTweakableValue: 1.0, ValueType: 1 }, CylinderRadius: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: 0.0 }, NonTweakableValue: 1.0, ValueType: 1 }, CylinderHalfHeight: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: 0.0 }, NonTweakableValue: 1.0, ValueType: 1 }, NavObstacleData: { ObstacleFlagsMask: 4294967295, ObstacleAreaId: 0, LayerMask: 4294967295 } } in Glacier.<br/>
		/// </remarks>
		IEvasionShapeData EvasionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetTransform: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform OffsetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraPadding: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 15.0, Y: 0.0, Z: 15.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 ExtraPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

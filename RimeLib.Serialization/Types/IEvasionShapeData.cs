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
	/// EvasionShapeData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IEvasionShapeData
	{
		/// <remarks>
		/// NavObstacleHalfExtent: 'EvasionTweakVec3' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { NonTweakableValue: { X: 1.0, Y: 1.0, Z: 1.0 }, TweakableValue: { X: 0.0, Y: 0.0, Z: 0.0, TweakableVec3AggregateReference: { Item: null } }, ValueType: 1 } in Glacier.<br/>
		/// </remarks>
		IEvasionTweakVec3 NavObstacleHalfExtent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoxHalfExtent: 'EvasionTweakVec3' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { NonTweakableValue: { X: 1.0, Y: 1.0, Z: 1.0 }, TweakableValue: { X: 0.0, Y: 0.0, Z: 0.0, TweakableVec3AggregateReference: { Item: null } }, ValueType: 1 } in Glacier.<br/>
		/// </remarks>
		IEvasionTweakVec3 BoxHalfExtent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeSetting: 'EvasionShapeSetting' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AffectOwnerTeam: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: 1, NonTweakableValue: false }, ClearDistance: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: 0.0 }, NonTweakableValue: 3.0, ValueType: 1 }, _field_0xe95f546b: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: 1, NonTweakableValue: true }, IgnoreHeight: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: 1, NonTweakableValue: false }, _field_0x77074b64: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: 1, NonTweakableValue: true }, VolumeLifeTime: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: 0.0 }, NonTweakableValue: 1.0, ValueType: 1 }, ShapeType: 0, ExitType: 1 } in Glacier.<br/>
		/// </remarks>
		IEvasionShapeSetting ShapeSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SphereRadius: 'EvasionTweakFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: 0.0 }, NonTweakableValue: 1.0, ValueType: 1 } in Glacier.<br/>
		/// </remarks>
		IEvasionTweakFloat SphereRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CylinderRadius: 'EvasionTweakFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: 0.0 }, NonTweakableValue: 1.0, ValueType: 1 } in Glacier.<br/>
		/// </remarks>
		IEvasionTweakFloat CylinderRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CylinderHalfHeight: 'EvasionTweakFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TweakableValue: { SettingReference: { Item: null }, FallbackValue: 0.0 }, NonTweakableValue: 1.0, ValueType: 1 } in Glacier.<br/>
		/// </remarks>
		IEvasionTweakFloat CylinderHalfHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavObstacleData: 'DiceObstacleData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { ObstacleFlagsMask: 4294967295, ObstacleAreaId: 0, LayerMask: 4294967295 } in Glacier.<br/>
		/// </remarks>
		IDiceObstacleData NavObstacleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

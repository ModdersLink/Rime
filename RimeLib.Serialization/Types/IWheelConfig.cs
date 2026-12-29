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
	/// WheelConfig, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Glacier, ValueType in Kingston.<br/>
	/// </remarks>
	public interface IWheelConfig
	{
		/// <summary>
		/// The type of WheelConfig.CollisionMaterialPair, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMaterialDecl: 'MaterialDecl' from Casablanca.<br/>
		/// IMaterialDeclWrapperClass?: 'MaterialDeclWrapperClass' from Kingston.<br/>
		/// </remarks>
		public union CollisionMaterialPairUnion(IMaterialDecl, IMaterialDeclWrapperClass?);

		/// <remarks>
		/// InitialPosition: 'Vec3' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 InitialPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrictionConfig: 'WheelFrictionConfig' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { TotalLongitudinalFrictionScale: 2.25, TotalLateralFrictionScale: 1.8, LongitudinalSlipFactor: 0.85, LateralSlipFactor: 0.75, SideSlipAngleMaxSlipCondition: 25.0, AngularVelocityMinSlipCondition: 2.85, WheelVelocityXMinSlipCondition: 31.5, WheelSlipRatioMaxSlipCondition: 12.0, LongitudinalFrictionForceMaxFactor: 100.0, LateralFrictionForceMaxFactor: 200.0, WheelFrictionLattitudeBrakeScale: 1.0, LateralPosK: 4.25, LateralNegK: 0.025, LongitudinalPosK: 4.25, LongitudinalNegK: 0.85, BrakingLongitudinalMultiplier: 1.0, BrakingLateralMultiplier: 1.0, FrictionTorqueMultiplier: 1.0 } in Casablanca, { FrictionTorqueMultiplier: 1.0, TotalLateralFrictionScale: 1.8, TotalLongitudinalFrictionScale: 2.25, LateralNegK: 0.025, LongitudinalNegK: 0.85, AngularVelocityMinSlipCondition: 2.85, LateralSlipFactor: 0.75, WheelVelocityXMinSlipCondition: 31.5, LateralFrictionForceMaxFactor: 200.0, WheelFrictionLattitudeBrakeScale: 1.0, LongitudinalSlipFactor: 0.85, BrakingLateralMultiplier: 1.0, BrakingLongitudinalMultiplier: 1.0, LateralPosK: 4.25, WheelSlipRatioMaxSlipCondition: 12.0, LongitudinalPosK: 4.25, SideSlipAngleMaxSlipCondition: 25.0, LongitudinalFrictionForceMaxFactor: 100.0 } in Glacier, { FrictionTorqueMultiplier: 1.0, TotalLateralFrictionScale: 1.8, LateralNegK: 0.025, BrakingLateralMultiplier: 1.0, TotalLongitudinalFrictionScale: 2.25, LateralPosK: 4.25, LongitudinalSlipFactor: 0.85, LateralFrictionForceMaxFactor: 200.0, SideSlipAngleMaxSlipCondition: 25.0, LongitudinalFrictionForceMaxFactor: 100.0, WheelSlipRatioMaxSlipCondition: 12.0, BrakingLongitudinalMultiplier: 1.0, AngularVelocityMinSlipCondition: 2.85, LongitudinalNegK: 0.85, LongitudinalPosK: 4.25, LateralSlipFactor: 0.75, WheelVelocityXMinSlipCondition: 31.5, WheelFrictionLattitudeBrakeScale: 1.0 } in Kingston.<br/>
		/// </remarks>
		IWheelFrictionConfig FrictionConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionMaterialPair: 'MaterialDecl' in Casablanca, 'MaterialDeclWrapperClass' in Kingston.<br/>
		/// Flags: Blittable in Casablanca, none in Kingston.<br/>
		/// Default: { Packed: 0 } in Casablanca.<br/>
		/// </remarks>
		CollisionMaterialPairUnion CollisionMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.6 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Inertia: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 40.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float Inertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Resistance: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float Resistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

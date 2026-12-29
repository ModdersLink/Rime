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
	/// SoldierAimAssistData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierAimAssistData :
		IGameDataContainer
	{
		/// <summary>
		/// The type of SoldierAimAssistData.StickyDistanceScale, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3: 'Vec3' from Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// ITweakableVec3: 'TweakableVec3' from Kingston.<br/>
		/// </remarks>
		public union StickyDistanceScaleUnion(IVec3, ITweakableVec3);

		/// <summary>
		/// The type of SoldierAimAssistData.SnapDistanceScale, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3: 'Vec3' from Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// ITweakableVec3: 'TweakableVec3' from Kingston.<br/>
		/// </remarks>
		public union SnapDistanceScaleUnion(IVec3, ITweakableVec3);

		/// <summary>
		/// The type of SoldierAimAssistData.EyePosOffset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3: 'Vec3' from Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// ITweakableVec3: 'TweakableVec3' from Kingston.<br/>
		/// </remarks>
		public union EyePosOffsetUnion(IVec3, ITweakableVec3);

		/// <summary>
		/// The type of SoldierAimAssistData.AttractDistanceFallOffs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec2: 'Vec2' from Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// ITweakableVec2: 'TweakableVec2' from Glacier, Kingston.<br/>
		/// </remarks>
		public union AttractDistanceFallOffsUnion(IVec2, ITweakableVec2);

		/// <summary>
		/// The type of SoldierAimAssistData.SoldierBackupSkeletonCollisionData, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISkeletonCollisionData?: 'SkeletonCollisionData' from Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SoldierBackupSkeletonCollisionDataUnion(ISkeletonCollisionData?, IDataContainer?);

		/// <summary>
		/// The type of SoldierAimAssistData.AttractDistanceFallOff, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec2: 'Vec2' from MOHW.<br/>
		/// IList&lt;float&gt;: 'Float32[]' from NFS12, Venice.<br/>
		/// </remarks>
		public union AttractDistanceFallOffUnion(IVec2, IList<float>);

		/// <remarks>
		/// InputPolynomialDEPRECATED: 'Float32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<float> InputPolynomialDEPRECATED
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomedInputPolynomialDEPRECATED: 'Float32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<float> ZoomedInputPolynomialDEPRECATED
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StickyBoxScale: 'Vec3' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 1.9, y: 1.0, z: 1.9 } in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVec3 StickyBoxScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StickyDistanceScale: 'Vec3' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'TweakableVec3' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Kingston.<br/>
		/// Default: { x: 0.5, y: 0.0, z: 0.5 } in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { TweakableVec3AggregateReference: { Item: null }, X: 0.5, Y: 0.0, Z: 0.5 } in Kingston.<br/>
		/// </remarks>
		StickyDistanceScaleUnion StickyDistanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapBoxScale: 'Vec3' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 1.9, y: 1.0, z: 1.9 } in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVec3 SnapBoxScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapDistanceScale: 'Vec3' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'TweakableVec3' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Kingston.<br/>
		/// Default: { x: 0.5, y: 0.0, z: 0.5 } in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { TweakableVec3AggregateReference: { Item: null }, X: 0.5, Y: 0.0, Z: 0.5 } in Kingston.<br/>
		/// </remarks>
		SnapDistanceScaleUnion SnapDistanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EyePosOffset: 'Vec3' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'TweakableVec3' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Kingston.<br/>
		/// Default: { x: 0.6, y: 0.4, z: 0.0 } in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { TweakableVec3AggregateReference: { Item: null }, X: 0.6, Y: 0.4, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		EyePosOffsetUnion EyePosOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputCurve: 'FloatCurve' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IFloatCurve? InputCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomedInputCurve: 'FloatCurve' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IFloatCurve? ZoomedInputCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseYawAccelerationAmount: 'ProfileOptionDataFloat' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IProfileOptionDataFloat? UseYawAccelerationAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePitchAccelerationAmount: 'ProfileOptionDataFloat' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IProfileOptionDataFloat? UsePitchAccelerationAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSpeedRatioMouseNoZoom: 'ProfileOptionDataFloat' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IProfileOptionDataFloat? PitchSpeedRatioMouseNoZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSpeedRatioMouseZoom: 'ProfileOptionDataFloat' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IProfileOptionDataFloat? PitchSpeedRatioMouseZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSpeedRatioStickNoZoom: 'ProfileOptionDataFloat' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IProfileOptionDataFloat? PitchSpeedRatioStickNoZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSpeedRatioStickZoom: 'ProfileOptionDataFloat' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IProfileOptionDataFloat? PitchSpeedRatioStickZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationInputThreshold: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AccelerationInputThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationMultiplier: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AccelerationMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationDamping: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AccelerationDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationTimeThreshold: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AccelerationTimeThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquaredAcceleration: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SquaredAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAcceleration: 'Vec2' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 100.0, y: 100.0 } in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVec2 MaxAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawSpeedStrength: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 20.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float YawSpeedStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSpeedStrength: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 20.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float PitchSpeedStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoAccelYawSpeedStrengthMultiplier: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float NoAccelYawSpeedStrengthMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoAccelPitchSpeedStrengthMultiplier: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float NoAccelPitchSpeedStrengthMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractDistanceFallOffs: 'Vec2' in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark, 'TweakableVec2' in Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, Kingston.<br/>
		/// Default: { x: 1.0, y: 1.2 } in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark, { X: 1.0, Y: 1.2, TweakableVec2AggregateReference: { Item: null } } in Glacier, { TweakableVec2AggregateReference: { Item: null }, X: 1.0, Y: 1.2 } in Kingston.<br/>
		/// </remarks>
		AttractDistanceFallOffsUnion AttractDistanceFallOffs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractSoftZone: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractSoftZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractUserInputMultiplier: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractUserInputMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractUserInputMultiplier_NoZoom: 'Float32' in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: -1.0 in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractUserInputMultiplier_NoZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractOwnSpeedInfluence: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractOwnSpeedInfluence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractTargetSpeedInfluence: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractTargetSpeedInfluence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractOwnRequiredMovementForMaximumAttract: 'Float32' in Casablanca, Contact, Havana, MOHW, NFS12, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, NFS12, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractOwnRequiredMovementForMaximumAttract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractStartInputThreshold: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractStartInputThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractMoveInputCap: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.9 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractMoveInputCap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractYawStrength: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractYawStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractPitchStrength: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractPitchStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxToTargetAngle: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 90.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxToTargetAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxToTargetXZAngle: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 90.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxToTargetXZAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewObstructedKeepTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ViewObstructedKeepTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomLateralSpeedLimit: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1000.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SnapZoomLateralSpeedLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.2 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SnapZoomTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomPostTimeNoInput: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SnapZoomPostTimeNoInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomPostTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SnapZoomPostTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomReticlePointPriority: 'UInt32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 999 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint SnapZoomReticlePointPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomAutoEngageTime: 'Float32' in Casablanca, Contact, Havana, MOHW, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SnapZoomAutoEngageTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomBreakTimeAtMaxInput: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SnapZoomBreakTimeAtMaxInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomBreakMaxInput: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.2 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SnapZoomBreakMaxInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomBreakMinAngle: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 90.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SnapZoomBreakMinAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomSpamGuardTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.5 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SnapZoomSpamGuardTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierBackupSkeletonCollisionData: 'SkeletonCollisionData' in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SoldierBackupSkeletonCollisionDataUnion SoldierBackupSkeletonCollisionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckBoneCenterOnlyDistance: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 40.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CheckBoneCenterOnlyDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableForcedTargetRecalcDistance: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 7.0 in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DisableForcedTargetRecalcDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAimingRange: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float OverrideAimingRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAimingRangeCrouch: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float OverrideAimingRangeCrouch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAimingRangeProne: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float OverrideAimingRangeProne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StickyAndAttractProfileOption: 'ProfileOptionDataFloat' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IProfileOptionDataFloat? StickyAndAttractProfileOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomProfileOption: 'ProfileOptionDataFloat' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IProfileOptionDataFloat? SnapZoomProfileOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseYawAcceleration: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseYawAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePitchAcceleration: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UsePitchAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomUserShorterWeaponTime: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SnapZoomUserShorterWeaponTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomPostTimeDynamicPoint: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SnapZoomPostTimeDynamicPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSoldierBackupSkeletonCollisionUse: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ForceSoldierBackupSkeletonCollisionUse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputPolynomial: 'Float32[]' in Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<float> InputPolynomial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomedInputPolynomial: 'Float32[]' in Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<float> ZoomedInputPolynomial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerInputCurves: 'ControllerAimingCurvesAndOption' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IControllerAimingCurvesAndOption? ControllerInputCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerZoomedInputCurves: 'ControllerAimingCurvesAndOption' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IControllerAimingCurvesAndOption? ControllerZoomedInputCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GyroBaseStrengthMultiplier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 150.0 in Glacier.<br/>
		/// </remarks>
		float GyroBaseStrengthMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchpadBaseStrengthMultiplier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 100.0 in Glacier.<br/>
		/// </remarks>
		float TouchpadBaseStrengthMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationPresets: 'AccelerationPreset[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IAccelerationPreset?> AccelerationPresets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationPresetProfileOption: 'ProfileOptionDataEnum' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IProfileOptionDataEnum? AccelerationPresetProfileOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingRange: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 100.0 in Glacier.<br/>
		/// </remarks>
		float AimingRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingRangeCrouch: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float AimingRangeCrouch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingRangeProne: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float AimingRangeProne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingRangeAimAtLastHitPosition: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1000.0 in Glacier.<br/>
		/// </remarks>
		float AimingRangeAimAtLastHitPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceBasedSettings: 'AimAssistDistanceBasedSettings' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IAimAssistDistanceBasedSettings? DistanceBasedSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractUserInputMultiplierMaxInput: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.99 in Glacier, Kingston.<br/>
		/// </remarks>
		float AttractUserInputMultiplierMaxInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractUserInputMultiplierUniformAdjustment: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool AttractUserInputMultiplierUniformAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractActivatedBySnapZoom: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool AttractActivatedBySnapZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractMovePostAimingInputTime: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float AttractMovePostAimingInputTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomInForceBestTargetAttractLimit: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float ZoomInForceBestTargetAttractLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchToBestTargetTimeDelay: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float SwitchToBestTargetTimeDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneBoundingDistanceScale: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float BoneBoundingDistanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractAndSlowdownProfileOption: 'ProfileOptionDataFloat' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IProfileOptionDataFloat? AttractAndSlowdownProfileOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlowdownProfileOption: 'ProfileOptionDataFloat' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IProfileOptionDataFloat? SlowdownProfileOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractAndSlowdownEnabled: 'TweakableBool' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: true } in Glacier, Kingston.<br/>
		/// </remarks>
		ITweakableBool AttractAndSlowdownEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomEnabled: 'TweakableBool' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: true } in Glacier, Kingston.<br/>
		/// </remarks>
		ITweakableBool SnapZoomEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptorIds: 'UInt32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<uint> DescriptorIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GyroMode: 'ProfileOptionDataEnum' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProfileOptionDataEnum? GyroMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlickLookMode: 'ProfileOptionDataEnum' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProfileOptionDataEnum? FlickLookMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlickLookThreshold: 'ProfileOptionDataFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProfileOptionDataFloat? FlickLookThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlickLookSpeed: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1800.0 in Glacier.<br/>
		/// </remarks>
		float FlickLookSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlickLookSpeedMultiplier: 'ProfileOptionDataFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProfileOptionDataFloat? FlickLookSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierAimAssistDataAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt SoldierAimAssistDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StickFilterMaxSpeed: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float StickFilterMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractDistanceFallOff: 'Vec2' in MOHW, 'Float32[]' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in MOHW, none in NFS12, Venice.<br/>
		/// </remarks>
		AttractDistanceFallOffUnion AttractDistanceFallOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinToTargetDotProduct: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MinToTargetDotProduct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinToTargetXZDotProduct: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MinToTargetXZDotProduct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerAimAssistOverrides: 'AimAssistOverride[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IAimAssistOverride> SinglePlayerAimAssistOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiPlayerAimAssistOverrides: 'AimAssistOverride[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IAimAssistOverride> MultiPlayerAimAssistOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractZoomingMultiplier: 'Float32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float AttractZoomingMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractZoomingPostTime: 'Float32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float AttractZoomingPostTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Levels: 'AimAssistData[]' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<IAimAssistData?> Levels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// AimEntityData, declared in Casablanca, Glacier, Incom, Kingston, MOHW, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, MOHW, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAimEntityData :
		IEntityData,
		IAimEntityBaseData,
		IControllableEntityData
	{
		/// <summary>
		/// The type of AimEntityData.YawInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Incom, Tunguska, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union YawInputUnion(int, EntryInputAction);

		/// <summary>
		/// The type of AimEntityData.PitchInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Incom, Tunguska, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union PitchInputUnion(int, EntryInputAction);

		/// <summary>
		/// The type of AimEntityData.ThrottleInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Incom, Tunguska, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union ThrottleInputUnion(int, EntryInputAction);

		/// <summary>
		/// The type of AimEntityData.StrafeInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Incom, Tunguska, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union StrafeInputUnion(int, EntryInputAction);

		/// <summary>
		/// The type of AimEntityData.ZoomLevelInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union ZoomLevelInputUnion(int, EntryInputAction);

		/// <remarks>
		/// DefaultAimingController: 'SoldierAimingSimulationData' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ISoldierAimingSimulationData? DefaultAimingController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimOriginOffset: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 AimOriginOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimOverrideTransform: 'LinearTransform' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Incom, Tunguska, Walrus, Whiteshark, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform AimOverrideTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowOffset: 'Vec3' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 FollowOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawInput: 'Int32' in Casablanca, Incom, Tunguska, Walrus, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: -1921408025 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		YawInputUnion YawInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchInput: 'Int32' in Casablanca, Incom, Tunguska, Walrus, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: -754024050 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		PitchInputUnion PitchInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleInput: 'Int32' in Casablanca, Incom, Tunguska, Walrus, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: -442021152 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		ThrottleInputUnion ThrottleInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeInput: 'Int32' in Casablanca, Incom, Tunguska, Walrus, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 1077554143 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		StrafeInputUnion StrafeInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomLevelInput: 'Int32' in Casablanca, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 618144124 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		ZoomLevelInputUnion ZoomLevelInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToDelayAfterCollision: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float TimeToDelayAfterCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionBlendOut: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float CollisionBlendOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionValue: 'Float32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float SuppressionValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Excluded: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool Excluded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowBlendOut: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AllowBlendOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAim: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool OverrideAim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAtLastHitPosition: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AimAtLastHitPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistOffset: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 AimAssistOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchOffset: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 PitchOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowTransformAttach: 'EntityAttachData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IEntityAttachData? FollowTransformAttach
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcb41c69d: 'EntryInputAction' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -834563841 in Glacier.<br/>
		/// </remarks>
		EntryInputAction _field_0xcb41c69d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0d58d05c: 'EntryInputAction' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1270291583 in Glacier.<br/>
		/// </remarks>
		EntryInputAction _field_0x0d58d05c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa1e350c3: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xa1e350c3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimOverrideModeBlend: 'Boolean' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: false in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool AimOverrideModeBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0f6cd778: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x0f6cd778
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchBoneId: 'ExpressionBoneId' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Bone: null, SkeletonID: null } in Kingston.<br/>
		/// </remarks>
		IExpressionBoneId PitchBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawBoneId: 'ExpressionBoneId' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Bone: null, SkeletonID: null } in Kingston.<br/>
		/// </remarks>
		IExpressionBoneId YawBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchBoneIds: 'ExpressionBoneId[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IExpressionBoneId> PitchBoneIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingSkeletonBinding: 'AimingSkeletonBinding' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { BlendOffFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BlendOffPitchFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston.<br/>
		/// </remarks>
		IAimingSkeletonBinding AimingSkeletonBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugReportOn: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Kingston.<br/>
		/// </remarks>
		float DebugReportOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingSkeletonYaw: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Kingston.<br/>
		/// </remarks>
		float AimingSkeletonYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimerDrivesAimingSkeleton: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool AimerDrivesAimingSkeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimHeight: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float AimHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimHeadHeight: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float AimHeadHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowEyeTransform: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool FollowEyeTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

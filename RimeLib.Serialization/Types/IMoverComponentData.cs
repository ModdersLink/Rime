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
	/// MoverComponentData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IMoverComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of MoverComponentData.moverTune, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMoverTune?: 'MoverTune' from Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// ImoverTune?: 'moverTune' from Dingo.<br/>
		/// </remarks>
		public union moverTuneUnion(IMoverTune?, ImoverTune?);

		/// <summary>
		/// The type of MoverComponentData.radiusData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRadiusData?: 'RadiusData' from Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// IradiusData?: 'radiusData' from Dingo.<br/>
		/// </remarks>
		public union radiusDataUnion(IRadiusData?, IradiusData?);

		/// <remarks>
		/// MoverTuneOverrides: 'MoverTuneOverrideData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IMoverTuneOverrideData> MoverTuneOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkTraversalVariants: 'MoverLinkTraversalVariant[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IMoverLinkTraversalVariant> LinkTraversalVariants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplineLookAhead: 'SplineLookAhead[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ISplineLookAhead> SplineLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoverTune: 'MoverTune' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IMoverTune? MoverTune
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadiusData: 'RadiusData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IRadiusData? RadiusData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoverComponentBinding: 'MoverComponentBinding' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { DistanceFromNextCornerToTheNextGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DesiredFacingAngleGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DesiredMovementSpeedGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, TurningInPlaceTurnTimeGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CurrentSpeedPerTickGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsGotoActiveGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AngleToNextNextCornerGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, MoverPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsTurningInPlaceFullGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, StopAtGoalGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CurrentMovementAngleGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HeightGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsGotoPendingGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DesiredRelativeMovementAngleGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, OverrideClientMotionGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CurrentFacingAngleGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsOnWallSurfaceGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LinkLengthGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsWaitingAtLinkGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DesiredVelocityGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DistanceToGoalGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsJumpingGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DesiredMovementAngleGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ReferenceSpeedGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DistanceToNextCornerGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, MoverNormalGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsBeingPushedGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CurrentRotationSpeedGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, NextCornerIsGoalGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DesiredRotationSpeedGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, MoverOrientation: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, JumpDurationGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CurrentRelativeMovementAngleGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LinearAccelerationGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsTurningInPlaceGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, NextCornerIsLinkGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AngleToNextCornerGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DesiredRelativeFacingAngleGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsStrafingGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, TurningInPlaceAngleToTargetGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LinkDeltaHeightGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CurrentSpeedGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GoalPositionGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsStoppingGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond.<br/>
		/// </remarks>
		IMoverComponentBinding MoverComponentBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientCorrectionParams: 'MoverClientCorrectionParams' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { MotionCorrectionParams: { MinDistToLinkOrGoal: 5.0, CorrectionRampUpDistance: 2.0, MaxDistanceFromServer: 5.0, CorrectionMaxAcc: 0.0, MinCorrectionSpeedRatio: 0.0, ActivationDistanceFromServer: 1.5, DeactivationDistanceFromServer: 1.0, MaxCorrectionSpeedRatio: 0.5, AnimDriven: false }, PathCorrectionParams: { RubberbandMaxSpeedupRatio: 1.4, MinPathReplicationLookaheadTime: 2.0, RubberbandMinSlowdownRatio: 0.65, RubberbandMinDistToAuthority: 0.5, CoincidentCornerThreshold: 0.5, MaxPathDeviationDist: 5.0, RubberbandMaxDistToAuthority: 5.0 } } in Beyond.<br/>
		/// </remarks>
		IMoverClientCorrectionParams ClientCorrectionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlockage: 'CharacterBlockage' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { CharacterBlockedPlayerMaxDistanceToPath: 0.4, CharacterBlockedLookAhead: 2.0, CharacterBlockedResumeCoolDownTime: 5.0, CharacterBlockedMinStopTime: 1.0, CharacterBlockedLookAheadSpeedScale: 0.0, CharacterBlockedMaxDistanceToPath: 0.4, CharacterBlockedPlayerLookAhead: 2.0, CharacterBlockedGiveUpTime: 10.0, CharacterBlockedInstantStop: false } in Beyond.<br/>
		/// </remarks>
		ICharacterBlockage CharacterBlockage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepulsorType: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int RepulsorType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoverType: 'EntityMoverType' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		EntityMoverType MoverType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepulsorIdentityFlags: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 4294967295 in Beyond.<br/>
		/// </remarks>
		uint RepulsorIdentityFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLinkTraversalVariantIndex: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint DefaultLinkTraversalVariantIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSnapHeightAfterPuppetMode: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1.0 in Beyond.<br/>
		/// </remarks>
		float MaxSnapHeightAfterPuppetMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundProbeLength: 'Float32' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: 3.0 in Beyond, Contact.<br/>
		/// </remarks>
		float GroundProbeLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsesAnimation: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool UsesAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAITrajectoryTransform: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ForceAITrajectoryTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerSideGroundProbeEnabled: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ServerSideGroundProbeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRotationFromAnimation: 'Boolean' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: false in Beyond, true in Contact.<br/>
		/// </remarks>
		bool UseRotationFromAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// type: 'EntityMoverType' in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		EntityMoverType type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// moverTune: 'MoverTune' in Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, 'moverTune' in Dingo.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		moverTuneUnion moverTune
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// goalPlanFailureTreshold: 'Float32' in Casablanca, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.5 in Casablanca, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float goalPlanFailureTreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// goalHeightFailureTreshold: 'Float32' in Casablanca, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 3.0 in Casablanca, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float goalHeightFailureTreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// radiusData: 'RadiusData' in Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, 'radiusData' in Dingo.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		radiusDataUnion radiusData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSpeedModifier: 'Float32' in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float MoveSpeedModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredMovementAngleGameState: 'AntRef' in Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Incom, Kingston, PVZGW2, Pamplona, Talladega, Walrus, none in Dingo_1.0.32.5, Glacier, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Walrus, { AssetRef: null } in Dingo_1.0.32.5, Glacier, Morrison, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, Talladega.<br/>
		/// </remarks>
		IAntRef DesiredMovementAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredRelativeMovementAngleGameState: 'AntRef' in Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Incom, Kingston, PVZGW2, Pamplona, Talladega, Walrus, none in Dingo_1.0.32.5, Glacier, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Walrus, { AssetRef: null } in Dingo_1.0.32.5, Glacier, Morrison, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, Talladega.<br/>
		/// </remarks>
		IAntRef DesiredRelativeMovementAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredMovementSpeedGameState: 'AntRef' in Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Incom, Kingston, PVZGW2, Pamplona, Talladega, Walrus, none in Dingo_1.0.32.5, Glacier, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Walrus, { AssetRef: null } in Dingo_1.0.32.5, Glacier, Morrison, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, Talladega.<br/>
		/// </remarks>
		IAntRef DesiredMovementSpeedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredFacingAngleGameState: 'AntRef' in Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Incom, Kingston, PVZGW2, Pamplona, Talladega, Walrus, none in Dingo_1.0.32.5, Glacier, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Walrus, { AssetRef: null } in Dingo_1.0.32.5, Glacier, Morrison, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, Talladega.<br/>
		/// </remarks>
		IAntRef DesiredFacingAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredRelativeFacingAngleGameState: 'AntRef' in Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Incom, Kingston, PVZGW2, Pamplona, Talladega, Walrus, none in Dingo_1.0.32.5, Glacier, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Walrus, { AssetRef: null } in Dingo_1.0.32.5, Glacier, Morrison, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, Talladega.<br/>
		/// </remarks>
		IAntRef DesiredRelativeFacingAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToGoalGameState: 'AntRef' in Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Incom, Kingston, PVZGW2, Pamplona, Talladega, Walrus, none in Dingo_1.0.32.5, Glacier, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Walrus, { AssetRef: null } in Dingo_1.0.32.5, Glacier, Morrison, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, Talladega.<br/>
		/// </remarks>
		IAntRef DistanceToGoalGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePuppetMode: 'Boolean' in Casablanca, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Casablanca, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		bool EnablePuppetMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockToNavGraph: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona.<br/>
		/// </remarks>
		bool LockToNavGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeingPushedFarDistance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.15 in Contact.<br/>
		/// </remarks>
		float BeingPushedFarDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlockedLookAhead: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float CharacterBlockedLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlockedMaxDistanceToPath: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.4 in Contact.<br/>
		/// </remarks>
		float CharacterBlockedMaxDistanceToPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlockedPlayerLookAhead: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float CharacterBlockedPlayerLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlockedPlayerMaxDistanceToPath: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.4 in Contact.<br/>
		/// </remarks>
		float CharacterBlockedPlayerMaxDistanceToPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlockedMinStopTime: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float CharacterBlockedMinStopTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlockedGiveUpTime: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 10.0 in Contact.<br/>
		/// </remarks>
		float CharacterBlockedGiveUpTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlockedResumeCoolDownTime: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float CharacterBlockedResumeCoolDownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlockedLookAheadSpeedScale: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float CharacterBlockedLookAheadSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequestPuppetModeGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef RequestPuppetModeGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideClientMotionGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef OverrideClientMotionGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndTurnInPlaceGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef EndTurnInPlaceGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentSpeedGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef CurrentSpeedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentSpeedPerTickGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef CurrentSpeedPerTickGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentMovementAngleGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef CurrentMovementAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentRelativeMovementAngleGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef CurrentRelativeMovementAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentFacingAngleGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef CurrentFacingAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredRotationSpeedGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef DesiredRotationSpeedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceSpeedGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef ReferenceSpeedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearAccelerationGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef LinearAccelerationGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToNextCornerGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef DistanceToNextCornerGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFromNextCornerToTheNextGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef DistanceFromNextCornerToTheNextGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleToNextNextCornerGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef AngleToNextNextCornerGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleToNextCornerGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef AngleToNextCornerGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopAtGoalGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef StopAtGoalGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsStoppingGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsStoppingGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextCornerIsGoalGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef NextCornerIsGoalGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextCornerIsLinkGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef NextCornerIsLinkGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGotoActiveGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsGotoActiveGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGotoPendingGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsGotoPendingGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBeingPushedGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsBeingPushedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBeingPushedFarGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsBeingPushedFarGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTurningInPlaceGameState: 'AntRef' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, DAI.<br/>
		/// </remarks>
		IAntRef IsTurningInPlaceGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurningInPlaceAngleToTargetGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef TurningInPlaceAngleToTargetGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurningInPlaceTurnTimeGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef TurningInPlaceTurnTimeGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTurningInPlaceFullGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsTurningInPlaceFullGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef HeightGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterBlockedInstantStop: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool CharacterBlockedInstantStop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinMoveStickMagnitude: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.3 in DAI.<br/>
		/// </remarks>
		float MinMoveStickMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WalkingDistance: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2.0 in DAI.<br/>
		/// </remarks>
		float WalkingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WalkingStickMagnitude: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.5 in DAI.<br/>
		/// </remarks>
		float WalkingStickMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClientMotionMode: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool EnableClientMotionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulateMovementAsInput: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool SimulateMovementAsInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplicateDesiredMovement: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool ReplicateDesiredMovement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplicatePathSpec: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool ReplicatePathSpec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfbd3079f: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xfbd3079f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd51c20d1: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xd51c20d1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x95eb6656: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0x95eb6656
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepulsorAutoObstacleData: 'RepulsorAutoObstacle' in Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Talladega.<br/>
		/// </remarks>
		IRepulsorAutoObstacle? RepulsorAutoObstacleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4a0e81d2: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0x4a0e81d2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa8249f23: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xa8249f23
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5f642517: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0x5f642517
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

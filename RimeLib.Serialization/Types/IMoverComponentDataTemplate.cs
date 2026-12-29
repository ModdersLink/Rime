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
	/// MoverComponentDataTemplate, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IMoverComponentDataTemplate :
		IGameComponentDataTemplate,
		ITemplate
	{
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
		/// SplineLookAhead: 'SplineLookAhead[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ISplineLookAhead> SplineLookAhead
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
		/// LinkTraversalVariants: 'MoverLinkTraversalVariant[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IMoverLinkTraversalVariant> LinkTraversalVariants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// HasLinkTraversalVariants: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasLinkTraversalVariants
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
		/// HasCharacterBlockage: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasCharacterBlockage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasForceAITrajectoryTransform: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasForceAITrajectoryTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMoverComponentBinding: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasMoverComponentBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasSplineLookAhead: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasSplineLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppendLinkTraversalVariants: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool AppendLinkTraversalVariants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasUsesAnimation: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasUsesAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasRepulsorType: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasRepulsorType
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
		/// HasUseRotationFromAnimation: 'Boolean' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: false in Beyond, Contact.<br/>
		/// </remarks>
		bool HasUseRotationFromAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMoverTuneOverrides: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasMoverTuneOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasServerSideGroundProbeEnabled: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasServerSideGroundProbeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMoverType: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasMoverType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasClientCorrectionParams: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasClientCorrectionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppendSplineLookAhead: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool AppendSplineLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMaxSnapHeightAfterPuppetMode: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasMaxSnapHeightAfterPuppetMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasRepulsorIdentityFlags: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasRepulsorIdentityFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDefaultLinkTraversalVariantIndex: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasDefaultLinkTraversalVariantIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppendMoverTuneOverrides: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool AppendMoverTuneOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasGroundProbeLength: 'Boolean' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: false in Beyond, Contact.<br/>
		/// </remarks>
		bool HasGroundProbeLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMoverTune: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasMoverTune
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasRadiusData: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasRadiusData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// type: 'EntityMoverType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		EntityMoverType type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// moverTune: 'MoverTune' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMoverTune? moverTune
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// radiusData: 'RadiusData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IRadiusData? radiusData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSpeedModifier: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float MoveSpeedModifier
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
		/// DesiredMovementAngleGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef DesiredMovementAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredRelativeMovementAngleGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef DesiredRelativeMovementAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredMovementSpeedGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef DesiredMovementSpeedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredFacingAngleGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef DesiredFacingAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredRelativeFacingAngleGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef DesiredRelativeFacingAngleGameState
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
		/// DistanceToGoalGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef DistanceToGoalGameState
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
		/// IsTurningInPlaceGameState: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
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
		/// Hastype: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool Hastype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasmoverTune: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasmoverTune
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasradiusData: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasradiusData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMoveSpeedModifier: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasMoveSpeedModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasBeingPushedFarDistance: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasBeingPushedFarDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCharacterBlockedLookAhead: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCharacterBlockedLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCharacterBlockedMaxDistanceToPath: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCharacterBlockedMaxDistanceToPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCharacterBlockedPlayerLookAhead: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCharacterBlockedPlayerLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCharacterBlockedPlayerMaxDistanceToPath: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCharacterBlockedPlayerMaxDistanceToPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCharacterBlockedMinStopTime: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCharacterBlockedMinStopTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCharacterBlockedGiveUpTime: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCharacterBlockedGiveUpTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCharacterBlockedResumeCoolDownTime: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCharacterBlockedResumeCoolDownTime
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
		/// HasCharacterBlockedInstantStop: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCharacterBlockedInstantStop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCharacterBlockedLookAheadSpeedScale: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCharacterBlockedLookAheadSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasRequestPuppetModeGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasRequestPuppetModeGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasOverrideClientMotionGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasOverrideClientMotionGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasEndTurnInPlaceGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasEndTurnInPlaceGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDesiredMovementAngleGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasDesiredMovementAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDesiredRelativeMovementAngleGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasDesiredRelativeMovementAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDesiredMovementSpeedGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasDesiredMovementSpeedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDesiredFacingAngleGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasDesiredFacingAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDesiredRelativeFacingAngleGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasDesiredRelativeFacingAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCurrentSpeedGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCurrentSpeedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCurrentSpeedPerTickGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCurrentSpeedPerTickGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCurrentMovementAngleGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCurrentMovementAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCurrentRelativeMovementAngleGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCurrentRelativeMovementAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCurrentFacingAngleGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCurrentFacingAngleGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDistanceToGoalGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasDistanceToGoalGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDesiredRotationSpeedGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasDesiredRotationSpeedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasReferenceSpeedGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasReferenceSpeedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasLinearAccelerationGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasLinearAccelerationGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDistanceToNextCornerGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasDistanceToNextCornerGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDistanceFromNextCornerToTheNextGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasDistanceFromNextCornerToTheNextGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAngleToNextNextCornerGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasAngleToNextNextCornerGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAngleToNextCornerGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasAngleToNextCornerGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasStopAtGoalGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasStopAtGoalGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasIsStoppingGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasIsStoppingGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasNextCornerIsGoalGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasNextCornerIsGoalGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasNextCornerIsLinkGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasNextCornerIsLinkGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasIsGotoActiveGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasIsGotoActiveGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasIsGotoPendingGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasIsGotoPendingGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasIsBeingPushedGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasIsBeingPushedGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasIsBeingPushedFarGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasIsBeingPushedFarGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasIsTurningInPlaceGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasIsTurningInPlaceGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasTurningInPlaceAngleToTargetGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasTurningInPlaceAngleToTargetGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasTurningInPlaceTurnTimeGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasTurningInPlaceTurnTimeGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasIsTurningInPlaceFullGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasIsTurningInPlaceFullGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasHeightGameState: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasHeightGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

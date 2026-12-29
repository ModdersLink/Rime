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
	/// FifaIndicatorFrame, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaIndicatorFrame :
		IDataContainer
	{
		/// <remarks>
		/// ShotIndicator: 'ShotIndicatorFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IShotIndicatorFrame? ShotIndicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecisionPassIndicatorFrame: 'PrecisionPassIndicatorFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { TargetPos: { x: 0.0, y: 0.0, z: 0.0 }, RecievingPlayerPosition: { x: 0.0, y: 0.0, z: 0.0 }, EndTrail: null, StartTrail: null, Difficulty: 0.0, RecievingPlayerID: 0, LobRadius: 0.0, IsLobPass: false, IsPrecisionShooting: false, PrecisionShotIndicatorVisible: false, PrecisionPassIndicatorVisible: false, HasValidReciever: false } in FC25, FC26.<br/>
		/// </remarks>
		IPrecisionPassIndicatorFrame PrecisionPassIndicatorFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PentaARTrainerFrame: 'PentaARTrainerFrame' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { PentaTrainerTarget: { x: 0.0, y: 0.0, z: 0.0 }, PentaTrainerSource: { x: 0.0, y: 0.0, z: 0.0 }, PentaTrainerMode: 0, PentaTrainerIsVisible: false } in FC25, FC26.<br/>
		/// </remarks>
		IPentaARTrainerFrame PentaARTrainerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallShadowFrame: 'BallShadowFrame' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { PositionBallShadowIndicator: { x: 0.0, y: 0.0, z: 0.0 }, IsDarkEnvironment: false, IsBallShadowIndicatorOn: false } in FC25, FC26.<br/>
		/// </remarks>
		IBallShadowFrame BallShadowFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallBounceFrame: 'BallBounceFrame' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { PositionBallBouncePointMarker: { x: 0.0, y: 0.0, z: 0.0 }, IsBallBounceMarkerOn: false } in FC25, FC26.<br/>
		/// </remarks>
		IBallBounceFrame BallBounceFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefendingTrainerFrame: 'DefendingTrainerFrame' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { DefendingTrainerPos: { x: 0.0, y: 0.0, z: 0.0 }, DefendingTrainerArcLength_Degree: 0.0, DefendingTrainerAngle_Degree: 0.0, DrawDefendingTrainer: false, DefendingTrainerInGoodPosition: false } in FC25, FC26.<br/>
		/// </remarks>
		IDefendingTrainerFrame DefendingTrainerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantReplayFrame: 'InstantReplayFrame' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { FocusPlayerPos: { x: 0.0, y: 0.0, z: 0.0 }, FocusPlayerId: 0, IsActive: false } in FC25, FC26.<br/>
		/// </remarks>
		IInstantReplayFrame InstantReplayFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacticalRolesFrame: 'FCTacticalRolesFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFCTacticalRolesFrame? TacticalRolesFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PingIndicators: 'PingIndicatorFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IPingIndicatorFrame?> PingIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetPieceIndicators: 'SetPieceIndicatorFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISetPieceIndicatorFrame? SetPieceIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommsMessageIndicators: 'CommsMessageIndicatorFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICommsMessageIndicatorFrame?> CommsMessageIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SMMentorFrames: 'FifaSMMentorFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IFifaSMMentorFrame> SMMentorFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadIndicator: 'PadIndicatorFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPadIndicatorFrame? PadIndicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SMRivalFrame: 'FifaSMRivalFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFifaSMRivalFrame? SMRivalFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeAGoalkeeperFrames: 'FifaBeAGoalkeeperFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IFifaBeAGoalkeeperFrame?> BeAGoalkeeperFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassingIndicator: 'PassReceiverIndicatorFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPassReceiverIndicatorFrame? PassingIndicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MousePlay: 'PointingDeviceRenderEvent' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPointingDeviceRenderEvent? MousePlay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TugOfWarIndicators: 'TugOfWarIndicatorFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ITugOfWarIndicatorFrame? TugOfWarIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotTimingIndicator: 'ShotTimingFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IShotTimingFrame? ShotTimingIndicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkLatencyIconsStateFrame: 'NetworkLatencyIconsStateFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		INetworkLatencyIconsStateFrame? NetworkLatencyIconsStateFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadarFrame: 'FifaRadarFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFifaRadarFrame? RadarFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllPlayers: 'HumanControlledPlayerFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IHumanControlledPlayerFrame?> AllPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PenaltyAim: 'PenaltyAimIndicatorFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPenaltyAimIndicatorFrame? PenaltyAim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PaintRunFrame: 'FifaPaintRunFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFifaPaintRunFrame? PaintRunFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassAndMoveIndicators: 'PassAndMoveIndicatorFrameArrayWrapper' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPassAndMoveIndicatorFrameArrayWrapper? PassAndMoveIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerTextFrame: 'PlayerTextFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerTextFrame? PlayerTextFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HumanPlayers: 'HumanControlledPlayerFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IHumanControlledPlayerFrame?> HumanPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallTrajectoryIndicators: 'BallTrajectoryIndicatorFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IBallTrajectoryIndicatorFrame> BallTrajectoryIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FutAcademyPlayerIndicators: 'FutAcademyActivePlayerIndicatorFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IFutAcademyActivePlayerIndicatorFrame> FutAcademyPlayerIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BagCallForActionFrames: 'FifaCallForActionFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IFifaCallForActionFrame> BagCallForActionFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldToSkipIndicator: 'HoldToSkipIndicatorFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IHoldToSkipIndicatorFrame? HoldToSkipIndicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FixedPlayerFrames: 'FifaFixedPlayerFrameArrayWrapper' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFifaFixedPlayerFrameArrayWrapper? FixedPlayerFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallTrailFrame: 'FifaBaGBallTrailFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFifaBaGBallTrailFrame? BallTrailFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameplayARWidgetsFrame: 'GameplayARWidgetsFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IGameplayARWidgetsFrame? GameplayARWidgetsFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeroModeOffscreenIndicators: 'HeroModeOffscreenFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IHeroModeOffscreenFrame> HeroModeOffscreenIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LivePadStatesFrame: 'LivePadStatesFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILivePadStatesFrame? LivePadStatesFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChalkboardFrame: 'FCChalkboardFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFCChalkboardFrame? ChalkboardFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CallForActionFrames: 'FifaCallForActionFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IFifaCallForActionFrame> CallForActionFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AiPlayerOffsideIndicators: 'OffsideIndicatorFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IOffsideIndicatorFrame?> AiPlayerOffsideIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DigitalPitchGraphicsFrame: 'FifaDigitalPitchGraphicsFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFifaDigitalPitchGraphicsFrame? DigitalPitchGraphicsFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignatureAbilityIndicators: 'SignatureAbilityIndicatorFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ISignatureAbilityIndicatorFrame?> SignatureAbilityIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DottedLineTrailIndicators: 'DottedLineTrailIndicatorFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IDottedLineTrailIndicatorFrame> DottedLineTrailIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplayWidgetsFrame: 'ReplayWidgetsFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IReplayWidgetsFrame? ReplayWidgetsFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FUTIntro: 'FUTIntroFrame' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFUTIntroFrame? FUTIntro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VProIndicators: 'VProIndicatorFrame[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IVProIndicatorFrame> VProIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KickOffMatchType: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int KickOffMatchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchType: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int MatchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillGameHudSettings: 'SkillGameHudSettings' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { ShowActiveBall: false, ShowRadar: false, ShowPkComposureBar: false, ShowNib: false, ShowOverheadPowerbar: false, ShowPkAimAssist: false } in FC25, FC26.<br/>
		/// </remarks>
		ISkillGameHudSettings SkillGameHudSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOnline: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsOnline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowIndicators: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool ShowIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPentaMatch: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsPentaMatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GKPassReceiverIndicators: 'CommonTransformIndicatorFrame[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ICommonTransformIndicatorFrame> GKPassReceiverIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PausedPlayerIndicators: 'CommonTransformIndicatorFrame[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ICommonTransformIndicatorFrame> PausedPlayerIndicators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

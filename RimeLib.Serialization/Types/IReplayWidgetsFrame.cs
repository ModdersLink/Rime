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
	/// ReplayWidgetsFrame, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IReplayWidgetsFrame :
		IDataContainer
	{
		/// <remarks>
		/// PlayerAttributesWidgetData: 'PlayerAttributesWidgetData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { PlayerRoleString: "", PlayerCommonName: "", PlayerFirstName: "", PlayerAttributes: null, PlayerLastName: "", CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, SignatureAbilityIconId: 0, Gender: 0, Overall: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IPlayerAttributesWidgetData PlayerAttributesWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerItemWidgetData: 'PlayerItemWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, RoleFamiliarityLevel: 0, TeamSide: 0, TacticalRolePrimary: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IPlayerItemWidgetData PlayerItemWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsideWallWidgetData: 'OffsideWallWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, FarSidePosZ: 0.0, OffsidePosX: 0.0, PassPosX: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IOffsideWallWidgetData OffsideWallWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerInfoWidgetData: 'PlayerInfoWidgetData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { PlayerPosition: { x: 0.0, y: 0.0, z: 0.0 }, PlayerTeamName10: "", PlayerFirstName: "", PlayerTeamNameAbbr: "", PlayerTeamNameFull: "", PlayerTeamName15: "", PlayerLastName: "", PlayerCommonName: "", CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, PlayerJerseyNumber: 0, PlayerSpeed: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IPlayerInfoWidgetData PlayerInfoWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerHighlightWidgetData: 'PlayerHighlightWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { PlayerPosition: { x: 0.0, y: 0.0, z: 0.0 }, CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false } } in FC25, FC26.<br/>
		/// </remarks>
		IPlayerHighlightWidgetData PlayerHighlightWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallContactHighlightWidgetData: 'BallContactHighlightWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { BallPosition: { x: 0.0, y: 0.0, z: 0.0 }, CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false } } in FC25, FC26.<br/>
		/// </remarks>
		IBallContactHighlightWidgetData BallContactHighlightWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FootTrailWidgetData: 'FootTrailWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { FootPosition: { x: 0.0, y: 0.0, z: 0.0 }, CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false } } in FC25, FC26.<br/>
		/// </remarks>
		IFootTrailWidgetData FootTrailWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallTrailWidgetData: 'BallTrailWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { BallPosition: { x: 0.0, y: 0.0, z: 0.0 }, CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false } } in FC25, FC26.<br/>
		/// </remarks>
		IBallTrailWidgetData BallTrailWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallHighlightWidgetData: 'BallHighlightWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { BallPosition: { x: 0.0, y: 0.0, z: 0.0 }, CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false } } in FC25, FC26.<br/>
		/// </remarks>
		IBallHighlightWidgetData BallHighlightWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShootingAngleWidgetData: 'ShootingAngleWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, ShotAngle: 0.0, ShotDistance: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IShootingAngleWidgetData ShootingAngleWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HangTimeIndicatorData: 'HangTimeIndicatorWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, HangTime: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IHangTimeIndicatorWidgetData HangTimeIndicatorData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpectedGoalWidgetData: 'ExpectedGoalWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, ExpectedGoal: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IExpectedGoalWidgetData ExpectedGoalWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToGoalWidgetData: 'DistanceToGoalWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, DistanceToGoal: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IDistanceToGoalWidgetData DistanceToGoalWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpHeightIndicatorData: 'JumpHeightIndicatorWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, JumpHeight: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IJumpHeightIndicatorWidgetData JumpHeightIndicatorData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionTimeWidgetData: 'ReactionTimeWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, ReactionTime: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IReactionTimeWidgetData ReactionTimeWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotSpeedWidgetData: 'ShotSpeedWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, ShotSpeed: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IShotSpeedWidgetData ShotSpeedWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoiseTextWidgetData: 'NoiseTextWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false } } in FC25, FC26.<br/>
		/// </remarks>
		INoiseTextWidgetData NoiseTextWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isPausedFrame: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool isPausedFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UTRarityIndicator: 'UTRarityIndicatorData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, RarityType: -1 } in FC26.<br/>
		/// </remarks>
		IUTRarityIndicatorData UTRarityIndicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

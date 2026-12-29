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
	/// DingoVoipSettings, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoVoipSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Moderation: 'DingoVoipModerationSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { ProximityMuteDurationResource: "mod_prox_mute_duration", ProximityWarningEntitlement: "mod_prox_warning", ProximityMuteIndefiniteDisplayDays: 365, Enabled: true } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoVoipModerationSettings Moderation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityVoipIsNewId: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "Proxvoip_Isnew" in Dingo.<br/>
		/// </remarks>
		string ProximityVoipIsNewId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityVoipIsNewContext: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "Proxvoip_Isnew_context" in Dingo.<br/>
		/// </remarks>
		string ProximityVoipIsNewContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CodeOfConductIsNewContext: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "CodeOfConduct_Isnew_context" in Dingo.<br/>
		/// </remarks>
		string CodeOfConductIsNewContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CodeOfConductIsNewId: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "CodeOfConduct_Isnew" in Dingo.<br/>
		/// </remarks>
		string CodeOfConductIsNewId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Telemetry: 'DingoVoipTelemetrySettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { ToggleReportIntervalSeconds: 5.0, AudioIdQuantizationMs: 1000, ReceiveTailCompensationSeconds: 0.5, HeardBlockMinSeconds: 30.0, ReceiveSampleProbability: 1.0, MinTalkBurstSeconds: 0.25, HeardIntervalSeconds: 300.0, HeardMaxSpeakers: 16, ChannelReachLostHoldSeconds: 10.0, TalkBurstGapSeconds: 2.0, MaxReceiveBurstSeconds: 600.0, HeardSampleProbability: 1.0, PollIntervalSeconds: 0.5, TransmitEventsEnabled: true, HeardEventsEnabled: true, ReceiveEventsEnabled: false, Enabled: true, RequiresReachablePeer: true, ChannelEventsEnabled: true, MuteEventsEnabled: true, LegacyPlayerVoipEventsEnabled: false } in Dingo, { ReceiveTailCompensationSeconds: 0.5, MaxReceiveBurstSeconds: 600.0, PollIntervalSeconds: 0.5, ToggleReportIntervalSeconds: 5.0, MinTalkBurstSeconds: 0.25, AudioIdQuantizationMs: 1000, TalkBurstGapSeconds: 2.0, ReceiveSampleProbability: 1.0, ChannelReachLostHoldSeconds: 10.0, Enabled: true, LegacyPlayerVoipEventsEnabled: false, ChannelEventsEnabled: true, MuteEventsEnabled: true, RequiresReachablePeer: true, TransmitEventsEnabled: true, ReceiveEventsEnabled: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoVoipTelemetrySettings Telemetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConversationDistance: 'DingoVoipConversationDistanceSettings' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { BondFullSeconds: 10.0, MinDistanceScale: 1.3, MidDistanceScale: 2.5, ForgetSeconds: 5.0, BondDecayRate: 0.5, BondDistanceMin: 6.0, BondRadiusFraction: 0.5, MaxDistanceScale: 1.5, Enabled: true, RequiresSpeech: true } in Dingo.<br/>
		/// </remarks>
		IDingoVoipConversationDistanceSettings ConversationDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HearingBudget: 'DingoVoipHearingBudgetSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { TalkerBudget: 4, PartyTalkerHoldSeconds: 3.5, RadiusCurve: 2.0, GrowHoldSeconds: 3.0, ShrinkHoldSeconds: 0.25, TalkerHoldSeconds: 1.0, Enabled: true, PartySharesTalkerBudget: true, ObserveOnly: false } in Dingo, { PartyTalkerHoldSeconds: 3.5, RadiusCurve: 2.0, ShrinkHoldSeconds: 0.25, TalkerHoldSeconds: 1.0, TalkerBudget: 4, GrowHoldSeconds: 3.0, ObserveOnly: false, PartySharesTalkerBudget: true, Enabled: true } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoVoipHearingBudgetSettings HearingBudget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityDefault: 'DingoVoipProximityDefaultSettings' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Epoch: 0, ModalMode: 1, SeenScope: 0, MicOpen: false, Enabled: true, OverridesUser: false } in Dingo.<br/>
		/// </remarks>
		IDingoVoipProximityDefaultSettings ProximityDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeakingListHoldSeconds: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float SpeakingListHoldSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatformCommsRecheckSeconds: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 30.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float PlatformCommsRecheckSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MidVolumeDistance: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 18.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float MidVolumeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullVolumeDistance: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 5.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float FullVolumeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SilenceDistance: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 40.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float SilenceDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityEnableHoldSeconds: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 3.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float ProximityEnableHoldSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityRadius: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 40.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float ProximityRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoggingLevel: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int LoggingLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatformCommsPartyExpediteSeconds: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 10.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float PlatformCommsPartyExpediteSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityAudience: '_type_0x002bd76c' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		_type_0x002bd76c ProximityAudience
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeakingListIncludesLocalPlayer: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool SpeakingListIncludesLocalPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityMicEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ProximityMicEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityChatKillswitch: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ProximityChatKillswitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ProximityEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpatializePriorityProxSessions: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool SpatializePriorityProxSessions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeStandardProxSessionsWhenInPriority: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ExcludeStandardProxSessionsWhenInPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoopVoiceChatEnabled: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool CoopVoiceChatEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

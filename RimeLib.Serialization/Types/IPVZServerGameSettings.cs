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
	/// PVZServerGameSettings, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// Default of SystemSettings.Name: "PVZServerGame" in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZServerGameSettings :
		ISystemSettings
	{
		/// <remarks>
		/// DailyQuests: 'DailyQuestsSettings' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { MinimumRefreshDelayTime: 0.0, MaximumRefreshDelayTime: 10.0, StaleTimeout: 60.0 } in PVZGW2.<br/>
		/// </remarks>
		IDailyQuestsSettings DailyQuests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillSwitches: 'KillSwitchSettings' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// Default: { MenchiesChallengeLicense: "", BlackMarketGnomeLicense: "", PlantTimeTrialsLicense: "", ZombieTimeTrialsLicense: "", PlantGnomeTargetsMinigameLicense: "", ZombieGnomeTargetsMinigameLicense: "", GnomeTargetsLeaderboardLicense: "", Halloween2016License: "", Halloween2017License: "", Festivus2016License: "", Festivus2017License: "", Springening2017License: "", LuckOZombie2017License: "", FestivalWeek1: "", FestivalWeek2: "", FestivalWeek3: "", FestivalWeek4: "", FestivalWeek5: "", FestivalWeek6: "", FestivalWeek7: "", FestivalWeek8: "", UnderageLicense: "", GdprStopProcessLicense: "", MarketingOptOutLicense: "", UpsellDisable: "", LoyaltyDisable: "", AccessDisable: "" } in PVZGW2.<br/>
		/// </remarks>
		IKillSwitchSettings KillSwitches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommunityPortal: 'CommunityPortalSettings' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// Default: { StartTime: 0, EndTime: 0, EventTitle: "", EventDescription: "", EventImageUrl: "", CrazyOption0: -1, CrazyOption1: -1, CrazyOption2: -1, CrazyOption3: -1, CrazyOption4: -1, CrazyOption5: -1, RetryTimerOnWin: 30, RetryTimerOnLoss: 12, UnderworldMegaChestCost: 15, GnomeBombWinnerBase: 2, GnomeBombLoserBase: 1, GnomeBombPerBaseBonus: 1, BossHuntWinnerEasyBase: 15, BossHuntWinnerMediumBase: 17, BossHuntWinnerHardBase: 20, BossHuntLoserEasyBase_Full: 1, BossHuntLoserrMediumBase_Full: 1, BossHuntLoserHardBase_Full: 1, BossHuntLoserEasyBase_Half: 3, BossHuntLoserrMediumBase_Half: 4, BossHuntLoserHardBase_Half: 5, BossHuntLoserEasyBase_Quarter: 4, BossHuntLoserrMediumBase_Quarter: 5, BossHuntLoserHardBase_Quarter: 6, RushWinnerBase_1: 3, RushWinnerBase_2: 4, RushWinnerBase_3: 5, RushWinnerBase_4: 6, RushWinnerBase_5: 7, RushWinnerBase_6: 8, RushLoserBase_1: 1, RushLoserBase_2: 2, RushLoserBase_3: 3, RushLoserBase_4: 4, RushLoserBase_5: 5, RushLoserBase_6: 6, SuburbinationWinnerBase: 3, SuburbinationLoserBase: 1, TeamVanquishWinnerBase: 3, TeamVanquishLoserBase: 1, VanquishConfirmedWinnerBase: 3, VanquishConfirmedLoserBase: 1, CvDWinnerBase: 3, CvDLoserBase: 1, CvDPointsPerLoserRound: 1, Widget: false } in PVZGW2, { BossHuntLoserHardBase_Full: 1, BossHuntWinnerEasyBase: 15, BossHuntLoserrMediumBase_Quarter: 5, VanquishConfirmedLoserBase: 1, SuburbinationLoserBase: 1, BossHuntLoserEasyBase_Quarter: 4, RushLoserBase_6: 6, GnomeBombWinnerBase: 2, RushWinnerBase_2: 4, RushWinnerBase_4: 6, BossHuntLoserrMediumBase_Half: 4, CrazyOption4: -1, CrazyOption0: -1, CvDWinnerBase: 3, VanquishConfirmedWinnerBase: 3, CrazyOption5: -1, EndTime: 0, UnderworldMegaChestCost: 15, BossHuntLoserEasyBase_Half: 3, RetryTimerOnLoss: 12, EventDescription: "", RetryTimerOnWin: 30, BossHuntLoserEasyBase_Full: 1, RushLoserBase_5: 5, GnomeBombLoserBase: 1, BossHuntWinnerHardBase: 20, BossHuntLoserHardBase_Quarter: 6, BossHuntLoserrMediumBase_Full: 1, RushWinnerBase_3: 5, EventImageUrl: "", RushWinnerBase_6: 8, TeamVanquishWinnerBase: 3, SuburbinationWinnerBase: 3, RushLoserBase_4: 4, RushWinnerBase_1: 3, CvDLoserBase: 1, GnomeBombPerBaseBonus: 1, CrazyOption2: -1, BossHuntWinnerMediumBase: 17, RushLoserBase_2: 2, BossHuntLoserHardBase_Half: 5, CrazyOption3: -1, CrazyOption1: -1, StartTime: 0, EventTitle: "", RushWinnerBase_5: 7, RushLoserBase_3: 3, RushLoserBase_1: 1, TeamVanquishLoserBase: 1, CvDPointsPerLoserRound: 1, Widget: false } in PVZGW3.<br/>
		/// </remarks>
		ICommunityPortalSettings CommunityPortal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumableLimits: 'ConsumableLimitSettings' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { RainbowStarLimit: 50 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IConsumableLimitSettings ConsumableLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumableConversionRates: 'ConsumableConversionRateSettings' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { StarToRainbowStar: 7 } in PVZGW2.<br/>
		/// </remarks>
		IConsumableConversionRateSettings ConsumableConversionRates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardSettings: 'AwardSettings' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { ActivationOverrides: null, CompletionOverrides: null } in PVZGW3.<br/>
		/// </remarks>
		IAwardSettings AwardSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledKillSwitches: 'CString[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<string> DisabledKillSwitches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackWeeklyChallenges: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool TrackWeeklyChallenges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

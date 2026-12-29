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
	/// ProgressionEventData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IProgressionEventData :
		IDataContainer
	{
		/// <remarks>
		/// TailoredAIRubberBandsForEventDifficulties: 'AITailoredRubberBandingDataContainer' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Hard: null, Easy: null, Normal: null } in Excalibur.<br/>
		/// </remarks>
		IAITailoredRubberBandingDataContainer TailoredAIRubberBandsForEventDifficulties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CalendarAvailability: 'CalendarAvailability' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { ThursdayNight: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, FridayNight: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, SundayNight: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, SundayDay: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, ThursdayDay: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, TuesdayDay: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, WednesdayNight: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, WednesdayDay: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, MondayDay: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, SaturdayNight: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, SaturdayDay: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, MondayNight: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, TuesdayNight: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, FridayDay: { UIData: { MapIconColour: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, CalendarIcon: null, MapIcon: null, IconDescription: "" }, SessionGiftedItems: null, Meetup: null, SessionUnlockLists: null, SessionGiftedVehicleList: null, EconomyAsset: null, WantedLevelIncrease: 0.0, WantedLevelRequired: 0.0, MaximumMetricSRFM: 0.0, MinimumMetricSRFM: 0.0, IsAvailable: false, IsHighHeat: false }, QualifierDayMeetup: null, ForceInWorldStartMarker: false, QualifierDay: false } in Excalibur.<br/>
		/// </remarks>
		ICalendarAvailability CalendarAvailability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Playlist: 'GameModePlaylistAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IGameModePlaylistAsset? Playlist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GiftedItems: 'GiftedItem[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IGiftedItem> GiftedItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhoneCallSettings: 'PhoneCallSettingsAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IPhoneCallSettingsAsset? PhoneCallSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XpRewardAsset: 'EventXpRewardAssetBase' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IEventXpRewardAssetBase? XpRewardAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockPlayable: 'UnlockAssetBase' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IUnlockAssetBase? UnlockPlayable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnFailUnlocks: 'UnlockList' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Unlocks: null } in Excalibur.<br/>
		/// </remarks>
		IUnlockList OnFailUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameMode: 'GameModeAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IGameModeAsset? GameMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GiftedVehicleList: 'GiftedVehicle[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IGiftedVehicle> GiftedVehicleList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockLists: 'UnlockList[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IUnlockList> UnlockLists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhoneCallRivalOverride: 'RivalDefinition' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRivalDefinition? PhoneCallRivalOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockUnavailable: 'UnlockAssetBase' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IUnlockAssetBase? UnlockUnavailable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockVisible: 'UnlockAssetBase' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IUnlockAssetBase? UnlockVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicEventSettings: 'DynamicEventSettingsAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IDynamicEventSettingsAsset? DynamicEventSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverAsset: 'ConversationAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IConversationAsset? VoiceOverAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RivalsOverride: 'RivalContainer' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRivalContainer? RivalsOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tier: 'Tier' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		ITier Tier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RivalTemplateOverrideTagId: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int RivalTemplateOverrideTagId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPermanentForSession: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsPermanentForSession
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhoneCallRivalIsOverridden: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool PhoneCallRivalIsOverridden
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNew: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsNew
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDebug: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsDebug
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

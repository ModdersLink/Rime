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
	/// GameModeInformation, declared in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IGameModeInformation
	{
		/// <remarks>
		/// Platform: 'GamePlatform' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, PVZGW1, Talladega, Tunguska, Warsaw, Blittable in Glacier, none in MOHW, Venice.<br/>
		/// Default: 0 in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		GamePlatform Platform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sizes: 'GameModeSize[]' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IGameModeSize> Sizes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSize: 'GameModeSize' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Default: { Name: "", NameSID: "", ShortName: "", ShortNameSID: "", Description: "", HeaderDescription: "", BodyDescription: "", Hints: null, MetaIdentifier: "", PlayerCount: 0, CommanderCount: 0, Teams: null, RoundsPerMap: 2, TickRate: 30, ForceSquad: false, SquadBased: false } in Casablanca, { Name: "", ShortName: "", MetaIdentifier: "", PlayerCount: 0, Teams: null, RoundsPerMap: 2, ForceSquad: false } in DAI, Venice, { GameModeOverride: { FallbackValue: null, SettingReference: { Item: null } }, BodyDescription: "", Name: "", Teams: null, NameSid: "", Description: "", Hints: null, ShortName: "", ShortNameSID: "", Overriddes: null, RichPresenceString: null, MetaIdentifier: "", HeaderDescription: "", CommanderCount: 0, TickRate: 30, RoundsPerMap: 2, PlayerCount: 0, ForceSquad: false, AllowMutatorsToModifyTeamSize: true, SquadBased: false } in Glacier, { Name: "", ShortName: "", MetaIdentifier: "", PlayerCount: 0, CommanderCount: 0, Teams: null, RoundsPerMap: 2, ForceSquad: false } in Havana, { GameModeOverride: { FallbackValue: null, SettingReference: { Item: null } }, Overriddes: null, NameSid: "", ShortName: "", RichPresenceString: null, Name: "", HeaderDescription: "", MetaIdentifier: "", ShortNameSID: "", BodyDescription: "", Description: "", Hints: null, Teams: null, TickRate: 30, RoundsPerMap: 2, CommanderCount: 0, PlayerCount: 0, AllowMutatorsToModifyTeamSize: true, SquadBased: false, ForceSquad: false } in Kingston, { Name: "", ShortName: "", MetaIdentifier: "", PlayerCount: 0, CommanderCount: 0, Teams: null, RoundsPerMap: 2, ForceSquad: false, IsCoop: false, IsOffline: false, IsFrontend: false } in PVZGW1, { Teams: null, Name: "", ShortName: "", MetaIdentifier: "", PlayerCount: 0 } in Talladega, { Name: "", NameSID: "", ShortName: "", ShortNameSID: "", Description: "", HeaderDescription: "", BodyDescription: "", Hints: null, MetaIdentifier: "", PlayerCount: 0, CommanderCount: 0, Teams: null, RoundsPerMap: 2, TickRate: 30, ForceSquad: false } in Tunguska, { Name: "", ShortName: "", MetaIdentifier: "", PlayerCount: 0, CommanderCount: 0, Teams: null, RoundsPerMap: 2, ForceSquad: false, AddPlatformToMetaIdentifier: false } in Warsaw.<br/>
		/// </remarks>
		IGameModeSize DefaultSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowFallbackToDefault: 'Boolean' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool AllowFallbackToDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

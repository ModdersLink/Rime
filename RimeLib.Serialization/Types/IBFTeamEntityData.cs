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
	/// BFTeamEntityData, declared in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBFTeamEntityData :
		IEntityData
	{
		/// <remarks>
		/// Id: 'TeamId' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		TeamId Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvailableTeams: 'BFTeamData[]' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<IBFTeamData?> AvailableTeams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FactionIDPerTeamTweakable: 'TweakableSparseInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { FallbackValue: { Values: null, Default: -1, ArraySize: 16 }, SettingReference: { Item: null } } in Glacier, Kingston.<br/>
		/// </remarks>
		ITweakableSparseInt FactionIDPerTeamTweakable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamData: 'BFTeamData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFTeamData? TeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTeam: 'FactionId' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		FactionId DefaultTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Teams: 'TeamData[]' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		IList<ITeamData?> Teams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

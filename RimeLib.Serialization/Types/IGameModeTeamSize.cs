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
	/// GameModeTeamSize, declared in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, PVZGW3, Blittable | ValueType in DAI, Glacier, Havana, Kingston, PVZGW1, PVZGW2, Talladega, Tunguska, Warsaw, ValueType in MOHW, Venice.<br/>
	/// </remarks>
	public interface IGameModeTeamSize
	{
		/// <remarks>
		/// PlayerCount: 'UInt32' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw, 12 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		uint PlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadSize: 'UInt32' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		uint SquadSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadAutoFillLimit: 'UInt32' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint SquadAutoFillLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManualUseOnly: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool ManualUseOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamImbalanceLimit: 'UInt32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 2 in PVZGW1.<br/>
		/// </remarks>
		uint TeamImbalanceLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team: 'TeamId' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAIOnly: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool IsAIOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

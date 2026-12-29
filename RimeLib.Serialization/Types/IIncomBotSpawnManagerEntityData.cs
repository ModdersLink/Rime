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
	/// IncomBotSpawnManagerEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomBotSpawnManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// MinTimeBetweenSpawns: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0001 in Incom.<br/>
		/// </remarks>
		float MinTimeBetweenSpawns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RebelStarshipClassConfigs: 'StarshipClassConfigs' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { StarshipFlex: null, StarshipHunter: null, StarshipSiege: null, StarshipSupport: null } in Incom.<br/>
		/// </remarks>
		IStarshipClassConfigs RebelStarshipClassConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImperialStarshipClassConfigs: 'StarshipClassConfigs' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { StarshipFlex: null, StarshipHunter: null, StarshipSiege: null, StarshipSupport: null } in Incom.<br/>
		/// </remarks>
		IStarshipClassConfigs ImperialStarshipClassConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTutorialBotSpawnOnStart: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool EnableTutorialBotSpawnOnStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

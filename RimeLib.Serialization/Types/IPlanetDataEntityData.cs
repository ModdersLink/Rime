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
	/// PlanetDataEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IPlanetDataEntityData :
		IEntityData
	{
		/// <remarks>
		/// PlanetList: 'WSPlanetList' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWSPlanetList? PlanetList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamList: 'WSTeamData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IWSTeamData?> TeamList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

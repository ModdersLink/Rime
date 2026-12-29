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
	/// GolfClubDefinitionsAsset, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfClubDefinitionsAsset :
		IAsset
	{
		/// <remarks>
		/// ClubDefinitions: 'GolfClubDefinition[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfClubDefinition> ClubDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// AIPlayerScoreboardTeamRosterEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IAIPlayerScoreboardTeamRosterEntityData :
		IEntityData
	{
		/// <remarks>
		/// TeamId: 'TeamId' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		TeamId TeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HumanPlayerScores: 'WSPlayerIdDataList' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWSPlayerIdDataList? HumanPlayerScores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

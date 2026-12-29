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
	/// ClubTypeRecoveryConfig, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IClubTypeRecoveryConfig :
		IDataContainer
	{
		/// <remarks>
		/// ClubTypeToClubTypeRecoveryIdList: 'ClubTypeToClubTypeRecoveryId[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IClubTypeToClubTypeRecoveryId> ClubTypeToClubTypeRecoveryIdList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoveryBoostShotTypes: 'ShotTypeName[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<ShotTypeName> RecoveryBoostShotTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

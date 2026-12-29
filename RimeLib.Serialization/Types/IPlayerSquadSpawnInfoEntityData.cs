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
	/// PlayerSquadSpawnInfoEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IPlayerSquadSpawnInfoEntityData :
		IEntityData
	{
		/// <remarks>
		/// PlayerQueryInput: 'QueryEntityResult' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Walrus.<br/>
		/// </remarks>
		IQueryEntityResult PlayerQueryInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'WSPlayerIdData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWSPlayerIdData? PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

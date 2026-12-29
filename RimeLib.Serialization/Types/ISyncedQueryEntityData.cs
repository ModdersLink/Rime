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
	/// SyncedQueryEntityData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ISyncedQueryEntityData :
		IEntityData
	{
		/// <remarks>
		/// InputQuery: 'QueryEntityResult' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		IQueryEntityResult InputQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

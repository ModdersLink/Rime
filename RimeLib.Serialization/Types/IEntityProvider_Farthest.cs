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
	/// EntityProvider_Farthest, declared in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IEntityProvider_Farthest :
		IEntityProvider_SpatialCompare,
		IEntityProvider
	{
		/// <remarks>
		/// CandidateEntities: 'EntityListProvider' in Contact, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Contact, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		new IEntityListProvider? CandidateEntities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceLocation: 'Vector3Provider' in Contact, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Contact, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IVector3Provider? ReferenceLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

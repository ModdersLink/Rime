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
	/// PropertyRelationCharacterStateData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IPropertyRelationCharacterStateData :
		IPhysicsMaterialRelationPropertyData
	{
		/// <remarks>
		/// OnDeathRequests: 'MaterialRelationCharacterStateRequest[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IMaterialRelationCharacterStateRequest> OnDeathRequests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

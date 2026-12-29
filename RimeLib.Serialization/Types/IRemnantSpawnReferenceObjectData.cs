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
	/// RemnantSpawnReferenceObjectData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IRemnantSpawnReferenceObjectData :
		ICharacterSpawnReferenceObjectData
	{
		/// <remarks>
		/// ModifierStatList: 'BWStatsList' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWStatsList? ModifierStatList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MustPropagateTeamIdToSpawnedObject: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool MustPropagateTeamIdToSpawnedObject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

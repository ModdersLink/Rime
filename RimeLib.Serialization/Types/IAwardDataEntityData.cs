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
	/// AwardDataEntityData, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// </remarks>
	public interface IAwardDataEntityData :
		IEntityData
	{
		/// <remarks>
		/// PersistenceGameType: 'PersistenceGameType' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 2 in Tunguska.<br/>
		/// </remarks>
		PersistenceGameType PersistenceGameType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Award: 'AwardData' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IAwardData? Award
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

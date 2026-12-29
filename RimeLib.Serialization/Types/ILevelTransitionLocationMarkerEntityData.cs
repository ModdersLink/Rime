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
	/// LevelTransitionLocationMarkerEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ILevelTransitionLocationMarkerEntityData :
		ILocationMarkerEntityData
	{
		/// <remarks>
		/// Destinations: 'DestinationData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IDestinationData?> Destinations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveState: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 4 in Contact.<br/>
		/// </remarks>
		int ActiveState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

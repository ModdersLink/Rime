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
	/// FriendlyTargetingTargetFinderData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IFriendlyTargetingTargetFinderData :
		IDataContainer
	{
		/// <remarks>
		/// TargetingDistance: 'TargetingDistanceData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { LowBoundDistance: 25.0, LowBoundFOV: 25.0, HighBoundDistance: 80.0, HighBoundFOV: 5.0 } in Contact.<br/>
		/// </remarks>
		ITargetingDistanceData TargetingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

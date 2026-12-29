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
	/// ArtilleryGroundActionData, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// Default of ArtilleryActionBaseData.ShellCount: 5 in Tunguska.<br/>
	/// Default of CommanderActionBaseData.ActionType: 17 in Tunguska.<br/>
	/// </remarks>
	public interface IArtilleryGroundActionData :
		IArtilleryActionBaseData
	{
		/// <remarks>
		/// ImpactAreaRadius: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 15.0 in Tunguska.<br/>
		/// </remarks>
		float ImpactAreaRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

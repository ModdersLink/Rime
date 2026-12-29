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
	/// AICarPathfollower, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAICarPathfollower :
		IAISurfaceVehiclePathfollower,
		IAISteeringBehaviorPathfollower
	{
		/// <remarks>
		/// AlignSpeedFactor: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.5 in Kingston.<br/>
		/// </remarks>
		float AlignSpeedFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

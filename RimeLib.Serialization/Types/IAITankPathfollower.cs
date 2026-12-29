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
	/// AITankPathfollower, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAITankPathfollower :
		IAISurfaceVehiclePathfollower,
		IAISteeringBehaviorPathfollower
	{
		/// <remarks>
		/// CurrentGearChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? CurrentGearChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinThrottle: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.01 in Kingston.<br/>
		/// </remarks>
		float MinThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

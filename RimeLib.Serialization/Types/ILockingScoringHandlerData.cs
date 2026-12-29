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
	/// LockingScoringHandlerData, declared in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ILockingScoringHandlerData :
		IScoringHandlerData
	{
		/// <remarks>
		/// HotVehicleTimeout: 'Float32' in DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 10.0 in DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float HotVehicleTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

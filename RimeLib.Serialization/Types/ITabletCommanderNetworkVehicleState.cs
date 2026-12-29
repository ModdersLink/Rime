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
	/// TabletCommanderNetworkVehicleState, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITabletCommanderNetworkVehicleState
	{
		/// <remarks>
		/// NetworkState: 'TabletCommanderNetworkState' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { Id: 0, X: 0, Y: 0, Rotation: 0 } in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ITabletCommanderNetworkState NetworkState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconType: 'UInt32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint IconType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFiring: 'Boolean' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: false in Warsaw.<br/>
		/// </remarks>
		bool IsFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

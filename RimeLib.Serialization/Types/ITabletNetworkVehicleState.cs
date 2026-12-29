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
	/// TabletNetworkVehicleState, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Havana.<br/>
	/// </remarks>
	public interface ITabletNetworkVehicleState
	{
		/// <remarks>
		/// NetworkState: 'TabletNetworkState' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { Id: 0, X: 0, Y: 0, Rotation: 0 } in Havana.<br/>
		/// </remarks>
		ITabletNetworkState NetworkState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconType: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint IconType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFiring: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool IsFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

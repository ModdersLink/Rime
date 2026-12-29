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
	/// BFVehicleEntryListenerComponentData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFVehicleEntryListenerComponentData :
		IVehicleEntryListenerComponentData
	{
		/// <remarks>
		/// DeltaRotationGamestateBinding: 'DeltaRotationBinding' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// Default: { DeltaYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska.<br/>
		/// </remarks>
		IDeltaRotationBinding DeltaRotationGamestateBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateShieldedSoldiers: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool UpdateShieldedSoldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

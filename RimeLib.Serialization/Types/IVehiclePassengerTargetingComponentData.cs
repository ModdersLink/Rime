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
	/// VehiclePassengerTargetingComponentData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IVehiclePassengerTargetingComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Binding: 'VehiclePassengerTargetingBinding' in Walrus.<br/>
		/// Flags: Blittable in Walrus.<br/>
		/// Default: { TargetValid: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimAngleYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimAnglePitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Walrus.<br/>
		/// </remarks>
		IVehiclePassengerTargetingBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargetDistance: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 150.0 in Walrus.<br/>
		/// </remarks>
		float MaxTargetDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

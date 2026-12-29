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
	/// PVZAntBindingComponentData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZAntBindingComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Binding: 'PVZAntBinding' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { SpecialMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SpecialModeIsEntering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Spikeweeded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSuperJump: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Knockback: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1, { Spikeweeded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSuperJump: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Knockback: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IPVZAntBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

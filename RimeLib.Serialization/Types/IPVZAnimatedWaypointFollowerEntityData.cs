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
	/// PVZAnimatedWaypointFollowerEntityData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZAnimatedWaypointFollowerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'PVZAnimatedWaypointFollowerBinding' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { WaypointType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaypointTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftFootSquish: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightFootSquish: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftFootStomp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightFootStomp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2, { WaypointType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaypointTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightFootSquish: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftFootSquish: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftFootStomp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightFootStomp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3.<br/>
		/// </remarks>
		IPVZAnimatedWaypointFollowerBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

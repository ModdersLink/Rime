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
	/// WeaponLagEntityData, declared in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponLagEntityData :
		IEntityData
	{
		/// <remarks>
		/// Binding: 'WeaponLagBinding' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Incom, Walrus, none in Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { EntityPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EntityYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PitchResult: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, YawResult: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RollResult: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, { EntityPitch: { AssetId: -1 }, EntityYaw: { AssetId: -1 } } in NFS12, { EntityPitch: { AssetId: -1 }, EntityYaw: { AssetId: -1 }, PitchResult: { AssetId: -1 }, YawResult: { AssetId: -1 }, RollResult: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		IWeaponLagBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Samples: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 2 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int Samples
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAverage: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UseAverage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

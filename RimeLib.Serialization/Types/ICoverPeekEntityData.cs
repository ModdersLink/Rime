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
	/// CoverPeekEntityData, declared in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ICoverPeekEntityData :
		IEntityData
	{
		/// <remarks>
		/// Binding: 'CoverPeekBinding' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Incom, Walrus, none in Havana, PVZGW1, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { CoverHeight1p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CanCoverPeek: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CanPeekOver: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CanPeekLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CanPeekRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Tunguska, Warsaw, { CoverHeight1p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CanCoverPeek: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CanPeekOver: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CanPeekLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CanPeekRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact, Havana, Incom, PVZGW1, Walrus, Whiteshark.<br/>
		/// </remarks>
		ICoverPeekBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistanceForward: 'Float32' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DetectDistanceForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistanceHorizontal: 'Float32' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.4 in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DetectDistanceHorizontal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeMaterials: 'ExcludeMaterial[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IExcludeMaterial> ExcludeMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverEnabled: 'Boolean' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool OverEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizEnabled: 'Boolean' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool HorizEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

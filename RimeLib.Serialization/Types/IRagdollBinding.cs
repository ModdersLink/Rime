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
	/// RagdollBinding, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Contact, Incom, Kingston, Walrus, ValueType in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IRagdollBinding
	{
		/// <remarks>
		/// RagdollOnBack: 'AntRef' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef RagdollOnBack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollBlend: 'AntRef' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef RagdollBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollBlendEarly: 'AntRef' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef RagdollBlendEarly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollForceBlendDisabled: 'AntRef' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef RagdollForceBlendDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollActiveTime: 'AntRef' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef RagdollActiveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollFullyBlendedIn: 'AntRef' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef RagdollFullyBlendedIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollUseInstantBlend: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef RagdollUseInstantBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollOnly: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef RagdollOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollDisableBlendOnCollision: 'AntRef' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW2.<br/>
		/// </remarks>
		IAntRef RagdollDisableBlendOnCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollEnableGroundDetection: 'AntRef' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW2.<br/>
		/// </remarks>
		IAntRef RagdollEnableGroundDetection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

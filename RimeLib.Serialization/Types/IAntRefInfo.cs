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
	/// AntRefInfo, declared in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, Incom, Walrus, ValueType in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IAntRefInfo
	{
		/// <remarks>
		/// ReferencingPartition: 'Guid' in Contact, DAI, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Incom, Walrus.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Contact, DAI, Incom, Walrus.<br/>
		/// </remarks>
		Guid ReferencingPartition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntRef: 'AntRef' in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IAntRef AntRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrostbitePartition: 'Guid' in Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Guid FrostbitePartition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetGuid: 'Guid' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in PVZGW3, Roboto.<br/>
		/// </remarks>
		Guid AssetGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferencingAsset: 'Guid' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in PVZGW3, Roboto.<br/>
		/// </remarks>
		Guid ReferencingAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

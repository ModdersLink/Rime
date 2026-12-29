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
	/// HavokAsset, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IHavokAsset :
		IAsset
	{
		/// <remarks>
		/// ExternalAssets: 'DataContainer[]' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IDataContainer?> ExternalAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Resource: 'ResourceRef' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ResourceRef Resource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumShapeKeysInContactPointProperties: 'Int32[]' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<int> NumShapeKeysInContactPointProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 1.0 in NFS12, Venice.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalAssetScaleIndex: 'UInt16[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<ushort> ExternalAssetScaleIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

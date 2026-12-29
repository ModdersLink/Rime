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
	/// PickupEntityAsset, declared in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPickupEntityAsset :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <summary>
		/// The type of PickupEntityAsset.Data, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPickupEntityData?: 'PickupEntityData' from Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union DataUnion(IPickupEntityData?, IDataContainer?);

		/// <remarks>
		/// Data: 'PickupEntityData' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		DataUnion Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// SoldierAutoAimData, declared in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierAutoAimData :
		IDataContainer
	{
		/// <remarks>
		/// Poses: 'AutoAimData[]' in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IAutoAimData> Poses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

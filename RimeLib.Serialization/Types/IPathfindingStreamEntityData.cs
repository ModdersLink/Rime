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
	/// PathfindingStreamEntityData, declared in Casablanca, Contact, DAI, Havana, Incom, Morrison, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Havana, Incom, Morrison, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPathfindingStreamEntityData :
		IEntityData,
		IPathfindingStreamEntityBaseData
	{
		/// <remarks>
		/// PathfindingBlobs: 'PathfindingBlobAsset' in Casablanca, DAI, Havana, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, DAI, Havana, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new IPathfindingBlobAsset? PathfindingBlobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Autoload: 'Boolean' in Casablanca, DAI, Havana, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Havana, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new bool Autoload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// PhysicsDrivenComponentData, declared in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPhysicsDrivenComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of PhysicsDrivenComponentData.ParachuteToggle, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// EntryInputAction: 'EntryInputAction' from PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		public union ParachuteToggleUnion(int, EntryInputAction);

		/// <remarks>
		/// SprintMultiplier: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SprintMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParachuteToggle: 'Int32' in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 'EntryInputAction' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Whiteshark.<br/>
		/// Default: 899534898 in Casablanca, Contact, Genesis, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Whiteshark.<br/>
		/// </remarks>
		ParachuteToggleUnion ParachuteToggle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

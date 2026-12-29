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
	/// BlockAimAssistComponentData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IBlockAimAssistComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// BlockData: 'BlockAimAssistData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { BlockingRadius: 25.0, LifeTime: 5.0 } in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, { Lifetime: 5.0, BlockingRadius: 25.0 } in Glacier, { BlockingRadius: 25.0, Lifetime: 5.0 } in Kingston.<br/>
		/// </remarks>
		IBlockAimAssistData BlockData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

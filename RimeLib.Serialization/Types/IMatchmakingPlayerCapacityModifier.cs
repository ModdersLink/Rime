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
	/// MatchmakingPlayerCapacityModifier, declared in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMatchmakingPlayerCapacityModifier :
		IMatchmakingModifier
	{
		/// <remarks>
		/// Attribute: 'CString' in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string Attribute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

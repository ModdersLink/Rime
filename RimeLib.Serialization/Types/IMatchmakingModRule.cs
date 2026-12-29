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
	/// MatchmakingModRule, declared in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMatchmakingModRule
	{
		/// <remarks>
		/// Mods: 'MatchmakingMod[]' in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IMatchmakingMod> Mods
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinFitThresholdListName: 'CString' in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: "" in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string MinFitThresholdListName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

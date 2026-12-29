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
	/// GameModeVariation, declared in Casablanca, Glacier, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IGameModeVariation
	{
		/// <remarks>
		/// Identifier: 'CString' in Casablanca, Glacier, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameSid: 'LocalizedStringId' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? NameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// MatchmakingSizeRule, declared in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMatchmakingSizeRule
	{
		/// <remarks>
		/// Settings: 'CString[]' in Contact, Genesis, Kingston, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Contact, Genesis, Kingston, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<string> Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Configurations: 'MatchmakingSizeConfiguration[]' in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IMatchmakingSizeConfiguration> Configurations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Setting: 'CString' in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: "" in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		string Setting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

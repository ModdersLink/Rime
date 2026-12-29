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
	/// Ps4TitleData, declared in DAI, Havana, PVZGW1, PVZGW2, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
	/// </remarks>
	public interface IPs4TitleData
	{
		/// <remarks>
		/// TitleId: 'CString' in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: "" in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		string TitleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TitleSecret: 'CString' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: "" in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		string TitleSecret
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CountryCodes: 'CString[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<string> CountryCodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Desc: 'CString' in PVZGW1.<br/>
		/// Flags: LayoutImmutable in PVZGW1.<br/>
		/// Default: "" in PVZGW1.<br/>
		/// </remarks>
		string Desc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgeSettings: 'Ps4AgeSettings' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// Default: { DefaultAgeRequirement: 0, AgeOverrides: null } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IPs4AgeSettings AgeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

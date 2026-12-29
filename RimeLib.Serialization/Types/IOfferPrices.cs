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
	/// OfferPrices, declared in Excalibur, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IOfferPrices
	{
		/// <remarks>
		/// Alias: 'CString' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, none in Madden26.<br/>
		/// Default: "" in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		string Alias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Costs: 'OfferCost[]' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IOfferCost> Costs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

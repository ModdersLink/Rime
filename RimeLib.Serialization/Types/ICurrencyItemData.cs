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
	/// CurrencyItemData, declared in Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ICurrencyItemData :
		IItemDataBase,
		IItemData
	{
		/// <remarks>
		/// MaxBalance: 'Int64' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 4294967295 in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		long MaxBalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alias: 'CString' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, none in Madden26.<br/>
		/// Default: "" in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		string Alias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxExternalBalance: 'Int64' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 1000000 in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		long MaxExternalBalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDebitableValue: 'Int64' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 1000000 in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		long MaxDebitableValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedDenominations: 'Int64[]' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<long> SupportedDenominations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCreditableValue: 'Int64' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 1000000 in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		long MaxCreditableValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialBalance: 'Int64' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 0 in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		long InitialBalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinBalance: 'Int64' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 0 in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		long MinBalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrencyType: 'CurrencyType' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 1 in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		CurrencyType CurrencyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Creditable: 'Boolean' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: false in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		bool Creditable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Debitable: 'Boolean' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: false in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		bool Debitable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		int Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProhibitNegativeBalanceAfterPurchase: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		bool ProhibitNegativeBalanceAfterPurchase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

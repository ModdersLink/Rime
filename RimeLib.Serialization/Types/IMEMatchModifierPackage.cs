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
	/// MEMatchModifierPackage, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEMatchModifierPackage :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MatchModifiers: 'MEMatchModifierEffect[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMEMatchModifierEffect?> MatchModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XpReward: 'MEMatchModifierPackageXpReward' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEMatchModifierPackageXpReward? XpReward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrencyRewards: 'MEMatchModifierPackageCurrencyReward[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMEMatchModifierPackageCurrencyReward?> CurrencyRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchModifierName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string MatchModifierName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

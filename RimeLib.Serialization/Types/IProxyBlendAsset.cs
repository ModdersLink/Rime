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
	/// ProxyBlendAsset, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IProxyBlendAsset :
		IBlendAsset
	{
		/// <remarks>
		/// BankPointerAsset: 'BankPointerAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IBankPointerAsset? BankPointerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultProxyBankAsset: 'ProxyBankAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IProxyBankAsset? DefaultProxyBankAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultBlendAsset: 'BlendAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IBlendAsset? DefaultBlendAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

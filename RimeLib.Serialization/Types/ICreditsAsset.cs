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
	/// CreditsAsset, declared in Excalibur, PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface ICreditsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Entries: 'CreditsEntry[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<ICreditsEntry> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreditEntries: 'CreditEntry[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<ICreditEntry?> CreditEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

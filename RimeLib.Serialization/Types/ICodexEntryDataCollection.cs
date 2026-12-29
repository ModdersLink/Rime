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
	/// CodexEntryDataCollection, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ICodexEntryDataCollection :
		IAsset
	{
		/// <remarks>
		/// OnboardingItems: 'OnboardingItemAsset[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IOnboardingItemAsset?> OnboardingItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

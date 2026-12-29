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
	/// SpartaBundleAsset, declared in Casablanca, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISpartaBundleAsset :
		IAsset
	{
		/// <remarks>
		/// SpartaBundledAssets: 'SpartaDataAsset[]' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ISpartaDataAsset?> SpartaBundledAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// BFUIStaticBundlesAsset, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IBFUIStaticBundlesAsset :
		IAsset
	{
		/// <remarks>
		/// ResourceBundlePath: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string ResourceBundlePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

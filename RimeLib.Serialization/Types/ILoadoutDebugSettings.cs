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
	/// LoadoutDebugSettings, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ILoadoutDebugSettings :
		ISystemSettings
	{
		/// <remarks>
		/// RaritySuffixMap: 'DebugLoadoutRaritySuffix[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IDebugLoadoutRaritySuffix> RaritySuffixMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PackNames: 'DebugLoadoutPackName[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IDebugLoadoutPackName> PackNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

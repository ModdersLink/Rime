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
	/// BanterSystemDebugAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IBanterSystemDebugAsset :
		IAsset
	{
		/// <remarks>
		/// UnsignedIntegerToDebugNamePairs: 'BanterUnsignedIntegerDebugNamePair[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IBanterUnsignedIntegerDebugNamePair> UnsignedIntegerToDebugNamePairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// MorphTintPresetGroup, declared in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IMorphTintPresetGroup :
		IAsset
	{
		/// <remarks>
		/// Presets: 'MorphTintPreset[]' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<IMorphTintPreset?> Presets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// BWActivityEntityTagPresetsData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWActivityEntityTagPresetsData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Presets: 'BWActivityTagPresetInfo[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWActivityTagPresetInfo> Presets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

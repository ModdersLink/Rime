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
	/// BWDerivedDifficultyMapping, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWDerivedDifficultyMapping :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DerivedSettings: 'BWDifficultyPresetBase[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWDifficultyPresetBase?> DerivedSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceSetting: 'BWDifficultyPresetBase' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBWDifficultyPresetBase? SourceSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

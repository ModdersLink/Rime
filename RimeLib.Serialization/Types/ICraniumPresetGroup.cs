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
	/// CraniumPresetGroup, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25.<br/>
	/// </remarks>
	public interface ICraniumPresetGroup :
		IAsset
	{
		/// <remarks>
		/// Presets: 'CraniumPreset[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<ICraniumPreset?> Presets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalID: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// </remarks>
		string GlobalID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetGroupSlotName: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// </remarks>
		string PresetGroupSlotName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

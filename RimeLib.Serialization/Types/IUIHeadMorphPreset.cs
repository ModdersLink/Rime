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
	/// UIHeadMorphPreset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IUIHeadMorphPreset
	{
		/// <remarks>
		/// PresetTitle: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference PresetTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultShaderSettings: 'MorphStatic' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMorphStatic? DefaultShaderSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

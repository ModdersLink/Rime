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
	/// FloatPersistenceDebugProperty, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IFloatPersistenceDebugProperty :
		IPersistenceDebugPropertyBase
	{
		/// <remarks>
		/// PresetSkipConditionalOverrideValue: 'FloatDebugSkipPresetOverrideProperty[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IFloatDebugSkipPresetOverrideProperty> PresetSkipConditionalOverrideValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideValue: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float OverrideValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

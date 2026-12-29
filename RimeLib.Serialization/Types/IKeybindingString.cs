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
	/// KeybindingString, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IKeybindingString
	{
		/// <remarks>
		/// HashedId: 'UInt32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		uint HashedId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Translations: 'KeybindingStringTranslation[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IKeybindingStringTranslation> Translations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

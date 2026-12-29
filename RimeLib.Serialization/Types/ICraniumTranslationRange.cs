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
	/// CraniumTranslationRange, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumTranslationRange
	{
		/// <remarks>
		/// TranslationMin: 'Vec2' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: -2.0, y: -2.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec2 TranslationMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationMax: 'Vec2' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 2.0, y: 2.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec2 TranslationMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// GolfGameFormatTranslationMap, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfGameFormatTranslationMap :
		IAsset
	{
		/// <remarks>
		/// Translations: 'GolfGameFormatTranslationSetting[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfGameFormatTranslationSetting> Translations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Course: 'CourseId' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: -1 in Talladega.<br/>
		/// </remarks>
		CourseId Course
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

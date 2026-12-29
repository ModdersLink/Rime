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
	/// GolfSimulationAITranslationCoursePolynomialsAsset, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfSimulationAITranslationCoursePolynomialsAsset :
		IAsset
	{
		/// <remarks>
		/// Holes: 'GolfSimulationAITranslationPolynomialsCourseHolesEntry[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfSimulationAITranslationPolynomialsCourseHolesEntry> Holes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

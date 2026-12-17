///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>CriteriaStarData, in Venice, Warsaw.</summary>
public interface ICriteriaStarData : ICriteriaData
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ICriteriaStarCategoryData> StarTemplate { get; set; }
}

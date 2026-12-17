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

/// <summary>CriteriaStarCategoryData, in Venice, Warsaw.</summary>
public interface ICriteriaStarCategoryData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	List<ICriteriaStarCategoryInstance> CriteriaInstances { get; set; }
}

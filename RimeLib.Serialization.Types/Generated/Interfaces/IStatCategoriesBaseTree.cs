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

/// <summary>StatCategoriesBaseTree, in Havana, Venice, Warsaw.</summary>
public interface IStatCategoriesBaseTree : ITreeBase
{
	RefArray<ICriteriaData> ParamX { get; set; }
	RefArray<ICriteriaData> ParamY { get; set; }
	bool ProcessAllLevelsInTree { get; set; }
	RefArray<IStatsCategoryBaseData> RootBaseCategories { get; set; }
}

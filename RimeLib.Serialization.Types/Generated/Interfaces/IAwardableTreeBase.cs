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

/// <summary>AwardableTreeBase, in Havana, Venice, Warsaw.</summary>
public interface IAwardableTreeBase : ITreeBase
{
	RefArray<ICriteriaData> GeneralCriteria { get; set; }
	bool GeneralStatistics { get; set; }
	CtrRef<IStatCategoryTreeCollection> StatCategoryTreeCollection { get; set; }
}

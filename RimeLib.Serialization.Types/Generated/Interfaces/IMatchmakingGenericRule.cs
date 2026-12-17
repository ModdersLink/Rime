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

/// <summary>MatchmakingGenericRule, in Havana, Venice, Warsaw.</summary>
public interface IMatchmakingGenericRule : IEbxSerializable
{
	List<IMatchmakingRuleString> DesiredValues { get; set; }
	bool IgnoreIfDefault { get; set; }
	bool MergeValues { get; set; }
	string MinFitThresHold { get; set; }
	string Rule { get; set; }
	string Setting { get; set; }
	bool SortValues { get; set; }
}

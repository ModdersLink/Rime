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

/// <summary>SubWorldInclusionCriterion, in Havana, Venice, Warsaw.</summary>
public interface ISubWorldInclusionCriterion : IDataContainer
{
	string Name { get; set; }
	List<string> Options { get; set; }
}

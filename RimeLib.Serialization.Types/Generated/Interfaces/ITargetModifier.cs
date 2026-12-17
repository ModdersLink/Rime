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

/// <summary>TargetModifier, in Havana, Warsaw.</summary>
public interface ITargetModifier : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AlwaysTargetHuman { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SquadSuppression { get; set; }
}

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

/// <summary>UICoopLevelDescription, in Venice, Warsaw.</summary>
public interface IUICoopLevelDescription : ILevelDescriptionComponent
{
	/// <summary>In Venice, Warsaw.</summary>
	string Debriefing { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int DevTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<string> UnlockedByLevels { get; set; }
}

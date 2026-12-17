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

/// <summary>UrgencySetData, in Venice, Warsaw.</summary>
public interface IUrgencySetData : IDataContainer
{
	/// <summary>In Venice.</summary>
	string Name { get; set; }
	/// <summary>In Venice.</summary>
	List<IUrgencyModifierData> UrgencyModifiers { get; set; }
}

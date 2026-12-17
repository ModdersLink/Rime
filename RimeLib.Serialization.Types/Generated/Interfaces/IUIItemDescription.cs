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

/// <summary>UIItemDescription, in Havana, Venice, Warsaw.</summary>
public interface IUIItemDescription : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> HiddenInProgressionIds { get; set; }
	bool IgnoreBuild { get; set; }
	List<uint> ItemIds { get; set; }
}

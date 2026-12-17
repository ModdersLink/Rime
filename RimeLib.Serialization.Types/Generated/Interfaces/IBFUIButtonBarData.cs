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

/// <summary>BFUIButtonBarData, in Havana, Warsaw.</summary>
public interface IBFUIButtonBarData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	string EnabledProperty { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIInputAction InputAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SID { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SortOrder { get; set; }
	/// <summary>In Havana.</summary>
	bool UsePlayerControlOptionsOverrides { get; set; }
}

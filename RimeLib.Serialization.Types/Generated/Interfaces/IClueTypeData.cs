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

/// <summary>ClueTypeData, in Havana.</summary>
public interface IClueTypeData : IDataContainer
{
	/// <summary>In Havana.</summary>
	ClueType ClueType { get; set; }
	/// <summary>In Havana.</summary>
	string Description { get; set; }
}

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

/// <summary>AdvancedDogTagData, in Havana, Venice, Warsaw.</summary>
public interface IAdvancedDogTagData : IDogTagData
{
	bool IsStatMeasuredInTime { get; set; }
	string StatCode { get; set; }
	string StatSID { get; set; }
}

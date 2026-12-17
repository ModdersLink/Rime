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

/// <summary>UISetValueData, in Havana, Venice, Warsaw.</summary>
public interface IUISetValueData : IEntityData
{
	bool BoolValue { get; set; }
	float FloatValue { get; set; }
	int IntValue { get; set; }
	string StringValue { get; set; }
}

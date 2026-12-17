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

/// <summary>UIPartProperties, in Havana, Venice, Warsaw.</summary>
public interface IUIPartProperties : IEbxSerializable
{
	bool CompensateFreelook { get; set; }
	float Frequency { get; set; }
	UIPartIdentifier Identifier { get; set; }
	float Range { get; set; }
}

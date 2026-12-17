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

/// <summary>TransformPartPropertyKey, in Havana, Venice, Warsaw.</summary>
public interface ITransformPartPropertyKey : IEbxSerializable
{
	float InAngle { get; set; }
	AnimTangentType InAnimTangentType { get; set; }
	float InWeight { get; set; }
	float OutAngle { get; set; }
	AnimTangentType OutAnimTangentType { get; set; }
	float OutWeight { get; set; }
	float Value { get; set; }
}

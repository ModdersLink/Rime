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

/// <summary>TransformMultiplierEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITransformMultiplierEntityData : IEntityData
{
	LinearTransform In1 { get; set; }
	LinearTransform In2 { get; set; }
	Realm Realm { get; set; }
}

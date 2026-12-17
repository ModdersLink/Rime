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

/// <summary>TransformEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITransformEntityData : IEntityData
{
	LinearTransform DefaultTransform { get; set; }
	Realm Realm { get; set; }
}

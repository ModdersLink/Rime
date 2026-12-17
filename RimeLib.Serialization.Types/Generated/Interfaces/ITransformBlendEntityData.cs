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

/// <summary>TransformBlendEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITransformBlendEntityData : IEntityData
{
	float BlendValue { get; set; }
	float BlendValue2 { get; set; }
	LinearTransform In1 { get; set; }
	LinearTransform In2 { get; set; }
	Realm Realm { get; set; }
}

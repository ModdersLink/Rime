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

/// <summary>TransformHubEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITransformHubEntityData : IEntityData
{
	LinearTransform In1 { get; set; }
	LinearTransform In2 { get; set; }
	LinearTransform In3 { get; set; }
	LinearTransform In4 { get; set; }
	LinearTransform In5 { get; set; }
	LinearTransform In6 { get; set; }
	LinearTransform In7 { get; set; }
	LinearTransform In8 { get; set; }
	Realm Realm { get; set; }
}

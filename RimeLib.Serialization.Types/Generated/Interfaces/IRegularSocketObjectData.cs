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

/// <summary>RegularSocketObjectData, in Venice.</summary>
public interface IRegularSocketObjectData : ISocketObjectData
{
	/// <summary>In Venice.</summary>
	List<LinearTransform> Mesh3pTransforms { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}

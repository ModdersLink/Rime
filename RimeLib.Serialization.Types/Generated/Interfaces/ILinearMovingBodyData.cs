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

/// <summary>LinearMovingBodyData, in Venice, Warsaw.</summary>
public interface ILinearMovingBodyData : IMovingBodyData
{
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Axis { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IEndPointData End { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IEndPointData Start { get; set; }
}

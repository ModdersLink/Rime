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

/// <summary>AnimatedPointCloudAttributeDesc, in Venice, Warsaw.</summary>
public interface IAnimatedPointCloudAttributeDesc : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	PointCloudAttributeQuantization DFrameQuantization { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	PointCloudAttributeQuantization IFrameQuantization { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	PointCloudAttributeUsage Usage { get; set; }
}

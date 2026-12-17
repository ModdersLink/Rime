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

/// <summary>GroundAttachTransformLayerData, in Warsaw.</summary>
public interface IGroundAttachTransformLayerData : ITransformLayerData
{
	/// <summary>In Warsaw.</summary>
	bool AllowAboveGround { get; set; }
	/// <summary>In Warsaw.</summary>
	GroundAttachMethod AttachMethod { get; set; }
	/// <summary>In Warsaw.</summary>
	float RaycastEndHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	float RaycastStartHeight { get; set; }
}

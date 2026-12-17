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

/// <summary>RenderFramesKeyframe, in Warsaw.</summary>
public interface IRenderFramesKeyframe : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	float Length { get; set; }
	/// <summary>In Warsaw.</summary>
	string RenderFileName { get; set; }
	/// <summary>In Warsaw.</summary>
	float Time { get; set; }
}

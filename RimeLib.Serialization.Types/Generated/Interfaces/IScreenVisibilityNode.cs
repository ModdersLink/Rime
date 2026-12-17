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

/// <summary>ScreenVisibilityNode, in Warsaw.</summary>
public interface IScreenVisibilityNode : IUINodeData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUINodePort> In { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUINodePort> Out { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ScreenCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SkipCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Visible { get; set; }
}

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

/// <summary>MovieNavigationNode, in Warsaw.</summary>
public interface IMovieNavigationNode : IUINodeData
{
	/// <summary>In Warsaw.</summary>
	uint Frame { get; set; }
	/// <summary>In Warsaw.</summary>
	string FrameLabel { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUINodePort> In { get; set; }
	/// <summary>In Warsaw.</summary>
	string MovieClipPath { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUINodePort> Out { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Play { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseLabel { get; set; }
}

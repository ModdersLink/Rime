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

/// <summary>OcclusionSettings, in Venice, Warsaw.</summary>
public interface IOcclusionSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool CoverageEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawBinaryBuffer { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawCoverageBuffer { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawShadowZbuffer { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawSplitView { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawZbuffer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
}

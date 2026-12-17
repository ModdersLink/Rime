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

/// <summary>DebugRenderSettings, in Venice, Warsaw.</summary>
public interface IDebugRenderSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawStatsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxLine2dAntialiasingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxLine3dAntialiasingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DxMaxVertexCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ProcessJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3SpuEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3SpuFrameBufferSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextQueueLocationTop { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextQueueMaxLineCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextQueueTimeVisible { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextViewDistance { get; set; }
}

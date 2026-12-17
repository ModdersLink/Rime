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

/// <summary>MatrixPannerNodeData, in Venice, Warsaw.</summary>
public interface IMatrixPannerNodeData : IAudioGraphNodeData
{
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Center { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort FarRearLeft { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort FarRearRight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort FrontLeft { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort FrontRight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Lfe { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort RearLeft { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort RearRight { get; set; }
}

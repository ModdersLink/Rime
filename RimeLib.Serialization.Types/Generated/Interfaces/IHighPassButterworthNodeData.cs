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

/// <summary>HighPassButterworthNodeData, in Venice, Warsaw.</summary>
public interface IHighPassButterworthNodeData : IAudioGraphNodeData
{
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Frequency { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Order { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
}

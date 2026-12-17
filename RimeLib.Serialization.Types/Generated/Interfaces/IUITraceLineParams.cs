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

/// <summary>UITraceLineParams, in Havana.</summary>
public interface IUITraceLineParams : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float Alpha { get; set; }
	/// <summary>In Havana.</summary>
	UIElementBlendType BlendMode { get; set; }
	/// <summary>In Havana.</summary>
	float LineHeight { get; set; }
	/// <summary>In Havana.</summary>
	float MaxAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float MaxSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float MinAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float MinSpeed { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 Rgb { get; set; }
	/// <summary>In Havana.</summary>
	bool ShouldFlicker { get; set; }
	/// <summary>In Havana.</summary>
	bool ShouldRepeat { get; set; }
	/// <summary>In Havana.</summary>
	bool StartFromTop { get; set; }
	/// <summary>In Havana.</summary>
	string TextureId { get; set; }
}

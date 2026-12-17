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

/// <summary>MovieEntityData, in Havana, Venice, Warsaw.</summary>
public interface IMovieEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	float ExternalTime { get; set; }
	/// <summary>In Havana.</summary>
	float Gen3MovieStreamBufferSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsLooping { get; set; }
	bool IsNormalMap { get; set; }
	CtrRef<IMovieTextureAsset> Movie { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool PreBuffer { get; set; }
	/// <summary>In Havana.</summary>
	bool PreventAudioFromStreaming { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint RenderableCount { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ThreadCount { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}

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

/// <summary>UILevelLoadGameModeData, in Havana, Warsaw.</summary>
public interface IUILevelLoadGameModeData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	List<string> BackgroundImagesPath { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform DefaultCameraTransform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string GameModeIdentifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUILevelLoadIconData> IconData { get; set; }
	/// <summary>In Havana.</summary>
	string LoadingVoiceoverPath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint PackageIdentifier { get; set; }
}

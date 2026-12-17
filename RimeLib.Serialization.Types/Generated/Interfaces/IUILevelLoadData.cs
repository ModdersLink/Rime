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

/// <summary>UILevelLoadData, in Havana, Warsaw.</summary>
public interface IUILevelLoadData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IUILevelLoadGameModeData> GameModeData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HasLoadingMovie { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GUID LoadingMovieGuid { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxLoadingImagesGen4 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ScreenDataPath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string WidgetDataPath { get; set; }
}

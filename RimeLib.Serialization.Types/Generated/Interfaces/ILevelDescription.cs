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

/// <summary>LevelDescription, in Havana, Venice, Warsaw.</summary>
public interface ILevelDescription : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	int Chapter { get; set; }
	RefArray<ILevelDescriptionComponent> Components { get; set; }
	string Description { get; set; }
	/// <summary>In Havana.</summary>
	float DynamicObjectCullAreaFactor { get; set; }
	/// <summary>In Havana.</summary>
	float DynamicObjectCullDistanceFar { get; set; }
	/// <summary>In Havana.</summary>
	bool Force3pAntChunks { get; set; }
	/// <summary>In Havana.</summary>
	List<string> InvestigationDescriptions { get; set; }
	/// <summary>In Havana.</summary>
	List<string> InvestigationNames { get; set; }
	/// <summary>In Havana.</summary>
	List<string> InvestigationTextures { get; set; }
	/// <summary>In Havana.</summary>
	bool IsAvailableInTrial { get; set; }
	bool IsCoop { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsEpilogue { get; set; }
	bool IsMenu { get; set; }
	bool IsMultiplayer { get; set; }
	/// <summary>In Havana.</summary>
	bool IsPlayground { get; set; }
	/// <summary>In Havana.</summary>
	bool IsPrologue { get; set; }
	/// <summary>In Havana.</summary>
	List<ILoadingTipinputAction> LevelLoadTipInputActions { get; set; }
	/// <summary>In Havana.</summary>
	List<string> LevelLoadTips { get; set; }
	/// <summary>In Havana.</summary>
	string LoadingDescription { get; set; }
	/// <summary>In Havana.</summary>
	string LoadingName { get; set; }
	string Name { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowGearLink { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowInvestigationLink { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowScannerLevelArea { get; set; }
	/// <summary>In Havana.</summary>
	uint TextureSkipMipLevelUID { get; set; }
	/// <summary>In Havana.</summary>
	List<string> WarrantNames { get; set; }
	/// <summary>In Havana.</summary>
	List<string> WarrantTextures { get; set; }
	/// <summary>In Havana.</summary>
	bool isHub { get; set; }
}

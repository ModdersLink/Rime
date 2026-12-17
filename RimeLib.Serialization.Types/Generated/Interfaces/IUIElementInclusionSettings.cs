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

/// <summary>UIElementInclusionSettings, in Havana, Warsaw.</summary>
public interface IUIElementInclusionSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	List<string> CustomInclusionCritera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsAdvanced { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGen4aLayer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGen4bLayer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsHDLayer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsMultiplayerLayer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsPs3Layer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsSDLayer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsSingleplayerLayer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsWin32Layer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsXenonLayer { get; set; }
}

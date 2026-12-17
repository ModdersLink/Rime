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

/// <summary>DogTagData, in Havana, Venice, Warsaw.</summary>
public interface IDogTagData : IUnlockAssetBase
{
	DogTagCategory Category { get; set; }
	string DescriptionSID { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ExcludedOnGen4a { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ExcludedOnGen4b { get; set; }
	bool ExcludedOnPs3 { get; set; }
	bool ExcludedOnWin32 { get; set; }
	bool ExcludedOnXenon { get; set; }
	string ImageName { get; set; }
	bool InvertText { get; set; }
	bool IsAlwaysAvailable { get; set; }
	/// <summary>In Havana.</summary>
	bool IsViral { get; set; }
	string NameSID { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RarenessLevel RarenessLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string SmallImageName { get; set; }
}

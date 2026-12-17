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

/// <summary>CustomizeSoldierEntityData, in Havana, Venice, Warsaw.</summary>
public interface ICustomizeSoldierEntityData : ICustomizeBaseEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoPreloadOnCreation { get; set; }
	CtrRef<ICustomizeSoldierData> CustomizeSoldierData { get; set; }
	/// <summary>In Havana.</summary>
	bool IncludeClient1pPreload { get; set; }
}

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

/// <summary>UISpecializationMetaData, in Havana, Warsaw.</summary>
public interface IUISpecializationMetaData : IUIItemDescription
{
	/// <summary>In Havana.</summary>
	string Category { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Havana.</summary>
	string FormatSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IconPath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ImagePath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Havana.</summary>
	RarenessLevel RarenessLevel { get; set; }
}

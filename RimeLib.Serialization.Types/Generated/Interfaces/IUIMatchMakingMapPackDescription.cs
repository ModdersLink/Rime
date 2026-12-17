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

/// <summary>UIMatchMakingMapPackDescription, in Havana, Warsaw.</summary>
public interface IUIMatchMakingMapPackDescription : IUIItemDescription
{
	/// <summary>In Havana, Warsaw.</summary>
	string DescriptionSid { get; set; }
	/// <summary>In Warsaw.</summary>
	string Identifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ImagePath { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> LevelPaths { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> MapPack { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NameSid { get; set; }
	/// <summary>In Havana.</summary>
	int SortIndex { get; set; }
}

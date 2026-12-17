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

/// <summary>QuickMatchFilterInfo, in Havana, Warsaw.</summary>
public interface IQuickMatchFilterInfo : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ID { get; set; }
	/// <summary>In Havana.</summary>
	List<int> Platforms { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Title { get; set; }
}

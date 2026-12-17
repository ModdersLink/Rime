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

/// <summary>NUICommanderEntityData, in Warsaw.</summary>
public interface INUICommanderEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 LeftHandPos { get; set; }
	/// <summary>In Warsaw.</summary>
	int LeftHandStatus { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 RightHandPos { get; set; }
	/// <summary>In Warsaw.</summary>
	int RightHandStatus { get; set; }
}

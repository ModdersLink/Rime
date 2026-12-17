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

/// <summary>IngameMenuElementData, in Havana, Warsaw.</summary>
public interface IIngameMenuElementData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string EnabledFunc { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Identifier { get; set; }
	/// <summary>In Havana.</summary>
	int NewContentDataKey { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Sid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string VisibleFunc { get; set; }
}

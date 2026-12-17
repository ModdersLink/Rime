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

/// <summary>UIInputConceptFilterData, in Havana, Warsaw.</summary>
public interface IUIInputConceptFilterData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	InputConceptIdentifiers First { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IncludeThisRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	InputConceptIdentifiers Last { get; set; }
}

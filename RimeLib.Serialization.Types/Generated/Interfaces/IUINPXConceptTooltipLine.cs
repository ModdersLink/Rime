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

/// <summary>UINPXConceptTooltipLine, in Havana, Warsaw.</summary>
public interface IUINPXConceptTooltipLine : IUINPXLine
{
	/// <summary>In Havana, Warsaw.</summary>
	string ActionMapsId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIInputActionAxisDisplay Axis { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	InputConceptIdentifiers ConceptIdentifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Description { get; set; }
}

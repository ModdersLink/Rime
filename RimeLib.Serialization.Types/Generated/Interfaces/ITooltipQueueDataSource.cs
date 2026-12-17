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

/// <summary>TooltipQueueDataSource, in Havana.</summary>
public interface ITooltipQueueDataSource : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IUISimpleDataSource DataSource { get; set; }
	/// <summary>In Havana.</summary>
	string DescriptionSid { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawBackground { get; set; }
	/// <summary>In Havana.</summary>
	InputConceptIdentifiers InputConcept { get; set; }
	/// <summary>In Havana.</summary>
	bool PulseAlpha { get; set; }
}

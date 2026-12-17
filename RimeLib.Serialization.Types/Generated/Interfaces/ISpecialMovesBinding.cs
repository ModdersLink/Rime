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

/// <summary>SpecialMovesBinding, in Venice, Warsaw.</summary>
public interface ISpecialMovesBinding : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef CancelAnimation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef ObjectDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef ObjectHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	IAntRef ObjectThickness { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef SpecialAnimationIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef StartObjectDistanceTimer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef TriggerHighVault { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef TriggerLowVault { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef TriggerSlideIntoProne { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef TriggerSpecialAnimation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef TriggerUpVault { get; set; }
	/// <summary>In Warsaw.</summary>
	IAntRef UseNewVault { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef VaultObjectPositionX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef VaultObjectPositionZ { get; set; }
}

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

/// <summary>ProceduralAwarenessAntRefs, in Venice, Warsaw.</summary>
public interface IProceduralAwarenessAntRefs : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef ProceduralAwarenessActive { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef ProceduralAwarenessData { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef ProceduralAwarenessHumanIKActive { get; set; }
}

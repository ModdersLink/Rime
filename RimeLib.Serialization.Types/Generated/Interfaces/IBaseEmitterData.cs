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

/// <summary>BaseEmitterData, in Venice, Warsaw.</summary>
public interface IBaseEmitterData : IProcessorData
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IEmitterDocument> EmitterAsset { get; set; }
}

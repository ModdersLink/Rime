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

/// <summary>EmitterDocument, in Havana, Venice, Warsaw.</summary>
public interface IEmitterDocument : IEmitterAsset
{
	/// <summary>In Venice.</summary>
	CtrRef<IProcessorData> RootProcessor { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IEmitterTemplateData> TemplateData { get; set; }
}

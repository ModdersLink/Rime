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

/// <summary>ScalableEmitterDocument, in Havana, Warsaw.</summary>
public interface IScalableEmitterDocument : IEmitterDocument
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEmitterTemplateData> TemplateDataHigh { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEmitterTemplateData> TemplateDataLow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEmitterTemplateData> TemplateDataMedium { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEmitterTemplateData> TemplateDataUltra { get; set; }
}

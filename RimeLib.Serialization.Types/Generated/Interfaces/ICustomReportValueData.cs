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

/// <summary>CustomReportValueData, in Venice.</summary>
public interface ICustomReportValueData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	PersistentValueDataType DataType { get; set; }
	/// <summary>In Venice.</summary>
	CustomReportValueKind Kind { get; set; }
	/// <summary>In Venice.</summary>
	string Name { get; set; }
}

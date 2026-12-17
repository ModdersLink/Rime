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

/// <summary>NetPerfDataColumn, in Havana.</summary>
public interface INetPerfDataColumn : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	NetPerfDataColumnInfoType DataColumnInfoType { get; set; }
	/// <summary>In Havana.</summary>
	float DataColumnMaxWidth { get; set; }
	/// <summary>In Havana.</summary>
	string DataColumnName { get; set; }
}

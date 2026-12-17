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

/// <summary>DataSource, in Venice, Warsaw.</summary>
public interface IDataSource : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUIComponentData> Category { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Value { get; set; }
}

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

/// <summary>TestCaseEntityData, in Venice, Warsaw.</summary>
public interface ITestCaseEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Stable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string TestCaseName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string TestGroup { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeOut { get; set; }
}

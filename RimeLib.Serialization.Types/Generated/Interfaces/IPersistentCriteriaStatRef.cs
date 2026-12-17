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

/// <summary>PersistentCriteriaStatRef, in Havana, Venice, Warsaw.</summary>
public interface IPersistentCriteriaStatRef : IAbstractPersistentStatRef
{
	CtrRef<ICriteriaData> Criteria { get; set; }
	CtrRef<IAwardData> CriteriaOwner { get; set; }
	CtrRef<IStatsCategoryBaseData> ParamX { get; set; }
	CtrRef<IStatsCategoryBaseData> ParamY { get; set; }
}

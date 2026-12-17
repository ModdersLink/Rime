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

/// <summary>PersistentValueTemplateStatRef, in Havana, Venice, Warsaw.</summary>
public interface IPersistentValueTemplateStatRef : IAbstractPersistentStatRef
{
	CtrRef<IPersistentValueTemplate> Definition { get; set; }
}

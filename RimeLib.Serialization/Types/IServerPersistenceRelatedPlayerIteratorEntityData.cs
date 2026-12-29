///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// ServerPersistenceRelatedPlayerIteratorEntityData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IServerPersistenceRelatedPlayerIteratorEntityData :
		IEntityData
	{
		/// <remarks>
		/// InputContext: 'PersistenceContextObject' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Blittable in Kingston.<br/>
		/// Default: { ContextId: -1, ContextType: 0 } in Kingston.<br/>
		/// </remarks>
		IPersistenceContextObject? InputContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Relation: 'Relation' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0 in Casablanca, Kingston.<br/>
		/// </remarks>
		Relation Relation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

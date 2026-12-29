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
	/// CompareContextEntityData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface ICompareContextEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In1: 'PersistenceContextObject' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { ContextType: 0, ContextId: -1 } in Glacier, { ContextId: -1, ContextType: 0 } in Kingston.<br/>
		/// </remarks>
		IPersistenceContextObject? In1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In2: 'PersistenceContextObject' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { ContextType: 0, ContextId: -1 } in Glacier, { ContextId: -1, ContextType: 0 } in Kingston.<br/>
		/// </remarks>
		IPersistenceContextObject? In2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

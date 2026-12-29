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
	/// StatValueReadEntityData, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IStatValueReadEntityData :
		IEntityData
	{
		/// <remarks>
		/// StatReference: 'StatReference' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IStatReference? StatReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetContext: 'PersistenceContextObject' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { ContextId: -1, ContextType: 0 } in Kingston.<br/>
		/// </remarks>
		IPersistenceContextObject? TargetContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Kingston.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

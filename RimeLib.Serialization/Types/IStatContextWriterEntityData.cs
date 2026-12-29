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
	/// StatContextWriterEntityData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IStatContextWriterEntityData :
		IEntityData
	{
		/// <remarks>
		/// Context: 'PersistenceContextObject' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { ContextType: 0, ContextId: -1 } in Glacier, { ContextId: -1, ContextType: 0 } in Kingston.<br/>
		/// </remarks>
		IPersistenceContextObject? Context
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'StatContextKeyData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IStatContextKeyData? Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerOnPropertyChange: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool TriggerOnPropertyChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

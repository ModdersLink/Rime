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
	/// PlayerContextToPlayerEntityData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IPlayerContextToPlayerEntityData :
		IEntityData
	{
		/// <remarks>
		/// PlayerContext: 'PersistenceContextObject' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { ContextType: 0, ContextId: -1 } in Glacier, { ContextId: -1, ContextType: 0 } in Kingston.<br/>
		/// </remarks>
		IPersistenceContextObject? PlayerContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

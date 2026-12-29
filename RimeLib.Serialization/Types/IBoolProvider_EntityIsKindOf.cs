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
	/// BoolProvider_EntityIsKindOf, declared in Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_EntityIsKindOf :
		IBoolProvider
	{
		/// <remarks>
		/// EntityType: 'TypeInfoRef' in Glacier, Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// Default: { TypeInfo: null, Asset: null } in Glacier, Morrison.<br/>
		/// </remarks>
		ITypeInfoRef EntityType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entity: 'EntityProvider' in Glacier, Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

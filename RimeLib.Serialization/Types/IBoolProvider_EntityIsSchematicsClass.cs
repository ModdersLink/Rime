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
	/// BoolProvider_EntityIsSchematicsClass, declared in Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_EntityIsSchematicsClass :
		IBoolProvider
	{
		/// <remarks>
		/// SchematicsClass: 'ClassInfoRef' in Glacier, Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// Default: { TypeInfo: null, Asset: null } in Glacier, Morrison.<br/>
		/// </remarks>
		IClassInfoRef SchematicsClass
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

		/// <remarks>
		/// PermitNonRootEntities: 'Boolean' in Glacier, Morrison.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Glacier, Morrison.<br/>
		/// </remarks>
		bool PermitNonRootEntities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

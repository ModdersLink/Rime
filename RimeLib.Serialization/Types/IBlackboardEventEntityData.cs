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
	/// BlackboardEventEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBlackboardEventEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2 in Contact.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardElementConditionalQuery: 'BlackboardElementConditionalQuery' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementConditionalQuery? BlackboardElementConditionalQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventType: 'BlackboardEventEntityEvent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		BlackboardEventEntityEvent EventType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

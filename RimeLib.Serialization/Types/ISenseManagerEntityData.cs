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
	/// SenseManagerEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISenseManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1 in Contact.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardData: 'SenseManagerBlackboardData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { SenseBlackboardKey: 0, TeamDirectiveBlackboardKey: 0, TeamDirectiveBlackboardElement: null } in Contact.<br/>
		/// </remarks>
		ISenseManagerBlackboardData BlackboardData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

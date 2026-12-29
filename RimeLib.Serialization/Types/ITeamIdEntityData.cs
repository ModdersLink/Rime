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
	/// TeamIdEntityData, declared in Havana, MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW.<br/>
	/// </remarks>
	public interface ITeamIdEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Havana, MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, none in MOHW.<br/>
		/// Default: 2 in Havana.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTeamId: 'TeamId' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		TeamId DefaultTeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValue: 'TeamId' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		TeamId DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

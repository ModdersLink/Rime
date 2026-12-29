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
	/// BWNewGamePlusSyncerEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWNewGamePlusSyncerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sets: 'NewGamePlusSet[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<INewGamePlusSet?> Sets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

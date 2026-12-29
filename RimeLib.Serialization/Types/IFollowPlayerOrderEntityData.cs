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
	/// FollowPlayerOrderEntityData, declared in Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Venice.<br/>
	/// </remarks>
	public interface IFollowPlayerOrderEntityData :
		IBFOrderEntityData
	{
		/// <remarks>
		/// Formation: 'FormationData' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IFormationData Formation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatForbidden: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool CombatForbidden
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

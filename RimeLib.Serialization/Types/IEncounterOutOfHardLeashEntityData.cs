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
	/// EncounterOutOfHardLeashEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEncounterOutOfHardLeashEntityData :
		IEntityData
	{
		/// <remarks>
		/// RequiredEnemyTags: 'EntityTagList' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: null } in Morrison.<br/>
		/// </remarks>
		IEntityTagList RequiredEnemyTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

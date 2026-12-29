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
	/// GetGearSoundEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IGetGearSoundEntityData :
		IEntityData
	{
		/// <remarks>
		/// AudioAlias: 'AudioAliasProperty' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Event: null, AliasEntry: null, AliasCategory: null } in Morrison.<br/>
		/// </remarks>
		IAudioAliasProperty AudioAlias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GearSlot: 'ItemAttachSlot' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1 in Morrison.<br/>
		/// </remarks>
		ItemAttachSlot GearSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// CharacterSkin, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface ICharacterSkin
	{
		/// <remarks>
		/// VisualUnlocks: 'UnlockAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IUnlockAsset?> VisualUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommoRoseCollectibleUnlockIds: 'UInt32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<uint> CommoRoseCollectibleUnlockIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinUnlock: 'UnlockAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IUnlockAsset? SkinUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// characterSkinId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint characterSkinId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

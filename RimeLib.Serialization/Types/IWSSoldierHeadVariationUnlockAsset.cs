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
	/// WSSoldierHeadVariationUnlockAsset, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWSSoldierHeadVariationUnlockAsset :
		IVisualUnlockAsset
	{
		/// <remarks>
		/// Variations: 'VisualUnlockAsset[]' in Walrus, Whiteshark.<br/>
		/// Flags: none in Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IVisualUnlockAsset?> Variations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternativeVisualUnlocks: 'AlternativeVisualUnlocks[]' in Walrus, Whiteshark.<br/>
		/// Flags: none in Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IAlternativeVisualUnlocks?> AlternativeVisualUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverInfo: 'EntityVoiceOverInfo' in Walrus, Whiteshark.<br/>
		/// Flags: none in Walrus, Whiteshark.<br/>
		/// </remarks>
		IEntityVoiceOverInfo? VoiceOverInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIIdentifierHash: 'UInt32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		uint UIIdentifierHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gender: 'HeadGender' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		HeadGender Gender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Race: 'HeadRace' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		HeadRace Race
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// MPChallengeGroup, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IMPChallengeGroup :
		IMPBaseType
	{
		/// <remarks>
		/// DisplayableName: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference DisplayableName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeGroupButtonImage: 'UITextureAtlasTextureReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AtlasTextureHash: 0, AtlasGuid: "00000000-0000-0000-0000-000000000000" } in DAI.<br/>
		/// </remarks>
		IUITextureAtlasTextureReference ChallengeGroupButtonImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

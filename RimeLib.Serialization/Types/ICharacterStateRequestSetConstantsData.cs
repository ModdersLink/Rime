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
	/// CharacterStateRequestSetConstantsData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateRequestSetConstantsData :
		ICharacterStateRequestDataBase
	{
		/// <remarks>
		/// VariationList: 'ChannelVariationList' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { IntVariations: null, BoolVariations: null, FloatVariations: null, Vec3Variations: null, TransformVariations: null } in Casablanca, Incom, Walrus, { TransformVariations: null, Vec3Variations: null, IntVariations: null, BoolVariations: null, FloatVariations: null } in Kingston.<br/>
		/// </remarks>
		IChannelVariationList VariationList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// CharacterCostInfoEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ICharacterCostInfoEntityData :
		IEntityData
	{
		/// <remarks>
		/// SampleType: 'CharacterCostSampleType' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		CharacterCostSampleType SampleType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListOfCharacters: 'CharacterIdCollection' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ICharacterIdCollection? ListOfCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPrice: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: -1 in Walrus.<br/>
		/// </remarks>
		int MaxPrice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

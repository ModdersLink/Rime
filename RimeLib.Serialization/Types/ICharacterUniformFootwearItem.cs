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
	/// CharacterUniformFootwearItem, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICharacterUniformFootwearItem :
		IFootballCharacterItemBase
	{
		/// <remarks>
		/// PartItem: 'ShoePartItem' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IShoePartItem? PartItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsComposited: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		bool IsComposited
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartItemRef: 'ShoePartItemReference' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IShoePartItemReference? PartItemRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

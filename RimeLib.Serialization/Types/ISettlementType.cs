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
	/// SettlementType, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISettlementType :
		IDataContainer
	{
		/// <remarks>
		/// Title: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Icon: 'TextureAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITextureAsset? Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoodImage: 'TextureAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITextureAsset? MoodImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettlementLevels: 'SettlementLevel[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISettlementLevel?> SettlementLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

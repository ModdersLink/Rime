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
	/// BorderData, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IBorderData :
		IDataContainer
	{
		/// <remarks>
		/// BorderTexture: 'TextureAsset' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		ITextureAsset? BorderTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BorderName: 'CString' in FC25, FC26, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string BorderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BorderID: 'Guid' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25, FC26.<br/>
		/// </remarks>
		Guid BorderID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBorderAvailable: 'Boolean' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsBorderAvailable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBorderOwned: 'Boolean' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsBorderOwned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

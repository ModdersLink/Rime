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
	/// CryoCompositeRecipeData, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICryoCompositeRecipeData :
		IAsset
	{
		/// <remarks>
		/// Layers: 'CryoBaseCompositeLayer[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ICryoBaseCompositeLayer?> Layers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureCategory: 'CString' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25.<br/>
		/// </remarks>
		string TextureCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotName: 'CString' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25.<br/>
		/// </remarks>
		string SlotName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowMissingTextures: 'Boolean' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool AllowMissingTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTextureClear: 'Boolean' in FC25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in Madden26.<br/>
		/// Default: false in FC25.<br/>
		/// </remarks>
		bool EnableTextureClear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZeroAlphaClear: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool ZeroAlphaClear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

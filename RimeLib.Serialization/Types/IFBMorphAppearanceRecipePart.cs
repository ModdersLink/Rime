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
	/// FBMorphAppearanceRecipePart, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IFBMorphAppearanceRecipePart :
		IAppearanceRecipePart
	{
		/// <remarks>
		/// BlendInputParams: 'FBMorphRecipeBlendInputParameter[]' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		IList<IFBMorphRecipeBlendInputParameter> BlendInputParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

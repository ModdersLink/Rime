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
	/// RecipeItemComposerEntityData, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IRecipeItemComposerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Tag: 'CString' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Glacier, Madden26.<br/>
		/// Default: "GenericItem" in Glacier.<br/>
		/// </remarks>
		string Tag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StringInputPins: 'GenericRecipeItemPinInfo[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IGenericRecipeItemPinInfo> StringInputPins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolInputPins: 'GenericRecipeItemPinInfo[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IGenericRecipeItemPinInfo> BoolInputPins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatInputPins: 'GenericRecipeItemPinInfo[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IGenericRecipeItemPinInfo> FloatInputPins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntInputPins: 'GenericRecipeItemPinInfo[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IGenericRecipeItemPinInfo> IntInputPins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// StyleChooser, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IStyleChooser :
		IDataContainer
	{
		/// <remarks>
		/// Name: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'MorphSliderType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		MorphSliderType Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'CString[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<string> Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Styles: 'Style[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IStyle?> Styles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

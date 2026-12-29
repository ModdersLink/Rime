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
	/// BindingExpressionElement, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IBindingExpressionElement
	{
		/// <remarks>
		/// Text: 'CString' in FC25, FC26, Glacier.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Glacier.<br/>
		/// Default: "" in FC25, FC26, Glacier.<br/>
		/// </remarks>
		string Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FbHash: 'UInt32' in FC25, FC26, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier.<br/>
		/// Default: 0 in FC25, FC26, Glacier.<br/>
		/// </remarks>
		uint FbHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

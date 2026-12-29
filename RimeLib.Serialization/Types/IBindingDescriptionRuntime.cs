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
	/// BindingDescriptionRuntime, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IBindingDescriptionRuntime
	{
		/// <remarks>
		/// Sources: 'BindingObjectAndPathDescriptionRuntime[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<IBindingObjectAndPathDescriptionRuntime> Sources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'BindingObjectAndPathDescriptionRuntime' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// Default: { ProcessedExpression: null } in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IBindingObjectAndPathDescriptionRuntime Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

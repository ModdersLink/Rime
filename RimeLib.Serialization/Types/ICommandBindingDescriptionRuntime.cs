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
	/// CommandBindingDescriptionRuntime, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface ICommandBindingDescriptionRuntime
	{
		/// <remarks>
		/// Command: 'BindingObjectAndPathDescriptionRuntime' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// Default: { ProcessedExpression: null } in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IBindingObjectAndPathDescriptionRuntime Command
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'CommandParameterDescriptionRuntime[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<ICommandParameterDescriptionRuntime> Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// BWCSMAction_SchematicsFunction, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_SchematicsFunction :
		IBWCSMAction
	{
		/// <remarks>
		/// InputParameters: 'FunctionParameterBase[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IFunctionParameterBase?> InputParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FunctionType: 'TypeRef' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// </remarks>
		TypeRef FunctionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
